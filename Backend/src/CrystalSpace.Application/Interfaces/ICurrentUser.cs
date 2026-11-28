using CrystalSpace.Application.Common;

namespace CrystalSpace.Application.Interfaces;

/// <summary>Details of the authenticated caller for the current request.</summary>
public interface ICurrentUser
{
    Guid? UserId { get; }
    Guid? TenantId { get; }
    string? Email { get; }
    string? RoleName { get; }
    bool IsPlatformAdmin { get; }
    IReadOnlyCollection<string> Permissions { get; }
    string? IpAddress { get; }

    Guid RequireUserId();
    Guid RequireTenantId();

    bool HasPermission(string permission) =>
        IsPlatformAdmin || Permissions.Contains(permission, StringComparer.OrdinalIgnoreCase);
}

internal static class CurrentUserGuard
{
    public static Guid Require(Guid? value, string message) =>
        value ?? throw new ForbiddenException(message);
}
