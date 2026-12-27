using System;
using StockHub.Domain.Common;
using StockHub.Domain.Exceptions;
namespace StockHub.Domain.Entities;

public class Inventory : BaseEntity
{
    public Guid WarehouseId { get; private set; }

    public Guid ProductId { get; private set; }

    public decimal Quantity { get; private set; }

    private Inventory()
    {
    }

    public Inventory(
        Guid warehouseId,
        Guid productId)
    {
        if (warehouseId == Guid.Empty)
        {
            throw new ArgumentException(
                "Warehouse ID is required.",
                nameof(warehouseId));
        }

        if (productId == Guid.Empty)
        {
            throw new ArgumentException(
                "Product ID is required.",
                nameof(productId));
        }

        WarehouseId = warehouseId;
        ProductId = productId;
        Quantity = 0m;
    }

    public void Increase(decimal quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException(
                "Import quantity must be greater than zero.",
                nameof(quantity));
        }

        Quantity += quantity;

        MarkUpdated();
    }

    public void Decrease(decimal quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException(
                "Export quantity must be greater than zero.",
                nameof(quantity));
        }

        if (quantity > Quantity)
{
    throw new DomainException(
        DomainErrorCodes.InsufficientInventory,
        "Insufficient inventory quantity.");
}
        Quantity -= quantity;

        MarkUpdated();
    }
}