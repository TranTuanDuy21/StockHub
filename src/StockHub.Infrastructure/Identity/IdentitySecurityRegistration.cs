using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace StockHub.Infrastructure.Identity;

public static class IdentitySecurityRegistration
{
    /// <summary>Gọi sau AddInfrastructure để thay hasher mặc định của Identity.</summary>
    public static IServiceCollection AddIdentitySecurity(this IServiceCollection services)
    {
        services.AddScoped<IPasswordHasher<AppUser>, Argon2PasswordHasher>();
        services.AddScoped<AuthService>();

        return services;
    }
}
