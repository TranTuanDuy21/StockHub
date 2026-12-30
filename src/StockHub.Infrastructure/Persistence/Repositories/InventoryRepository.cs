using Microsoft.EntityFrameworkCore;
using StockHub.Application.Abstractions;
using StockHub.Domain.Entities;

namespace StockHub.Infrastructure.Persistence.Repositories;

internal sealed class InventoryRepository(StockHubDbContext db) : IInventoryRepository
{
    public async Task<Inventory> GetOrCreateForUpdateAsync(Guid warehouseId, Guid productId, CancellationToken ct)
    {
        // Hai transaction cùng tạo một cặp kho - sản phẩm: chỉ một dòng được thêm.
        await db.Database.ExecuteSqlAsync(
            $"""
            INSERT INTO "Inventories" ("Id", "WarehouseId", "ProductId", "Quantity", "CreatedAtUtc")
            VALUES ({Guid.NewGuid()}, {warehouseId}, {productId}, 0, {DateTimeOffset.UtcNow})
            ON CONFLICT ("WarehouseId", "ProductId") DO NOTHING
            """, ct);

        await db.Database.ExecuteSqlAsync(
            $"""
            SELECT 1 FROM "Inventories"
            WHERE "WarehouseId" = {warehouseId} AND "ProductId" = {productId}
            FOR UPDATE
            """, ct);

        return await db.Inventories.SingleAsync(
            x => x.WarehouseId == warehouseId && x.ProductId == productId, ct);
    }
}
