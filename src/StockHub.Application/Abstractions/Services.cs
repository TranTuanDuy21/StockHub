using StockHub.Domain.Enums;

namespace StockHub.Application.Abstractions;

/// <summary>Người dùng đã xác thực, API lấy từ JWT. Không bao giờ nhận từ body request.</summary>
public interface ICurrentUser
{
    Guid Id { get; }
    UserRole Role { get; }
}

public interface IUserDirectory
{
    Task<bool> IsActiveAsync(Guid userId, CancellationToken ct);

    /// <summary>Trả về email nếu tài khoản đang hoạt động và có role Accountant; ngược lại null.</summary>
    Task<string?> GetActiveAccountantEmailAsync(Guid userId, CancellationToken ct);
}

public interface IUnitOfWork
{
    Task SaveChangesAsync(CancellationToken ct);

    /// <summary>
    /// Chạy action trong một transaction: commit khi thành công, rollback khi có exception.
    /// </summary>
    Task<T> ExecuteInTransactionAsync<T>(Func<CancellationToken, Task<T>> action, CancellationToken ct);
}

public interface IApprovalNotifier
{
    /// <summary>Gửi liên kết duyệt. Không được ghi raw token vào log.</summary>
    Task SendApprovalRequestAsync(ApprovalRequest request, CancellationToken ct);
}

public sealed record ApprovalRequest(
    string AccountantEmail,
    Guid ReceiptId,
    string ReceiptCode,
    string RawToken,
    DateTimeOffset ExpiresAtUtc)
{
    // Ghi đè để raw token không lọt vào log khi record bị in ra.
    public override string ToString() => $"ApprovalRequest {{ ReceiptCode = {ReceiptCode} }}";
}
