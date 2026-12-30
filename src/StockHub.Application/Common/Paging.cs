namespace StockHub.Application.Common;

public sealed record PageRequest(int Page = 1, int PageSize = 20, string? Search = null)
{
    public const int MaxPageSize = 100;

    /// <summary>Đưa tham số từ client về khoảng an toàn.</summary>
    public PageRequest Normalize()
    {
        var size = Math.Clamp(PageSize, 1, MaxPageSize);
        // Chặn trên để (Page - 1) * PageSize không tràn int.
        var page = Math.Clamp(Page, 1, int.MaxValue / size);
        var search = string.IsNullOrWhiteSpace(Search) ? null : Search.Trim();

        return new PageRequest(page, size, search);
    }

    public int Skip => (Page - 1) * PageSize;
}

public sealed record PagedResult<T>(IReadOnlyList<T> Items, int Page, int PageSize, int TotalCount)
{
    public PagedResult<TOut> Map<TOut>(Func<T, TOut> map)
        => new(Items.Select(map).ToList(), Page, PageSize, TotalCount);
}
