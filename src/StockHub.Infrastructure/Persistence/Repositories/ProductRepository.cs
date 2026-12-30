using Microsoft.EntityFrameworkCore;
using StockHub.Application.Abstractions;
using StockHub.Application.Common;
using StockHub.Domain.Entities;

namespace StockHub.Infrastructure.Persistence.Repositories;

internal sealed class ProductRepository(StockHubDbContext db) : IProductRepository
{
    public Task<Product?> GetAsync(Guid id, CancellationToken ct)
        => db.Products.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<PagedResult<Product>> ListAsync(PageRequest page, CancellationToken ct)
    {
        var query = db.Products.AsNoTracking();

        if (page.Search is not null)
        {
            var pattern = $"%{QueryHelpers.EscapeLike(page.Search)}%";
            query = query.Where(x =>
                EF.Functions.ILike(x.Name, pattern, QueryHelpers.LikeEscape)
                || EF.Functions.ILike(x.SKU, pattern, QueryHelpers.LikeEscape));
        }

        return query.OrderBy(x => x.SKU).ToPagedAsync(page, ct);
    }

    public Task<bool> SkuExistsAsync(string sku, Guid? excludeId, CancellationToken ct)
        => db.Products.AnyAsync(x => x.SKU == sku && x.Id != excludeId, ct);

    public async Task<bool> IsReferencedAsync(Guid id, CancellationToken ct)
        => await db.Inventories.AnyAsync(x => x.ProductId == id, ct)
            || await db.ReceiptItems.AnyAsync(x => x.ProductId == id, ct);

    public void Add(Product product) => db.Products.Add(product);

    public void Remove(Product product) => db.Products.Remove(product);
}
