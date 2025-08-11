using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using WebAPIExchangeRate.Database;
using WebAPIExchangeRate.Dtos;

namespace WebAPIExchangeRate.Services;

public class ExchangeRateProvider
{
    private readonly IMemoryCache _cache;
    private readonly ILogger<ExchangeRateProvider> _logger;
    private readonly ExchangeApiService _exchangeApiService;
    private readonly DatabaseContext _databaseContext;

    public ExchangeRateProvider(
        IMemoryCache cache, 
        ILogger<ExchangeRateProvider> logger, 
        ExchangeApiService exchangeApiService, 
        DatabaseContext database)
    {

        _cache = cache;
        _logger = logger;
        _exchangeApiService = exchangeApiService;
        _databaseContext = database;
    }

    public async Task<List<CurrencyInfo>> GetCurrenciesAsync()
    {
        if (_cache.TryGetValue(nameof(GetCurrenciesAsync), out List<CurrencyInfo>? listCurrencies))
        {
            _logger.LogInformation("Cache hit");
            return listCurrencies;
        }
        
        _logger.LogInformation("Cash miss");

        var listCurrenciesFromDb = await _databaseContext.Currencies.ToListAsync();
        
        if (listCurrenciesFromDb.Any())
        {
            var listCurrenciesInfo = listCurrenciesFromDb.Select(item => new CurrencyInfo
                {
                    ID = item.Id,
                    NumCode = item.NumCode,
                    CharCode = item.CharCode,
                    Nominal = item.Nominal,
                    Name = item.Name,
                    Value = item.Value,
                    Previous = item.Previous
                }
            ).ToList();
            
            return listCurrenciesInfo;;
        }
        
        _logger.LogInformation("No data in database, fallback to API");
        
        var apiDto = await _exchangeApiService.GetExchangeApiDtoAsync();
        var currencies = apiDto?.Valute.Values.ToList() ?? new List<CurrencyInfo>();
        return currencies;
    }
}