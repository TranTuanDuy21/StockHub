using Microsoft.EntityFrameworkCore;
using StockHub.Application.Abstractions;
using StockHub.Domain.Enums;

namespace StockHub.Infrastructure.Persistence.Repositories;

internal sealed class UserDirectory(StockHubDbContext db) : IUserDirectory
{
    public Task<bool> IsActiveAsync(Guid userId, CancellationToken ct)
        => db.UserProfiles.AnyAsync(x => x.Id == userId && x.IsActive, ct);

    public Task<string?> GetActiveAccountantEmailAsync(Guid userId, CancellationToken ct)
        => (from profile in db.UserProfiles
            join account in db.Users on profile.Id equals account.Id
            join userRole in db.UserRoles on account.Id equals userRole.UserId
            join role in db.Roles on userRole.RoleId equals role.Id
            where profile.Id == userId && profile.IsActive && role.Name == UserRoleNames.Accountant
            select account.Email).FirstOrDefaultAsync(ct);
}
