using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using StockHub.Application.Abstractions;

namespace StockHub.Infrastructure.Identity;

public sealed record LoginResult(string AccessToken, DateTimeOffset ExpiresAtUtc);

public sealed class AuthService(
    UserManager<AppUser> users,
    IUserDirectory directory,
    IOptions<JwtSettings> options,
    TimeProvider clock)
{
    /// <summary>Trả về null cho mọi lý do thất bại để không lộ email nào tồn tại.</summary>
    public async Task<LoginResult?> LoginAsync(string email, string password, CancellationToken ct)
    {
        var user = await users.FindByEmailAsync(email);

        if (user is null)
        {
            // Tốn thời gian tương đương một lần kiểm tra mật khẩu thật.
            users.PasswordHasher.HashPassword(new AppUser(), password);
            return null;
        }

        if (await users.IsLockedOutAsync(user))
        {
            return null;
        }

        if (!await users.CheckPasswordAsync(user, password))
        {
            await users.AccessFailedAsync(user);
            return null;
        }

        if (!await directory.IsActiveAsync(user.Id, ct))
        {
            return null;
        }

        var roles = await users.GetRolesAsync(user);

        if (roles.Count != 1)
        {
            return null;
        }

        await users.ResetAccessFailedCountAsync(user);

        return CreateToken(user.Id, roles[0]);
    }

    private LoginResult CreateToken(Guid userId, string role)
    {
        var settings = options.Value;
        var now = clock.GetUtcNow();
        var expires = now.AddMinutes(settings.AccessTokenMinutes);

        var token = new JwtSecurityToken(
            settings.Issuer,
            settings.Audience,
            [
                new Claim("sub", userId.ToString()),
                new Claim("role", role),
                new Claim("jti", Guid.NewGuid().ToString())
            ],
            now.UtcDateTime,
            expires.UtcDateTime,
            new SigningCredentials(
                new SymmetricSecurityKey(settings.GetKeyBytes()), SecurityAlgorithms.HmacSha256));

        return new LoginResult(new JwtSecurityTokenHandler().WriteToken(token), expires);
    }
}
