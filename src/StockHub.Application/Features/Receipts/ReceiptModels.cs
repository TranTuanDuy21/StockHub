using StockHub.Domain.Entities;
using StockHub.Domain.Enums;

namespace StockHub.Application.Features.Receipts;

public sealed record CreateReceiptRequest(string Code, ReceiptType Type, Guid WarehouseId);
public sealed record ReceiptItemRequest(Guid ProductId, decimal Quantity, decimal UnitPrice);

public sealed record ReceiptItemDto(Guid ProductId, decimal Quantity, decimal UnitPrice);

public sealed record ReceiptDto(
    Guid Id,
    string Code,
    ReceiptType Type,
    ReceiptStatus Status,
    Guid WarehouseId,
    Guid CreatedBy,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? SubmittedAtUtc,
    Guid? ReviewedBy,
    DateTimeOffset? ReviewedAtUtc,
    IReadOnlyList<ReceiptItemDto> Items)
{
    public static ReceiptDto From(Receipt r) => new(
        r.Id, r.Code, r.Type, r.Status, r.WarehouseId, r.CreatedBy, r.CreatedAtUtc,
        r.SubmittedAtUtc, r.ReviewedBy, r.ReviewedAtUtc,
        r.Items.Select(i => new ReceiptItemDto(i.ProductId, i.Quantity, i.UnitPrice)).ToList());
}
