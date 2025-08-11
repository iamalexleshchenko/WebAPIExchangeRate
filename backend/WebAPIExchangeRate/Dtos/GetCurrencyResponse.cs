using System.Text.Json.Serialization;

namespace WebAPIExchangeRate.Dtos;

public class GetCurrencyResponse : CurrencyInfo
{
    [JsonPropertyName("ReverseRate")]
    public decimal ReverseRate { get; set; }
}