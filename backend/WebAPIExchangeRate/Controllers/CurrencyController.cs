using Microsoft.AspNetCore.Mvc;
using WebAPIExchangeRate.Dtos;
using WebAPIExchangeRate.Extension;
using WebAPIExchangeRate.Services;

namespace WebAPIExchangeRate.Controllers;

[ApiController]
[Route("[controller]")]
public class CurrencyController : ControllerBase
{
    private readonly ILogger<CurrencyController> _logger;
    private readonly ExchangeRateProvider _exchangeRateProvider;
    
    public CurrencyController(ILogger<CurrencyController> logger, ExchangeRateProvider exchangeRateProvider)
    {
        _logger = logger;
        _exchangeRateProvider = exchangeRateProvider;
    }
    
    [HttpGet("/currencies")]
    public async Task<IActionResult> GetCurrencies([FromQuery] string? numCode, [FromQuery] string? charCode, [FromQuery] int page = 1, [FromQuery] int count = 20)
    {
        try
        {
            var currencies = await _exchangeRateProvider.GetCurrenciesAsync();
            var result = currencies.UseFilters(numCode, charCode).Paginate(page, count); 
        
            return Ok(result);
        }
        catch (Exception e)
        {
            _logger.LogInformation(e.Message, "Ошибка вызова /currencies");
            return StatusCode(500);
        }
    }

    [HttpGet("/currencies/{id}")]
    public async Task<IActionResult> GetCurrencies(string  id)
    {
        try
        {
            var currencies = await _exchangeRateProvider.GetCurrenciesAsync();
            var currency = currencies
                .Select(q => new GetCurrencyResponse
                {
                    ID = q.ID,
                    NumCode = q.NumCode,
                    CharCode = q.CharCode,
                    Nominal = q.Nominal, 
                    Name = q.Name, 
                    Value = q.Value, 
                    Previous = q.Previous, 
                    ReverseRate = 1 / q.Value 
                })
                .FirstOrDefault(q => q.ID == id); 
        
            return Ok(currency);
        }
        catch (Exception e)
        {
            _logger.LogInformation(e.Message, "Ошибка вызова /currencies/{id}");
            return StatusCode(500);;
        }
    }
}