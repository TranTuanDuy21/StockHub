using Microsoft.EntityFrameworkCore;
using StockHub.Application.Abstractions;
using StockHub.Domain.Entities;

namespace StockHub.Infrastructure.Persistence.Repositories;

internal sealed class ApprovalTokenRepository(StockHubDbContext db) : IApprovalTokenRepository
{
    public async Task<ApprovalToken?> GetByHashForUpdateAsync(string tokenHash, CancellationToken ct)
    {
        // Request thứ hai phải chờ, rồi đọc được UsedAtUtc đã cập nhật.
        await db.Database.ExecuteSqlAsync(
            $"""SELECT 1 FROM "ApprovalTokens" WHERE "TokenHash" = {tokenHash} FOR UPDATE""", ct);

        return await db.ApprovalTokens.FirstOrDefaultAsync(x => x.TokenHash == tokenHash, ct);
    }

    public Task DeleteUnusedAsync(Guid receiptId, CancellationToken ct)
        => db.ApprovalTokens
            .Where(x => x.ReceiptId == receiptId && x.UsedAtUtc == null)
            .ExecuteDeleteAsync(ct);

    public void Add(ApprovalToken token) => db.ApprovalTokens.Add(token);
}
