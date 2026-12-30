using Microsoft.EntityFrameworkCore;
using StockHub.Application.Common;

namespace StockHub.Infrastructure.Persistence.Repositories;

internal static class QueryHelpers
{
    public const string LikeEscape = "\\";

    /// <summary>Để ký tự % và _ người dùng nhập được hiểu là chữ thường.</summary>
    public static string EscapeLike(string value)
        => value.Replace("\\", "\\\\").Replace("%", "\\%").Replace("_", "\\_");

    public static async Task<PagedResult<T>> ToPagedAsync<T>(
        this IQueryable<T> ordered, PageRequest page, CancellationToken ct)
    {
        var total = await ordered.CountAsync(ct);
        var items = await ordered.Skip(page.Skip).Take(page.PageSize).ToListAsync(ct);

        return new PagedResult<T>(items, page.Page, page.PageSize, total);
    }
}
