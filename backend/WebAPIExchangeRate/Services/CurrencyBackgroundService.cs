using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using WebAPIExchangeRate.Database;
using WebAPIExchangeRate.Dtos;
using WebAPIExchangeRate.Entities;

namespace WebAPIExchangeRate.Services;

public class CurrencyBackgroundService : BackgroundService
{
    private readonly ILogger<CurrencyBackgroundService> _logger;
    private readonly IMemoryCache _cache;
    private readonly IServiceScopeFactory _scopeFactory;

    public CurrencyBackgroundService(
        ILogger<CurrencyBackgroundService> logger, 
        IMemoryCache cache,
        IServiceScopeFactory scopeFactory)
    {
        _logger = logger;
        _cache = cache;
        _scopeFactory = scopeFactory;
    }
    
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await UpdateCurrenciesAsync(stoppingToken);
        
        while (!stoppingToken.IsCancellationRequested)
        {
            await Task.Delay(TimeSpan.FromDays(1), stoppingToken); 
            await UpdateCurrenciesAsync(stoppingToken);
        }
    }

    private async Task UpdateCurrenciesAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Начало обновления курсов валют");

        try
        {
            using var scope = _scopeFactory.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<DatabaseContext>();
            var exchangeApiService = scope.ServiceProvider.GetRequiredService<ExchangeApiService>();
            var apiDto = await exchangeApiService.GetExchangeApiDtoAsync();
            var updateTime = DateTime.UtcNow;

            var currencies = apiDto?.Valute.Values
                .Select(item => new Currency
                {
                    Id = item.ID,
                    NumCode = item.NumCode,
                    CharCode = item.CharCode,
                    Nominal = item.Nominal,
                    Name = item.Name,
                    Value = item.Value,
                    Previous = item.Previous,
                })
                .ToList();

            if (currencies == null || currencies.Count == 0)
            {
                _logger.LogInformation("API ЦБ вернул пустой json, обновление данных не производилось");
                return;
            }

            var hasRecords = await dbContext.Currencies.AnyAsync(stoppingToken);

            if (hasRecords)
            {
                await dbContext.Currencies.ExecuteDeleteAsync(stoppingToken);
            }

            await dbContext.Currencies.AddRangeAsync(currencies, stoppingToken);
            await dbContext.SaveChangesAsync(stoppingToken);
            
            var listCurrenciesInfo = currencies.Select(c => new CurrencyInfo
            {
                ID = c.Id,
                NumCode = c.NumCode,
                CharCode = c.CharCode,
                Nominal = c.Nominal,
                Name = c.Name,
                Value = c.Value,
                Previous = c.Previous
            }).ToList();

            _cache.Set(nameof(ExchangeRateProvider.GetCurrenciesAsync), listCurrenciesInfo, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromDays(1)
            });

            _logger.LogInformation("Обновлены курсы {Count} валют. Время: {Time}", currencies.Count, updateTime);
        }
        catch (Exception ex)
        {
            _logger.LogInformation(ex, "Ошибка при обновлении курсов валют");
        }
    }
}
