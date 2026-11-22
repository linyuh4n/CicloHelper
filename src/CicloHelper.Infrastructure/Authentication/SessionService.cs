using CicloHelper.Application.Authentication;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;
using System.Security.Claims;

namespace CicloHelper.Infrastructure.Authentication;

public sealed class SessionService : ISessionService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly CookieAuthenticationOptions _options;

    public SessionService(
        IHttpContextAccessor httpContextAccessor,
        IOptions<CookieAuthenticationOptions> options)
    {
        _httpContextAccessor = httpContextAccessor;
        _options = options.Value;
    }

    public Task CreateSessionAsync(Guid userId, string role, CancellationToken cancellationToken = default)
    {
        var context = _httpContextAccessor.HttpContext;
        if (context == null)
            throw new InvalidOperationException("HttpContext not available.");

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
            new Claim(ClaimTypes.Role, role),
            new Claim("session_id", Guid.NewGuid().ToString())
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        var authProperties = new AuthenticationProperties
        {
            IsPersistent = true,
            ExpiresUtc = DateTimeOffset.UtcNow.AddDays(7),
            AllowRefresh = true,
            IssuedUtc = DateTimeOffset.UtcNow
        };

        return context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal, authProperties);
    }

    public Task RevokeSessionAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var context = _httpContextAccessor.HttpContext;
        if (context == null)
            return Task.CompletedTask;

        return context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
    }

    public Task<SessionInfo?> GetSessionAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var context = _httpContextAccessor.HttpContext;
        if (context?.User?.Identity?.IsAuthenticated != true)
            return Task.FromResult<SessionInfo?>(null);

        var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier);
        var roleClaim = context.User.FindFirst(ClaimTypes.Role);

        if (userIdClaim == null || !Guid.TryParse(userIdClaim.Value, out var claimUserId) || claimUserId != userId)
            return Task.FromResult<SessionInfo?>(null);

        return Task.FromResult<SessionInfo?>(new SessionInfo(
            claimUserId,
            roleClaim?.Value ?? "User",
            DateTimeOffset.UtcNow,
            DateTimeOffset.UtcNow.AddDays(7)
        ));
    }
}

public sealed class CookieAuthenticationOptions
{
    public string CookieName { get; set; } = "ciclohelper.session";
    public string LoginPath { get; set; } = "/auth/login";
    public string AccessDeniedPath { get; set; } = "/auth/access-denied";
    public TimeSpan SlidingExpiration { get; set; } = TimeSpan.FromMinutes(30);
    public TimeSpan AbsoluteExpiration { get; set; } = TimeSpan.FromDays(7);
}
