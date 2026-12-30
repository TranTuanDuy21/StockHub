using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using StockHub.API.Auth;
using StockHub.Application.Abstractions;
using StockHub.Domain.Enums;
using StockHub.Infrastructure.Identity;

namespace StockHub.API.Controllers;

public sealed class LoginRequest
{
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(128)]
    public string Password { get; set; } = string.Empty;
}

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(AuthSetup.LoginRateLimit)]
    public async Task<IActionResult> Login(
        LoginRequest request, [FromServices] AuthService auth, CancellationToken ct)
    {
        var result = await auth.LoginAsync(request.Email, request.Password, ct);

        return result is null
            ? Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Invalid email or password.")
            : Ok(result);
    }

    [HttpGet("me")]
    [Authorize]
    public IActionResult Me([FromServices] ICurrentUser current)
        => Ok(new { id = current.Id, role = current.Role.ToString() });

    /// <summary>Dùng để kiểm tra phân quyền: vai trò khác Admin nhận 403.</summary>
    [HttpGet("admin-check")]
    [Authorize(Roles = UserRoleNames.Admin)]
    public IActionResult AdminCheck() => Ok(new { allowed = true });
}
