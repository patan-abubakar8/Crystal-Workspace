using System.Security.Claims;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.Interfaces;
using Microsoft.AspNetCore.Http;

namespace CrystalSpace.Infrastructure.Identity;

/// <summary>Reads the caller identity from the JWT claims on the current request.</summary>
public sealed class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    public Guid? UserId => ParseGuid(
        Principal?.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? Principal?.FindFirstValue("sub"));

    public Guid? TenantId => ParseGuid(Principal?.FindFirstValue("tenant_id"));

    public string? Email => Principal?.FindFirstValue(ClaimTypes.Email);

    public string? RoleName => Principal?.FindFirstValue(ClaimTypes.Role);

    public bool IsPlatformAdmin =>
        string.Equals(Principal?.FindFirstValue("platform_admin"), "true", StringComparison.OrdinalIgnoreCase);

    public IReadOnlyCollection<string> Permissions =>
        Principal?.FindAll("permission").Select(claim => claim.Value).ToArray() ?? [];

    public string? IpAddress
    {
        get
        {
            var context = accessor.HttpContext;
            if (context is null)
                return null;

            var forwarded = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(forwarded))
                return forwarded.Split(',')[0].Trim();

            return context.Connection.RemoteIpAddress?.ToString();
        }
    }

    public Guid RequireUserId() =>
        UserId ?? throw new ForbiddenException("This endpoint requires an authenticated user");

    public Guid RequireTenantId() =>
        TenantId ?? throw new ForbiddenException("This endpoint requires a workspace context");

    private static Guid? ParseGuid(string? value) =>
        Guid.TryParse(value, out var parsed) ? parsed : null;
}
