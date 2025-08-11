using System.Text.Json;
using WebAPIExchangeRate.Dtos;

namespace WebAPIExchangeRate.Services;

public class ExchangeApiService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<ExchangeApiService> _logger;

    public ExchangeApiService(IHttpClientFactory httpClientFactory, ILogger<ExchangeApiService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<ExchangeApiDto?> GetExchangeApiDtoAsync()
    {
        var httpClient = _httpClientFactory.CreateClient();
        var httpResponse = await httpClient.GetAsync("https://www.cbr-xml-daily.ru/daily_json.js");
        
        if (!httpResponse.IsSuccessStatusCode)
        {
            _logger.LogInformation("API ЦБ вернул статус {StatusCode}, получение данных невозможно", httpResponse.StatusCode);
        }

        var httpData = await httpResponse.Content.ReadAsStringAsync();
        var apiDto = JsonSerializer.Deserialize<ExchangeApiDto>(httpData);
        
        return apiDto;
    }
}