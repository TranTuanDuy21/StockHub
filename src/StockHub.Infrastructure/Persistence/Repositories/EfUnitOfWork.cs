using Npgsql;
using StockHub.Application.Abstractions;
using StockHub.Application.Common;

namespace StockHub.Infrastructure.Persistence.Repositories;

internal sealed class EfUnitOfWork(StockHubDbContext db) : IUnitOfWork
{
    public async Task SaveChangesAsync(CancellationToken ct)
    {
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (Exception exception) when (ToConflict(exception) is { } conflict)
        {
            throw conflict;
        }
    }

    public async Task<T> ExecuteInTransactionAsync<T>(
        Func<CancellationToken, Task<T>> action, CancellationToken ct)
    {
        try
        {
            // Dispose khi chưa Commit sẽ rollback.
            await using var transaction = await db.Database.BeginTransactionAsync(ct);
            var result = await action(ct);
            await transaction.CommitAsync(ct);

            return result;
        }
        catch (Exception exception)
        {
            // Bỏ các thay đổi trong bộ nhớ của transaction đã hủy.
            db.ChangeTracker.Clear();

            if (ToConflict(exception) is { } conflict)
            {
                throw conflict;
            }

            throw;
        }
    }

    private static ConflictException? ToConflict(Exception? exception)
    {
        for (; exception is not null; exception = exception.InnerException)
        {
            if (exception is PostgresException postgres)
            {
                return postgres.SqlState switch
                {
                    PostgresErrorCodes.UniqueViolation =>
                        new ConflictException("DUPLICATE_DATA", "Data already exists."),
                    PostgresErrorCodes.ForeignKeyViolation =>
                        new ConflictException("DATA_IN_USE", "Related data prevents this change."),
                    PostgresErrorCodes.DeadlockDetected or PostgresErrorCodes.SerializationFailure =>
                        new ConflictException("CONCURRENT_UPDATE", "Data changed at the same time. Please retry."),
                    _ => null
                };
            }
        }

        return null;
    }
}
