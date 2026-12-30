using StockHub.Application.Abstractions;
using StockHub.Application.Common;
using StockHub.Domain.Enums;

namespace StockHub.API.Auth;

public sealed class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public Guid Id => Guid.TryParse(Claim("sub"), out var id) ? id : throw new ForbiddenException();

    public UserRole Role => Enum.TryParse<UserRole>(Claim("role"), out var role)
        ? role
        : throw new ForbiddenException();

    private string? Claim(string type) => accessor.HttpContext?.User.FindFirst(type)?.Value;
}
