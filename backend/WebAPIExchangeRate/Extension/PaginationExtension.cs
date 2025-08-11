namespace WebAPIExchangeRate.Extension;

public static class PaginationExtension
{
    public static ListResponse<T> Paginate<T>(this IEnumerable<T> query, int page = 1, int limit = 20)
    {
        var count = query.Count();
        var offset = (page - 1) * limit;
        var list = query
            .Skip(offset)
            .Take(limit)
            .ToList();
        
        return new ListResponse<T>
        {
            Count = count,
            Items = list
        };
    }
}

public class ListResponse<T>
{
    public int Count { get; set; }
    public List<T> Items { get; set; }
}