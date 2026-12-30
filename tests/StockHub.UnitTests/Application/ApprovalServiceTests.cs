using StockHub.Application.Common;
using StockHub.Application.Features.Receipts;
using StockHub.Domain.Entities;
using StockHub.Domain.Enums;
using StockHub.Domain.Exceptions;
using Xunit;

namespace StockHub.UnitTests.Application;

public class ApprovalServiceTests
{
    private const string Raw = "raw-token";

    private readonly FakeUser _user = new() { Role = UserRole.Accountant };
    private readonly FakeUnitOfWork _unitOfWork = new();
    private readonly FakeTokens _tokens = new();
    private readonly FakeReceipts _receipts = new();
    private readonly FakeInventories _inventories = new();
    private readonly FakeUsers _users = new();
    private readonly Guid _productId = Guid.NewGuid();

    private ApprovalService CreateService(ReceiptType type, decimal quantity, out Inventory stock)
    {
        var receipt = new Receipt("PN-001", type, Guid.NewGuid(), Guid.NewGuid());
        receipt.AddItem(_productId, quantity, 1000m);
        receipt.Submit();
        _receipts.Add(receipt);
        _tokens.Add(new ApprovalToken(
            receipt.Id, _user.Id, ApprovalTokenFactory.Hash(Raw), DateTimeOffset.UtcNow.AddMinutes(30)));
        stock = _inventories.Get(receipt.WarehouseId, _productId);

        return new ApprovalService(_tokens, _receipts, _inventories,
            _users, _unitOfWork, _user, TimeProvider.System);
    }

    [Fact]
    public async Task ApproveImport_IncreasesStock()
    {
        var service = CreateService(ReceiptType.Import, 5m, out var stock);

        var result = await service.ApproveAsync(Raw);

        Assert.Equal(ReceiptStatus.Approved, result.Status);
        Assert.Equal(5m, stock.Quantity);
        Assert.Equal(1, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task ApproveExport_DecreasesStock()
    {
        var service = CreateService(ReceiptType.Export, 4m, out var stock);
        stock.Increase(10m);

        await service.ApproveAsync(Raw);

        Assert.Equal(6m, stock.Quantity);
    }

    [Fact]
    public async Task ApproveExport_WhenStockIsShort_ThrowsAndDoesNotSave()
    {
        var service = CreateService(ReceiptType.Export, 4m, out var stock);
        stock.Increase(1m);

        var error = await Assert.ThrowsAsync<DomainException>(() => service.ApproveAsync(Raw));

        Assert.Equal(DomainErrorCodes.InsufficientInventory, error.ErrorCode);
        Assert.Equal(1m, stock.Quantity);
        Assert.Equal(0, _unitOfWork.SaveCount);
    }

    [Fact]
    public async Task Reject_DoesNotChangeStock()
    {
        var service = CreateService(ReceiptType.Import, 5m, out var stock);

        var result = await service.RejectAsync(Raw);

        Assert.Equal(ReceiptStatus.Rejected, result.Status);
        Assert.Equal(0m, stock.Quantity);
    }

    [Fact]
    public async Task Token_CannotBeUsedTwice()
    {
        var service = CreateService(ReceiptType.Import, 5m, out var stock);
        await service.ApproveAsync(Raw);

        var error = await Assert.ThrowsAsync<DomainException>(() => service.ApproveAsync(Raw));

        Assert.Equal(DomainErrorCodes.ApprovalTokenAlreadyUsed, error.ErrorCode);
        Assert.Equal(5m, stock.Quantity);
    }

    [Fact]
    public async Task Preview_DoesNotConsumeToken()
    {
        var service = CreateService(ReceiptType.Import, 5m, out var stock);

        var preview = await service.PreviewAsync(Raw);
        Assert.Equal(ReceiptStatus.Pending, preview.Status);
        Assert.Equal(0m, stock.Quantity);

        var result = await service.ApproveAsync(Raw);
        Assert.Equal(ReceiptStatus.Approved, result.Status);
    }

    [Fact]
    public async Task OtherAccountant_IsForbidden()
    {
        var service = CreateService(ReceiptType.Import, 5m, out _);
        _user.Id = Guid.NewGuid();

        await Assert.ThrowsAsync<ForbiddenException>(() => service.ApproveAsync(Raw));
    }

    [Fact]
    public async Task WarehouseStaff_CannotApprove()
    {
        var service = CreateService(ReceiptType.Import, 5m, out _);
        _user.Role = UserRole.WarehouseStaff;

        await Assert.ThrowsAsync<ForbiddenException>(() => service.ApproveAsync(Raw));
    }
}
