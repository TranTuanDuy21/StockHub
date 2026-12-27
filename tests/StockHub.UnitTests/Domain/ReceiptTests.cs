using System;
using StockHub.Domain.Entities;
using StockHub.Domain.Enums;
using StockHub.Domain.Exceptions;
using Xunit;

namespace StockHub.UnitTests.Domain;

public class ReceiptTests
{
    private static Receipt CreateReceipt()
    {
        return new Receipt(
            "PN-001",
            ReceiptType.Import,
            Guid.NewGuid(),
            Guid.NewGuid());
    }

    [Fact]
    public void NewReceipt_ShouldBeDraft()
    {
        var receipt = CreateReceipt();

        Assert.Equal("PN-001", receipt.Code);
        Assert.Equal(ReceiptType.Import, receipt.Type);
        Assert.Equal(ReceiptStatus.Draft, receipt.Status);
        Assert.Empty(receipt.Items);
    }

    [Fact]
    public void DraftReceipt_CanAddUpdateAndRemoveItem()
    {
        var receipt = CreateReceipt();
        var productId = Guid.NewGuid();

        receipt.AddItem(productId, 10m, 50000m);

        var item = Assert.Single(receipt.Items);

        Assert.Equal(receipt.Id, item.ReceiptId);
        Assert.Equal(productId, item.ProductId);
        Assert.Equal(10m, item.Quantity);
        Assert.Equal(50000m, item.UnitPrice);

        receipt.UpdateItem(productId, 20m, 60000m);

        Assert.Equal(20m, item.Quantity);
        Assert.Equal(60000m, item.UnitPrice);

        receipt.RemoveItem(productId);

        Assert.Empty(receipt.Items);
    }

    [Fact]
    public void DuplicateProduct_ShouldBeRejected()
    {
        var receipt = CreateReceipt();
        var productId = Guid.NewGuid();

        receipt.AddItem(productId, 10m, 50000m);

        var exception = Assert.Throws<DomainException>(
            () => receipt.AddItem(productId, 5m, 50000m));

        Assert.Equal(
            DomainErrorCodes.DuplicateReceiptProduct,
            exception.ErrorCode);

        Assert.Single(receipt.Items);
    }

    [Fact]
    public void MissingProduct_ShouldBeRejected()
    {
        var receipt = CreateReceipt();
        var productId = Guid.NewGuid();

        var exception = Assert.Throws<DomainException>(
            () => receipt.RemoveItem(productId));

        Assert.Equal(
            DomainErrorCodes.ReceiptProductNotFound,
            exception.ErrorCode);
    }

    [Fact]
    public void InvalidReceiptItem_ShouldBeRejected()
    {
        var receipt = CreateReceipt();

        Assert.ThrowsAny<ArgumentException>(
            () => receipt.AddItem(
                Guid.NewGuid(), 0m, 50000m));

        Assert.ThrowsAny<ArgumentException>(
            () => receipt.AddItem(
                Guid.NewGuid(), 10m, -1000m));

        Assert.Empty(receipt.Items);
    }

    [Fact]
    public void EmptyReceipt_CannotBeSubmitted()
    {
        var receipt = CreateReceipt();

        var exception = Assert.Throws<DomainException>(
            () => receipt.Submit());

        Assert.Equal(
            DomainErrorCodes.EmptyReceipt,
            exception.ErrorCode);

        Assert.Equal(ReceiptStatus.Draft, receipt.Status);
    }

    [Fact]
    public void DraftReceipt_CannotBeApproved()
    {
        var receipt = CreateReceipt();

        var exception = Assert.Throws<DomainException>(
            () => receipt.Approve(Guid.NewGuid()));

        Assert.Equal(
            DomainErrorCodes.ReceiptNotPending,
            exception.ErrorCode);
    }

    [Fact]
    public void Receipt_CanBeSubmittedAndApproved()
    {
        var receipt = CreateReceipt();
        var productId = Guid.NewGuid();
        var accountantId = Guid.NewGuid();

        receipt.AddItem(productId, 10m, 50000m);

        receipt.Submit();

        Assert.Equal(ReceiptStatus.Pending, receipt.Status);
        Assert.NotNull(receipt.SubmittedAtUtc);

        receipt.Approve(accountantId);

        Assert.Equal(ReceiptStatus.Approved, receipt.Status);
        Assert.Equal(accountantId, receipt.ReviewedBy);
        Assert.NotNull(receipt.ReviewedAtUtc);
    }

    [Fact]
    public void ApprovedReceipt_CannotBeModified()
    {
        var receipt = CreateReceipt();
        var productId = Guid.NewGuid();

        receipt.AddItem(productId, 10m, 50000m);

        receipt.Submit();
        receipt.Approve(Guid.NewGuid());

        var exception = Assert.Throws<DomainException>(
            () => receipt.UpdateItem(
                productId, 20m, 60000m));

        Assert.Equal(
            DomainErrorCodes.ReceiptNotDraft,
            exception.ErrorCode);

        Assert.Equal(
            10m, Assert.Single(receipt.Items).Quantity);
    }

    [Fact]
    public void RejectedReceipt_CannotBeApprovedAgain()
    {
        var receipt = CreateReceipt();

        receipt.AddItem(
            Guid.NewGuid(), 10m, 50000m);

        receipt.Submit();
        receipt.Reject(Guid.NewGuid());

        Assert.Equal(ReceiptStatus.Rejected, receipt.Status);

        var exception = Assert.Throws<DomainException>(
            () => receipt.Approve(Guid.NewGuid()));

        Assert.Equal(
            DomainErrorCodes.ReceiptNotPending,
            exception.ErrorCode);

        Assert.Equal(ReceiptStatus.Rejected, receipt.Status);
    }
}