using Microsoft.EntityFrameworkCore;
using StockHub.Application.Abstractions;
using StockHub.Application.Common;
using StockHub.Domain.Entities;

namespace StockHub.Infrastructure.Persistence.Repositories;

internal sealed class WarehouseRepository(StockHubDbContext db) : IWarehouseRepository
{
    public Task<Warehouse?> GetAsync(Guid id, CancellationToken ct)
        => db.Warehouses.FirstOrDefaultAsync(x => x.Id == id, ct);

    public Task<PagedResult<Warehouse>> ListAsync(PageRequest page, CancellationToken ct)
    {
        var query = db.Warehouses.AsNoTracking();

        if (page.Search is not null)
        {
            var pattern = $"%{QueryHelpers.EscapeLike(page.Search)}%";
            query = query.Where(x =>
                EF.Functions.ILike(x.Name, pattern, QueryHelpers.LikeEscape)
                || EF.Functions.ILike(x.Code, pattern, QueryHelpers.LikeEscape));
        }

        return query.OrderBy(x => x.Code).ToPagedAsync(page, ct);
    }

    public Task<bool> CodeExistsAsync(string code, Guid? excludeId, CancellationToken ct)
        => db.Warehouses.AnyAsync(x => x.Code == code && x.Id != excludeId, ct);

    public async Task<bool> IsReferencedAsync(Guid id, CancellationToken ct)
        => await db.Inventories.AnyAsync(x => x.WarehouseId == id, ct)
            || await db.Receipts.AnyAsync(x => x.WarehouseId == id, ct);

    public void Add(Warehouse warehouse) => db.Warehouses.Add(warehouse);

    public void Remove(Warehouse warehouse) => db.Warehouses.Remove(warehouse);
}
