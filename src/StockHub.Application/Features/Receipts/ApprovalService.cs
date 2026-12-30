using StockHub.Application.Abstractions;
using StockHub.Application.Common;
using StockHub.Domain.Entities;
using StockHub.Domain.Enums;

namespace StockHub.Application.Features.Receipts;

/// <summary>Kế toán xem và xác nhận phiếu qua liên kết dùng một lần.</summary>
public sealed class ApprovalService(
    IApprovalTokenRepository tokens,
    IReceiptRepository receipts,
    IInventoryRepository inventories,
    IUserDirectory users,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider clock)
{
    /// <summary>Dùng cho GET: chỉ đọc, không tiêu thụ token.</summary>
    public async Task<ReceiptDto> PreviewAsync(string rawToken, CancellationToken ct = default)
    {
        await EnsureActiveAccountantAsync(ct);

        return await unitOfWork.ExecuteInTransactionAsync(async token =>
        {
            var approval = await FindTokenAsync(rawToken, token);

            if (!approval.CanBeUsedBy(currentUser.Id, clock.GetUtcNow()))
            {
                throw new ConflictException("APPROVAL_LINK_UNUSABLE", "This approval link cannot be used.");
            }

            var receipt = await receipts.GetAsync(approval.ReceiptId, token)
                ?? throw new NotFoundException("Receipt");

            return ReceiptDto.From(receipt);
        }, ct);
    }

    public Task<ReceiptDto> ApproveAsync(string rawToken, CancellationToken ct = default)
        => ReviewAsync(rawToken, async (receipt, token) =>
        {
            receipt.Approve(currentUser.Id);
            await ApplyStockAsync(receipt, token);
        }, ct);

    public Task<ReceiptDto> RejectAsync(string rawToken, CancellationToken ct = default)
        => ReviewAsync(rawToken, (receipt, _) =>
        {
            receipt.Reject(currentUser.Id);
            return Task.CompletedTask;
        }, ct);

    private async Task<ReceiptDto> ReviewAsync(
        string rawToken, Func<Receipt, CancellationToken, Task> review, CancellationToken ct)
    {
        await EnsureActiveAccountantAsync(ct);

        // Token, trạng thái phiếu và tồn kho cùng commit hoặc cùng rollback.
        return await unitOfWork.ExecuteInTransactionAsync(async token =>
        {
            var approval = await FindTokenAsync(rawToken, token);
            approval.MarkUsed(currentUser.Id, clock.GetUtcNow());

            var receipt = await receipts.GetForUpdateAsync(approval.ReceiptId, token)
                ?? throw new NotFoundException("Receipt");

            await review(receipt, token);
            await unitOfWork.SaveChangesAsync(token);

            return ReceiptDto.From(receipt);
        }, ct);
    }

    private async Task ApplyStockAsync(Receipt receipt, CancellationToken ct)
    {
        // Khóa theo thứ tự cố định để hai phiếu chung sản phẩm không deadlock.
        foreach (var item in receipt.Items.OrderBy(i => i.ProductId))
        {
            var stock = await inventories.GetOrCreateForUpdateAsync(
                receipt.WarehouseId, item.ProductId, ct);

            if (receipt.Type == ReceiptType.Import)
            {
                stock.Increase(item.Quantity);
            }
            else
            {
                stock.Decrease(item.Quantity);
            }
        }
    }

    private async Task EnsureActiveAccountantAsync(CancellationToken ct)
    {
        Guard.Role(currentUser, UserRole.Accountant);

        if (!await users.IsActiveAsync(currentUser.Id, ct))
        {
            throw new ForbiddenException("Account is inactive.");
        }
    }

    private async Task<ApprovalToken> FindTokenAsync(string rawToken, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(rawToken) || rawToken.Length > 128)
        {
            throw new NotFoundException("Approval link");
        }

        var approval = await tokens.GetByHashForUpdateAsync(ApprovalTokenFactory.Hash(rawToken), ct)
            ?? throw new NotFoundException("Approval link");

        // Không tiết lộ thông tin phiếu cho kế toán khác.
        if (approval.AccountantId != currentUser.Id)
        {
            throw new ForbiddenException("This approval link belongs to another accountant.");
        }

        return approval;
    }
}
