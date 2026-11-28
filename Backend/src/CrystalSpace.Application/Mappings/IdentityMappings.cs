using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Domain.Entities;
using FluentValidation;

namespace CrystalSpace.Application.Mappings;

public static class IdentityMappings
{
    public static UserDto ToDto(this User user) => new(
        user.Id,
        user.TenantId,
        user.Email,
        user.FirstName,
        user.LastName,
        user.FullName,
        user.PhoneNumber,
        user.RoleId,
        user.IsPlatformAdmin ? "PlatformAdmin" : user.Role?.Name ?? "Unassigned",
        user.IsPlatformAdmin,
        user.IsActive,
        user.EmailVerified,
        user.LastLoginAt,
        user.LastLoginIp,
        user.CreatedAt);

    public static RoleDto ToDto(this Role role, IReadOnlyList<string> permissions) =>
        new(role.Id, role.Name, role.Description, role.IsSystem, permissions);

    public static IpRuleDto ToDto(this IpAllowlistEntry entry) =>
        new(entry.Id, entry.IpAddress, entry.Label, entry.IsActive, entry.ExpiresAt);
}
