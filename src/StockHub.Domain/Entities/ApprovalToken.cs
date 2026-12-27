using System;
using System.Linq;
using StockHub.Domain.Common;
using StockHub.Domain.Exceptions;
namespace StockHub.Domain.Entities;

public class ApprovalToken : BaseEntity
{
    public Guid ReceiptId { get; private set; }

    public Guid AccountantId { get; private set; }

    public string TokenHash { get; private set; }
        = string.Empty;

    public DateTimeOffset ExpiresAtUtc { get; private set; }

    public DateTimeOffset? UsedAtUtc { get; private set; }

    public bool IsUsed => UsedAtUtc.HasValue;

    private ApprovalToken()
    {
    }

    public ApprovalToken(
        Guid receiptId,
        Guid accountantId,
        string tokenHash,
        DateTimeOffset expiresAtUtc)
    {
        if (receiptId == Guid.Empty)
        {
            throw new ArgumentException(
                "Receipt ID is required.",
                nameof(receiptId));
        }

        if (accountantId == Guid.Empty)
        {
            throw new ArgumentException(
                "Accountant ID is required.",
                nameof(accountantId));
        }

        if (string.IsNullOrWhiteSpace(tokenHash)
            || tokenHash.Length != 64
            || !tokenHash.All(Uri.IsHexDigit))
        {
            throw new ArgumentException(
                "Token hash must contain 64 hexadecimal characters.",
                nameof(tokenHash));
        }

        if (expiresAtUtc <= CreatedAtUtc)
        {
            throw new ArgumentException(
                "Token expiration must be in the future.",
                nameof(expiresAtUtc));
        }

        ReceiptId = receiptId;
        AccountantId = accountantId;
        TokenHash = tokenHash.ToUpperInvariant();
        ExpiresAtUtc = expiresAtUtc.ToUniversalTime();
    }

    public bool IsExpired(DateTimeOffset utcNow)
    {
        return utcNow >= ExpiresAtUtc;
    }

    public bool CanBeUsedBy(
        Guid accountantId,
        DateTimeOffset utcNow)
    {
        return accountantId != Guid.Empty
            && accountantId == AccountantId
            && utcNow >= CreatedAtUtc
            && !IsUsed
            && !IsExpired(utcNow);
    }

    public void MarkUsed(
        Guid accountantId,
        DateTimeOffset utcNow)
    {
        if (accountantId != AccountantId)
        {
            throw new DomainException(
                DomainErrorCodes.ApprovalTokenWrongAccountant,
                "This token belongs to another accountant.");
        }

        if (IsUsed)
        {
            throw new DomainException(
                DomainErrorCodes.ApprovalTokenAlreadyUsed,
                "Approval token has already been used.");
        }

        if (IsExpired(utcNow))
        {
            throw new DomainException(
                DomainErrorCodes.ApprovalTokenExpired,
                "Approval token has expired.");
        }

        if (utcNow < CreatedAtUtc)
        {
            throw new DomainException(
                DomainErrorCodes.ApprovalTokenInvalidUsageTime,
                "Invalid token usage time.");
        }

        UsedAtUtc = utcNow.ToUniversalTime();

        MarkUpdated();
    }
}