using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using StockHub.Application.Abstractions;
using StockHub.Infrastructure.Identity;

namespace StockHub.API.Auth;

public static class AuthSetup
{
    public const string LoginRateLimit = "login";

    public static IServiceCollection AddStockHubAuth(
        this IServiceCollection services, IConfiguration configuration)
    {
        var section = configuration.GetSection("Jwt");
        var settings = section.Get<JwtSettings>() ?? new JwtSettings();
        var key = settings.GetKeyBytes();

        services.Configure<JwtSettings>(section);
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = settings.Issuer,
                    ValidAudience = settings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    NameClaimType = "sub",
                    RoleClaimType = "role",
                    ClockSkew = TimeSpan.FromSeconds(30)
                };
                options.Events = new JwtBearerEvents
                {
                    // Tài khoản bị khóa thì token còn hạn cũng không dùng được.
                    OnTokenValidated = async context =>
                    {
                        var directory = context.HttpContext.RequestServices.GetRequiredService<IUserDirectory>();

                        if (!Guid.TryParse(context.Principal?.FindFirst("sub")?.Value, out var userId)
                            || !await directory.IsActiveAsync(userId, context.HttpContext.RequestAborted))
                        {
                            context.Fail("Account is inactive.");
                        }
                    }
                };
            });

        services.AddAuthorization();

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.AddPolicy(LoginRateLimit, context => RateLimitPartition.GetFixedWindowLimiter(
                context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
                _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = 10,
                    Window = TimeSpan.FromMinutes(1)
                }));
        });

        return services;
    }
}
