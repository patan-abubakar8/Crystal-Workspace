using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Domain.Common;
using FluentValidation;

namespace CrystalSpace.Application.DTOs;



public sealed record CreateUserRequest(
    string Email,
    string Password,
    string FirstName,
    string LastName,
    string? PhoneNumber,
    Guid? RoleId,
    string? RoleName);



public sealed record UpdateUserRequest(string FirstName, string LastName, string? PhoneNumber, bool? EmailVerified);



public sealed record UserDto(
    Guid Id,
    Guid? TenantId,
    string Email,
    string FirstName,
    string LastName,
    string FullName,
    string? PhoneNumber,
    Guid? RoleId,
    string RoleName,
    bool IsPlatformAdmin,
    bool IsActive,
    bool EmailVerified,
    DateTime? LastLoginAt,
    string? LastLoginIp,
    DateTime CreatedAt);



public sealed class UserQuery : PageQuery
{
    public string? Role { get; set; }
    public bool? IsActive { get; set; }
}



public sealed record CreateRoleRequest(string Name, string? Description, IReadOnlyList<string>? Permissions);



public sealed record UpdateRoleRequest(string Name, string? Description);



public sealed record RoleDto(Guid Id, string Name, string? Description, bool IsSystem, IReadOnlyList<string> Permissions);



public sealed record PermissionDto(string Key, string Module, string Action, string Description);



public sealed record SetRolePermissionsRequest(IReadOnlyList<string> Permissions);



public sealed record SetUserRoleRequest(Guid RoleId);



public sealed record SetUserStatusRequest(bool IsActive);
