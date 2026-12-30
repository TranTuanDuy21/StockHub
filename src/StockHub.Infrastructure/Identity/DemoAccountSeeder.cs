using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StockHub.Domain.Entities;
using StockHub.Domain.Enums;
using StockHub.Infrastructure.Persistence;

namespace StockHub.Infrastructure.Identity;

/// <summary>Tài khoản demo, chỉ cho Development. Mật khẩu đọc từ User Secrets.</summary>
public static class DemoAccountSeeder
{
    public static async Task SeedAsync(IServiceProvider services, CancellationToken ct = default)
    {
        var db = services.GetRequiredService<StockHubDbContext>();
        var users = services.GetRequiredService<UserManager<AppUser>>();
        var configuration = services.GetRequiredService<IConfiguration>();

        (string Email, string FullName, string Role)[] accounts =
        [
            ("admin@stockhub.test", "Quản trị demo", UserRoleNames.Admin),
            ("staff@stockhub.test", "Nhân viên kho demo", UserRoleNames.WarehouseStaff),
            ("accountant@stockhub.test", "Kế toán demo", UserRoleNames.Accountant)
        ];

        foreach (var (email, fullName, role) in accounts)
        {
            if (await users.FindByEmailAsync(email) is not null)
            {
                continue;
            }

            var password = configuration[$"DemoAccounts:{role}"]
                ?? throw new InvalidOperationException($"User Secrets is missing DemoAccounts:{role}.");

            // Tài khoản, hồ sơ và role cùng thành công hoặc cùng rollback.
            await using var transaction = await db.Database.BeginTransactionAsync(ct);

            var profile = new User(fullName);
            var account = new AppUser { Id = profile.Id, UserName = email, Email = email };

            Ensure(await users.CreateAsync(account, password), email);
            Ensure(await users.AddToRoleAsync(account, role), email);

            db.UserProfiles.Add(profile);
            await db.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }
    }

    private static void Ensure(IdentityResult result, string email)
    {
        if (!result.Succeeded)
        {
            throw new InvalidOperationException(
                $"Cannot create {email}: {string.Join("; ", result.Errors.Select(e => e.Description))}");
        }
    }
}
