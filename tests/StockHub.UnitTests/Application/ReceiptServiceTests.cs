using StockHub.Application.Common;
using StockHub.Application.Features.Receipts;
using StockHub.Domain.Entities;
using StockHub.Domain.Enums;
using Xunit;

namespace StockHub.UnitTests.Application;

public class ReceiptServiceTests
{
    private readonly FakeUser _user = new() { Role = UserRole.WarehouseStaff };
    private readonly FakeReceipts _receipts = new();
    private readonly FakeTokens _tokens = new();
    private readonly FakeUsers _users = new();
    private readonly FakeNotifier _notifier = new();

    private ReceiptService CreateService() => new(
        _receipts, new UnusedWarehouses(), new UnusedProducts(), _tokens,
        _users, _notifier, new FakeUnitOfWork(), _user, TimeProvider.System);

    private Receipt Existing(Guid creator)
    {
        var receipt = new Receipt("PN-001", ReceiptType.Import, Guid.NewGuid(), creator);
        _receipts.Add(receipt);
        return receipt;
    }

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("0.0001")]
    public async Task AddItem_RejectsInvalidQuantity(string quantity)
    {
        var receipt = Existing(_user.Id);
        var request = new ReceiptItemRequest(Guid.NewGuid(), decimal.Parse(quantity, System.Globalization.CultureInfo.InvariantCulture), 1m);

        await Assert.ThrowsAsync<ValidationException>(() => CreateService().AddItemAsync(receipt.Id, request));
    }

    [Fact]
    public async Task OtherStaff_CannotEditReceipt()
    {
        var receipt = Existing(Guid.NewGuid());

        await Assert.ThrowsAsync<ForbiddenException>(
            () => CreateService().RemoveItemAsync(receipt.Id, Guid.NewGuid()));
    }

    [Fact]
    public async Task Submit_StoresOnlyHashAndSendsRawToken()
    {
        var receipt = Existing(_user.Id);
        receipt.AddItem(Guid.NewGuid(), 2m, 100m);
        var accountantId = Guid.NewGuid();

        var result = await CreateService().SubmitAsync(receipt.Id, accountantId);

        var stored = Assert.Single(_tokens.Items);
        var sent = Assert.Single(_notifier.Sent);
        Assert.Equal(ReceiptStatus.Pending, result.Status);
        Assert.NotEqual(sent.RawToken, stored.TokenHash);
        Assert.Equal(ApprovalTokenFactory.Hash(sent.RawToken), stored.TokenHash);
        Assert.DoesNotContain(sent.RawToken, sent.ToString());
    }

    [Fact]
    public async Task Resend_RevokesPreviousToken()
    {
        var receipt = Existing(_user.Id);
        receipt.AddItem(Guid.NewGuid(), 2m, 100m);
        var service = CreateService();

        await service.SubmitAsync(receipt.Id, Guid.NewGuid());
        var oldHash = Assert.Single(_tokens.Items).TokenHash;
        await service.ResendApprovalAsync(receipt.Id, Guid.NewGuid());

        Assert.NotEqual(oldHash, Assert.Single(_tokens.Items).TokenHash);
    }
}
