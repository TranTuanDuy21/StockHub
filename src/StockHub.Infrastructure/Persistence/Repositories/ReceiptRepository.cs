using Microsoft.EntityFrameworkCore;
using StockHub.Application.Abstractions;
using StockHub.Application.Common;
using StockHub.Domain.Entities;
using StockHub.Domain.Enums;

namespace StockHub.Infrastructure.Persistence.Repositories;

internal sealed class ReceiptRepository(StockHubDbContext db) : IReceiptRepository
{
    public Task<Receipt?> GetAsync(Guid id, CancellationToken ct)
        => db.Receipts.Include(x => x.Items).FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<Receipt?> GetForUpdateAsync(Guid id, CancellationToken ct)
    {
        // Khóa dòng phiếu đến hết transaction, sau đó mới đọc dữ liệu.
        await db.Database.ExecuteSqlAsync(
            $"""SELECT 1 FROM "StockReceipts" WHERE "Id" = {id} FOR UPDATE""", ct);

        return await GetAsync(id, ct);
    }

    public Task<PagedResult<Receipt>> ListAsync(ReceiptStatus? status, PageRequest page, CancellationToken ct)
    {
        var query = db.Receipts.AsNoTracking().Include(x => x.Items).AsQueryable();

        if (status is not null)
        {
            query = query.Where(x => x.Status == status);
        }

        if (page.Search is not null)
        {
            var pattern = $"%{QueryHelpers.EscapeLike(page.Search)}%";
            query = query.Where(x => EF.Functions.ILike(x.Code, pattern, QueryHelpers.LikeEscape));
        }

        return query.OrderByDescending(x => x.CreatedAtUtc).ThenBy(x => x.Id).ToPagedAsync(page, ct);
    }

    public Task<bool> CodeExistsAsync(string code, CancellationToken ct)
        => db.Receipts.AnyAsync(x => x.Code == code, ct);

    public void Add(Receipt receipt) => db.Receipts.Add(receipt);
}
