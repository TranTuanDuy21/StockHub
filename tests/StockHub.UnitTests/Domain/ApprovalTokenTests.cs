using System;
using StockHub.Domain.Entities;
using StockHub.Domain.Exceptions;
using Xunit;

namespace StockHub.UnitTests.Domain;

public class ApprovalTokenTests
{
    private static ApprovalToken CreateToken()
    {
        return new ApprovalToken(
            Guid.NewGuid(),
            Guid.NewGuid(),
            new string('A', 64),
            DateTimeOffset.UtcNow.AddMinutes(30));
    }

    [Fact]
    public void NewToken_ShouldBeUsable()
    {
        var token = CreateToken();
        var now = token.CreatedAtUtc.AddMinutes(1);

        Assert.False(token.IsUsed);
        Assert.False(token.IsExpired(now));

        Assert.True(
            token.CanBeUsedBy(token.AccountantId, now));
    }

    [Fact]
    public void InvalidTokenHash_ShouldBeRejected()
    {
        Assert.ThrowsAny<ArgumentException>(
            () => new ApprovalToken(
                Guid.NewGuid(),
                Guid.NewGuid(),
                "invalid-hash",
                DateTimeOffset.UtcNow.AddMinutes(30)));
    }

    [Fact]
    public void InvalidIdentifiers_ShouldBeRejected()
    {
        Assert.ThrowsAny<ArgumentException>(
            () => new ApprovalToken(
                Guid.Empty,
                Guid.NewGuid(),
                new string('A', 64),
                DateTimeOffset.UtcNow.AddMinutes(30)));

        Assert.ThrowsAny<ArgumentException>(
            () => new ApprovalToken(
                Guid.NewGuid(),
                Guid.Empty,
                new string('A', 64),
                DateTimeOffset.UtcNow.AddMinutes(30)));
    }

    [Fact]
    public void InvalidExpiration_ShouldBeRejected()
    {
        Assert.ThrowsAny<ArgumentException>(
            () => new ApprovalToken(
                Guid.NewGuid(),
                Guid.NewGuid(),
                new string('A', 64),
                DateTimeOffset.UtcNow.AddMinutes(-1)));
    }

    [Fact]
    public void WrongAccountant_CannotUseToken()
    {
        var token = CreateToken();
        var now = token.CreatedAtUtc.AddMinutes(1);
        var anotherAccountant = Guid.NewGuid();

        Assert.False(
            token.CanBeUsedBy(anotherAccountant, now));

        var exception = Assert.Throws<DomainException>(
            () => token.MarkUsed(anotherAccountant, now));

        Assert.Equal(
            DomainErrorCodes.ApprovalTokenWrongAccountant,
            exception.ErrorCode);

        Assert.False(token.IsUsed);
    }

    [Fact]
    public void ExpiredToken_CannotBeUsed()
    {
        var token = CreateToken();
        var now = token.ExpiresAtUtc;

        Assert.True(token.IsExpired(now));

        Assert.False(
            token.CanBeUsedBy(token.AccountantId, now));

        var exception = Assert.Throws<DomainException>(
            () => token.MarkUsed(token.AccountantId, now));

        Assert.Equal(
            DomainErrorCodes.ApprovalTokenExpired,
            exception.ErrorCode);

        Assert.False(token.IsUsed);
    }

    [Fact]
    public void Token_CannotBeUsedBeforeCreation()
    {
        var token = CreateToken();
        var now = token.CreatedAtUtc.AddSeconds(-1);

        var exception = Assert.Throws<DomainException>(
            () => token.MarkUsed(token.AccountantId, now));

        Assert.Equal(
            DomainErrorCodes.ApprovalTokenInvalidUsageTime,
            exception.ErrorCode);

        Assert.False(token.IsUsed);
    }

    [Fact]
    public void Token_CanOnlyBeUsedOnce()
    {
        var token = CreateToken();
        var now = token.CreatedAtUtc.AddMinutes(1);

        token.MarkUsed(token.AccountantId, now);

        Assert.True(token.IsUsed);
        Assert.Equal(now, token.UsedAtUtc);

        Assert.False(
            token.CanBeUsedBy(token.AccountantId, now));

        var exception = Assert.Throws<DomainException>(
            () => token.MarkUsed(token.AccountantId, now));

        Assert.Equal(
            DomainErrorCodes.ApprovalTokenAlreadyUsed,
            exception.ErrorCode);
    }
}