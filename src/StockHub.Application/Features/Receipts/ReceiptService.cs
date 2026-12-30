using StockHub.Application.Abstractions;
using StockHub.Application.Common;
using StockHub.Domain.Entities;
using StockHub.Domain.Enums;

namespace StockHub.Application.Features.Receipts;

/// <summary>Lập và theo dõi phiếu nhập/xuất. Việc duyệt nằm ở ApprovalService.</summary>
public sealed class ReceiptService(
    IReceiptRepository receipts,
    IWarehouseRepository warehouses,
    IProductRepository products,
    IApprovalTokenRepository tokens,
    IUserDirectory users,
    IApprovalNotifier notifier,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    TimeProvider clock)
{
    // Đề xuất, cần xác nhận với giảng viên.
    public static readonly TimeSpan TokenLifetime = TimeSpan.FromMinutes(30);

    public async Task<PagedResult<ReceiptDto>> ListAsync(
        ReceiptStatus? status, PageRequest page, CancellationToken ct = default)
        => (await receipts.ListAsync(status, page.Normalize(), ct)).Map(ReceiptDto.From);

    public async Task<ReceiptDto> GetAsync(Guid id, CancellationToken ct = default)
        => ReceiptDto.From(await receipts.GetAsync(id, ct) ?? throw new NotFoundException("Receipt"));

    public async Task<ReceiptDto> CreateAsync(CreateReceiptRequest request, CancellationToken ct = default)
    {
        Guard.Role(currentUser, UserRole.WarehouseStaff);
        var code = Guard.Text(request.Code, "Code", 50).ToUpperInvariant();

        if (!Enum.IsDefined(request.Type))
        {
            throw new ValidationException("Invalid receipt type.");
        }

        if (await warehouses.GetAsync(request.WarehouseId, ct) is null)
        {
            throw new ValidationException("Warehouse does not exist.");
        }

        if (await receipts.CodeExistsAsync(code, ct))
        {
            throw new ConflictException("RECEIPT_CODE_EXISTS", "Receipt code already exists.");
        }

        var receipt = new Receipt(code, request.Type, request.WarehouseId, currentUser.Id);
        receipts.Add(receipt);
        await unitOfWork.SaveChangesAsync(ct);

        return ReceiptDto.From(receipt);
    }

    public Task<ReceiptDto> AddItemAsync(Guid receiptId, ReceiptItemRequest item, CancellationToken ct = default)
        => EditDraftAsync(receiptId, async (receipt, token) =>
        {
            ValidateItem(item);

            if (await products.GetAsync(item.ProductId, token) is null)
            {
                throw new ValidationException("Product does not exist.");
            }

            receipt.AddItem(item.ProductId, item.Quantity, item.UnitPrice);
        }, ct);

    public Task<ReceiptDto> UpdateItemAsync(Guid receiptId, ReceiptItemRequest item, CancellationToken ct = default)
        => EditDraftAsync(receiptId, (receipt, _) =>
        {
            ValidateItem(item);
            receipt.UpdateItem(item.ProductId, item.Quantity, item.UnitPrice);
            return Task.CompletedTask;
        }, ct);

    public Task<ReceiptDto> RemoveItemAsync(Guid receiptId, Guid productId, CancellationToken ct = default)
        => EditDraftAsync(receiptId, (receipt, _) =>
        {
            receipt.RemoveItem(productId);
            return Task.CompletedTask;
        }, ct);

    public Task<ReceiptDto> SubmitAsync(Guid receiptId, Guid accountantId, CancellationToken ct = default)
        => IssueTokenAsync(receiptId, accountantId, receipt => receipt.Submit(), ct);

    /// <summary>Gửi lại liên kết (email lỗi, token hết hạn, đổi kế toán). Token cũ bị thu hồi.</summary>
    public Task<ReceiptDto> ResendApprovalAsync(Guid receiptId, Guid accountantId, CancellationToken ct = default)
        => IssueTokenAsync(receiptId, accountantId, receipt =>
        {
            if (receipt.Status != ReceiptStatus.Pending)
            {
                throw new ConflictException("RECEIPT_NOT_PENDING", "Only pending receipts can be resent.");
            }
        }, ct);

    private async Task<ReceiptDto> IssueTokenAsync(
        Guid receiptId, Guid accountantId, Action<Receipt> transition, CancellationToken ct)
    {
        Guard.Role(currentUser, UserRole.WarehouseStaff);

        var (dto, message) = await unitOfWork.ExecuteInTransactionAsync(async token =>
        {
            var receipt = await LoadOwnForUpdateAsync(receiptId, token);
            var email = await users.GetActiveAccountantEmailAsync(accountantId, token)
                ?? throw new ValidationException("Accountant does not exist or is inactive.");

            transition(receipt);

            var rawToken = ApprovalTokenFactory.CreateRawToken();
            var expiresAt = clock.GetUtcNow() + TokenLifetime;

            await tokens.DeleteUnusedAsync(receipt.Id, token);
            tokens.Add(new ApprovalToken(
                receipt.Id, accountantId, ApprovalTokenFactory.Hash(rawToken), expiresAt));
            await unitOfWork.SaveChangesAsync(token);

            return (ReceiptDto.From(receipt),
                new ApprovalRequest(email, receipt.Id, receipt.Code, rawToken, expiresAt));
        }, ct);

        // Gửi sau khi commit: không bao giờ gửi link cho dữ liệu đã rollback.
        // Nếu gửi lỗi, dùng ResendApprovalAsync (mục 2.25 sẽ thay bằng outbox).
        await notifier.SendApprovalRequestAsync(message, ct);

        return dto;
    }

    private async Task<ReceiptDto> EditDraftAsync(
        Guid receiptId, Func<Receipt, CancellationToken, Task> edit, CancellationToken ct)
    {
        Guard.Role(currentUser, UserRole.WarehouseStaff);

        return await unitOfWork.ExecuteInTransactionAsync(async token =>
        {
            var receipt = await LoadOwnForUpdateAsync(receiptId, token);
            await edit(receipt, token);
            await unitOfWork.SaveChangesAsync(token);

            return ReceiptDto.From(receipt);
        }, ct);
    }

    private async Task<Receipt> LoadOwnForUpdateAsync(Guid receiptId, CancellationToken ct)
    {
        var receipt = await receipts.GetForUpdateAsync(receiptId, ct)
            ?? throw new NotFoundException("Receipt");

        // Giả định: nhân viên chỉ sửa/gửi phiếu do chính mình lập.
        if (receipt.CreatedBy != currentUser.Id)
        {
            throw new ForbiddenException("Only the creator can change this receipt.");
        }

        return receipt;
    }

    private static void ValidateItem(ReceiptItemRequest item)
    {
        Guard.Decimal(item.Quantity, "Quantity", 3, allowZero: false);
        Guard.Decimal(item.UnitPrice, "UnitPrice", 2, allowZero: true);
    }
}
