using Microsoft.EntityFrameworkCore;
using StockHub.Application.Abstractions;
using StockHub.Application.Common;
using StockHub.Domain.Entities;

namespace StockHub.Infrastructure.Persistence.Repositories;

internal sealed class CategoryRepository(StockHubDbContext db) : ICategoryRepository
{
    public Task<Category?> GetAsync(Guid id, CancellationToken ct)
        => db.Categories.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<PagedResult<Category>> ListAsync(PageRequest page, CancellationToken ct)
    {
        var query = db.Categories.AsNoTracking();

        if (page.Search is not null)
        {
            var pattern = $"%{QueryHelpers.EscapeLike(page.Search)}%";
            query = query.Where(x => EF.Functions.ILike(x.Name, pattern, QueryHelpers.LikeEscape));
        }

        return query.OrderBy(x => x.Name).ThenBy(x => x.Id).ToPagedAsync(page, ct);
    }

    public Task<bool> NameExistsAsync(string name, Guid? excludeId, CancellationToken ct)
    {
        var pattern = QueryHelpers.EscapeLike(name);

        return db.Categories.AnyAsync(
            x => x.Id != excludeId && EF.Functions.ILike(x.Name, pattern, QueryHelpers.LikeEscape), ct);
    }

    public Task<bool> HasProductsAsync(Guid id, CancellationToken ct)
        => db.Products.AnyAsync(x => x.CategoryId == id, ct);

    public void Add(Category category) => db.Categories.Add(category);

    public void Remove(Category category) => db.Categories.Remove(category);
}
