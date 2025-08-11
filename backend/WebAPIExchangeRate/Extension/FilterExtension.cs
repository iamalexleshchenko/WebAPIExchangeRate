using WebAPIExchangeRate.Dtos;

namespace WebAPIExchangeRate.Extension;

public static class FilterExtension
{
    public static IEnumerable<CurrencyInfo> UseFilters(this IEnumerable<CurrencyInfo> currencies, string? numCode, string? charCode)
    {
        if (!string.IsNullOrEmpty(numCode))
        {
            currencies = currencies.Where(q => q.NumCode == numCode);
        }
        
        if (!string.IsNullOrEmpty(charCode))
        { 
            currencies = currencies.Where(q => q.CharCode == charCode);
        }
        
        return currencies;
    }
}