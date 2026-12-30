using Microsoft.EntityFrameworkCore;
using StockHub.Application.Features.Reports;
using StockHub.Domain.Enums;

namespace StockHub.Infrastructure.Persistence.Repositories;

internal sealed class ReportQueries(StockHubDbContext db) : IReportQueries
{
    public async Task<IReadOnlyList<StockRow>> GetStockAsync(StockFilter filter, CancellationToken ct)
        => await (
            from stock in db.Inventories
            join warehouse in db.Warehouses on stock.WarehouseId equals warehouse.Id
            join product in db.Products on stock.ProductId equals product.Id
            where (filter.WarehouseId == null || stock.WarehouseId == filter.WarehouseId)
                && (filter.ProductId == null || stock.ProductId == filter.ProductId)
            orderby warehouse.Code, product.SKU
            select new StockRow(warehouse.Code, product.SKU, product.Name, product.Unit, stock.Quantity))
            .ToListAsync(ct);

    public async Task<IReadOnlyList<MovementRow>> GetMovementsAsync(MovementFilter filter, CancellationToken ct)
    {
        // Npgsql chỉ nhận DateTimeOffset có offset 0.
        var start = filter.FromUtc.ToUniversalTime();
        var to = filter.ToUtc.ToUniversalTime();

        return await (
            from receipt in db.Receipts
            join item in db.ReceiptItems on receipt.Id equals item.ReceiptId
            join warehouse in db.Warehouses on receipt.WarehouseId equals warehouse.Id
            join product in db.Products on item.ProductId equals product.Id
            where receipt.Status == ReceiptStatus.Approved
                && receipt.ReviewedAtUtc >= start && receipt.ReviewedAtUtc < to
                && (filter.WarehouseId == null || receipt.WarehouseId == filter.WarehouseId)
                && (filter.ProductId == null || item.ProductId == filter.ProductId)
            orderby receipt.ReviewedAtUtc, receipt.Code, product.SKU
            select new MovementRow(
                receipt.ReviewedAtUtc!.Value, receipt.Code, receipt.Type,
                warehouse.Code, product.SKU, item.Quantity, item.UnitPrice))
            .ToListAsync(ct);
    }
}
