using System;
using StockHub.Domain.Common;

namespace StockHub.Domain.Entities;

public class ReceiptItem : BaseEntity
{
    public Guid ReceiptId { get; private set; }

    public Guid ProductId { get; private set; }

    public decimal Quantity { get; private set; }

    public decimal UnitPrice { get; private set; }

    private ReceiptItem()
    {
    }

    internal ReceiptItem(
        Guid receiptId,
        Guid productId,
        decimal quantity,
        decimal unitPrice)
    {
        if (receiptId == Guid.Empty)
        {
            throw new ArgumentException(
                "Receipt ID is required.",
                nameof(receiptId));
        }

        if (productId == Guid.Empty)
        {
            throw new ArgumentException(
                "Product ID is required.",
                nameof(productId));
        }

        ValidateDetails(quantity, unitPrice);

        ReceiptId = receiptId;
        ProductId = productId;
        Quantity = quantity;
        UnitPrice = unitPrice;
    }

    internal void Update(
        decimal quantity,
        decimal unitPrice)
    {
        ValidateDetails(quantity, unitPrice);

        Quantity = quantity;
        UnitPrice = unitPrice;

        MarkUpdated();
    }

    private static void ValidateDetails(
        decimal quantity,
        decimal unitPrice)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException(
                "Quantity must be greater than zero.",
                nameof(quantity));
        }

        if (unitPrice < 0)
        {
            throw new ArgumentException(
                "Unit price cannot be negative.",
                nameof(unitPrice));
        }
    }
}