using System;
using System.Collections.Generic;
using System.Linq;
using StockHub.Domain.Common;
using StockHub.Domain.Enums;
using StockHub.Domain.Exceptions;
namespace StockHub.Domain.Entities;

public class Receipt : BaseEntity
{
    public string Code { get; private set; } = string.Empty;

    public ReceiptType Type { get; private set; }

    public ReceiptStatus Status { get; private set; }

    public Guid WarehouseId { get; private set; }

    public Guid CreatedBy { get; private set; }

    public DateTimeOffset? SubmittedAtUtc { get; private set; }

    public Guid? ReviewedBy { get; private set; }

    public DateTimeOffset? ReviewedAtUtc { get; private set; }

    private readonly List<ReceiptItem> _items = new();

    public IReadOnlyCollection<ReceiptItem> Items
        => _items.AsReadOnly();

    private Receipt()
    {
    }

    public Receipt(
        string code,
        ReceiptType type,
        Guid warehouseId,
        Guid createdBy)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new ArgumentException(
                "Receipt code is required.",
                nameof(code));
        }

        code = code.Trim();

        if (code.Length > 50)
        {
            throw new ArgumentException(
                "Receipt code cannot exceed 50 characters.",
                nameof(code));
        }

        if (!Enum.IsDefined(type))
        {
            throw new ArgumentException(
                "Invalid receipt type.",
                nameof(type));
        }

        if (warehouseId == Guid.Empty)
        {
            throw new ArgumentException(
                "Warehouse ID is required.",
                nameof(warehouseId));
        }

        if (createdBy == Guid.Empty)
        {
            throw new ArgumentException(
                "Creator ID is required.",
                nameof(createdBy));
        }

        Code = code;
        Type = type;
        WarehouseId = warehouseId;
        CreatedBy = createdBy;

        Status = ReceiptStatus.Draft;
    }

    public void AddItem(
        Guid productId,
        decimal quantity,
        decimal unitPrice)
    {
        EnsureDraft();

       if (_items.Any(x => x.ProductId == productId))
{
    throw new DomainException(
        DomainErrorCodes.DuplicateReceiptProduct,
        "Product already exists in this receipt.");
}

        var item = new ReceiptItem(
            Id,
            productId,
            quantity,
            unitPrice);

        _items.Add(item);

        MarkUpdated();
    }

    public void UpdateItem(
        Guid productId,
        decimal quantity,
        decimal unitPrice)
    {
        EnsureDraft();

        var item = FindItem(productId);

        item.Update(quantity, unitPrice);

        MarkUpdated();
    }

    public void RemoveItem(Guid productId)
    {
        EnsureDraft();

        var item = FindItem(productId);

        _items.Remove(item);

        MarkUpdated();
    }

    public void Submit()
    {
        EnsureDraft();

        if (_items.Count == 0)
{
    throw new DomainException(
        DomainErrorCodes.EmptyReceipt,
        "Receipt must contain at least one item.");
}
        Status = ReceiptStatus.Pending;
        SubmittedAtUtc = DateTimeOffset.UtcNow;

        MarkUpdated();
    }

    public void Approve(Guid reviewedBy)
    {
        Review(reviewedBy, ReceiptStatus.Approved);
    }

    public void Reject(Guid reviewedBy)
    {
        Review(reviewedBy, ReceiptStatus.Rejected);
    }

    private void Review(
        Guid reviewedBy,
        ReceiptStatus newStatus)
    {
        if (Status != ReceiptStatus.Pending)
{
    throw new DomainException(
        DomainErrorCodes.ReceiptNotPending,
        "Only pending receipts can be reviewed.");
}

        if (reviewedBy == Guid.Empty)
        {
            throw new ArgumentException(
                "Reviewer ID is required.",
                nameof(reviewedBy));
        }

        Status = newStatus;
        ReviewedBy = reviewedBy;
        ReviewedAtUtc = DateTimeOffset.UtcNow;

        MarkUpdated();
    }

    private ReceiptItem FindItem(Guid productId)
    {
        return _items.FirstOrDefault(
            x => x.ProductId == productId)
            ?? throw new DomainException(
                DomainErrorCodes.ReceiptProductNotFound,
                "Product not found in this receipt.");
    }

    private void EnsureDraft()
    {
        if (Status != ReceiptStatus.Draft)
        {
            throw new DomainException(
                DomainErrorCodes.ReceiptNotDraft,
                "Only draft receipts can be modified.");
        }
    }
}