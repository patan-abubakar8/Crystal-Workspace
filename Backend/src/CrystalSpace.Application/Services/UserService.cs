using CrystalSpace.Application.Interfaces;
using CrystalSpace.Application.Mappings;
using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Application.Interfaces.Services;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CrystalSpace.Application.Services;

public sealed class UserService(
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IPasswordHasher passwordHasher,
    IDateTimeProvider clock) : IUserService
{
    public async Task<PagedResult<UserDto>> GetPagedAsync(UserQuery query, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var users = unitOfWork.Identity.Query()
            .Where(u => u.TenantId == tenantId)
            .Include(u => u.Role)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            users = users.Where(u =>
                u.Email.ToLower().Contains(term) ||
                u.FirstName.ToLower().Contains(term) ||
                u.LastName.ToLower().Contains(term));
        }

        if (!string.IsNullOrWhiteSpace(query.Role))
            users = users.Where(u => u.Role != null && u.Role.Name == query.Role);

        if (query.IsActive is { } active)
            users = users.Where(u => u.IsActive == active);

        var paged = await users
            .OrderByDescending(u => u.CreatedAt)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        return paged.Map(u => u.ToDto());
    }

    public async Task<UserDto> GetAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var user = await unitOfWork.Identity.Query()
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == id && u.TenantId == tenantId, ct)
            ?? throw new NotFoundException("User not found");

        return user.ToDto();
    }

    public async Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var email = request.Email.Trim().ToLowerInvariant();

        if (await unitOfWork.Identity.GetByEmailAsync(email, ct) is not null)
            throw new ConflictException("An account with this email already exists");

        var role = await ResolveRoleAsync(tenantId, request.RoleId, request.RoleName, ct);

        var user = new User
        {
            TenantId = tenantId,
            Email = email,
            PasswordHash = passwordHasher.Hash(request.Password),
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            PhoneNumber = request.PhoneNumber,
            RoleId = role.Id,
            IsActive = true
        };

        await unitOfWork.Identity.AddAsync(user, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return (await unitOfWork.Identity.GetWithRoleAsync(user.Id, ct))?.ToDto() ?? user.ToDto();
    }

    public async Task<UserDto> UpdateAsync(Guid id, UpdateUserRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var user = await unitOfWork.Identity.Query(false)
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == id && u.TenantId == tenantId, ct)
            ?? throw new NotFoundException("User not found");

        user.FirstName = request.FirstName.Trim();
        user.LastName = request.LastName.Trim();
        user.PhoneNumber = request.PhoneNumber;
        if (request.EmailVerified is { } verified)
            user.EmailVerified = verified;
        user.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return user.ToDto();
    }

    public async Task<UserDto> SetStatusAsync(Guid id, bool isActive, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var user = await unitOfWork.Identity.Query(false)
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == id && u.TenantId == tenantId, ct)
            ?? throw new NotFoundException("User not found");

        if (user.Id == currentUser.UserId && !isActive)
            throw new BusinessRuleException("You cannot disable your own account");

        user.IsActive = isActive;
        user.UpdatedAt = clock.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);

        return user.ToDto();
    }

    public async Task<UserDto> SetRoleAsync(Guid id, Guid roleId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var user = await unitOfWork.Identity.Query(false)
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == id && u.TenantId == tenantId, ct)
            ?? throw new NotFoundException("User not found");

        var role = await unitOfWork.Identity.Roles.Query()
            .FirstOrDefaultAsync(r => r.Id == roleId && r.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Role not found");

        user.RoleId = role.Id;
        user.UpdatedAt = clock.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);

        return (await unitOfWork.Identity.GetWithRoleAsync(id, ct))?.ToDto() ?? user.ToDto();
    }

    public async Task<OperationResult> DeleteAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var user = await unitOfWork.Identity.Query(false)
            .FirstOrDefaultAsync(u => u.Id == id && u.TenantId == tenantId, ct)
            ?? throw new NotFoundException("User not found");

        if (user.Id == currentUser.UserId)
            throw new BusinessRuleException("You cannot delete your own account");

        user.IsActive = false;
        user.IsDeleted = true;
        user.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return OperationResult.Done("User removed");
    }

    public async Task<IReadOnlyList<RoleDto>> GetRolesAsync(CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var roles = await unitOfWork.Identity.Roles.Query()
            .Where(r => r.TenantId == tenantId)
            .OrderBy(r => r.Name)
            .ToListAsync(ct);

        var result = new List<RoleDto>(roles.Count);
        foreach (var role in roles)
        {
            var permissions = await unitOfWork.Identity.GetPermissionKeysAsync(role.Id, ct);
            result.Add(role.ToDto(permissions));
        }

        return result;
    }

    public async Task<RoleDto> CreateRoleAsync(CreateRoleRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var name = request.Name.Trim();

        if (await unitOfWork.Identity.Roles.ExistsAsync(r => r.TenantId == tenantId && r.Name == name, ct))
            throw new ConflictException($"A role named '{name}' already exists");

        var role = new Role
        {
            TenantId = tenantId,
            Name = name,
            Description = request.Description,
            IsSystem = false
        };

        await unitOfWork.Identity.Roles.AddAsync(role, ct);
        await AssignPermissionsAsync(role, request.Permissions ?? [], ct);
        await unitOfWork.SaveChangesAsync(ct);

        var permissions = await unitOfWork.Identity.GetPermissionKeysAsync(role.Id, ct);
        return role.ToDto(permissions);
    }

    public async Task<RoleDto> UpdateRoleAsync(Guid id, UpdateRoleRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var role = await unitOfWork.Identity.Roles.Query(false)
            .FirstOrDefaultAsync(r => r.Id == id && r.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Role not found");

        if (role.IsSystem && !string.Equals(role.Name, request.Name.Trim(), StringComparison.Ordinal))
            throw new BusinessRuleException("System role names cannot be changed");

        role.Name = request.Name.Trim();
        role.Description = request.Description;
        role.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        var permissions = await unitOfWork.Identity.GetPermissionKeysAsync(role.Id, ct);
        return role.ToDto(permissions);
    }

    public async Task<RoleDto> SetRolePermissionsAsync(Guid id, IReadOnlyList<string> permissions, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var role = await unitOfWork.Identity.Roles.Query(false)
            .FirstOrDefaultAsync(r => r.Id == id && r.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Role not found");

        var existing = await unitOfWork.Identity.RolePermissions.Query(false)
            .Where(rp => rp.RoleId == role.Id)
            .ToListAsync(ct);

        foreach (var permission in existing)
            unitOfWork.Identity.RolePermissions.Remove(permission);

        await AssignPermissionsAsync(role, permissions, ct);
        await unitOfWork.SaveChangesAsync(ct);

        var keys = await unitOfWork.Identity.GetPermissionKeysAsync(role.Id, ct);
        return role.ToDto(keys);
    }

    public async Task<OperationResult> DeleteRoleAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var role = await unitOfWork.Identity.Roles.Query(false)
            .FirstOrDefaultAsync(r => r.Id == id && r.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Role not found");

        if (role.IsSystem)
            throw new BusinessRuleException("System roles cannot be deleted");

        var inUse = await unitOfWork.Identity.ExistsAsync(u => u.RoleId == role.Id && !u.IsDeleted, ct);
        if (inUse)
            throw new BusinessRuleException("This role is assigned to users and cannot be deleted");

        var links = await unitOfWork.Identity.RolePermissions.Query(false)
            .Where(rp => rp.RoleId == role.Id)
            .ToListAsync(ct);

        foreach (var link in links)
            unitOfWork.Identity.RolePermissions.Remove(link);

        unitOfWork.Identity.Roles.Remove(role);
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Role deleted");
    }

    public async Task<IReadOnlyList<PermissionDto>> GetPermissionsAsync(CancellationToken ct = default)
    {
        var permissions = await unitOfWork.Identity.Permissions.Query()
            .OrderBy(p => p.Module)
            .ThenBy(p => p.Action)
            .ToListAsync(ct);

        return permissions
            .Select(p => new PermissionDto(p.Key, p.Module, p.Action, p.Description ?? p.Key))
            .ToList();
    }

    private async Task<Role> ResolveRoleAsync(Guid tenantId, Guid? roleId, string? roleName, CancellationToken ct)
    {
        if (roleId is { } id)
        {
            return await unitOfWork.Identity.Roles.Query()
                .FirstOrDefaultAsync(r => r.Id == id && r.TenantId == tenantId, ct)
                ?? throw new NotFoundException("Role not found");
        }

        var name = string.IsNullOrWhiteSpace(roleName) ? "Employee" : roleName.Trim();
        return await unitOfWork.Identity.Roles.Query()
            .FirstOrDefaultAsync(r => r.TenantId == tenantId && r.Name == name, ct)
            ?? throw new NotFoundException($"Role '{name}' not found");
    }

    private async Task AssignPermissionsAsync(Role role, IReadOnlyList<string> permissionKeys, CancellationToken ct)
    {
        if (permissionKeys.Count == 0)
            return;

        var wanted = permissionKeys.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        var permissions = await unitOfWork.Identity.Permissions.Query()
            .Where(p => wanted.Contains(p.Key))
            .ToListAsync(ct);

        var unknown = wanted.Except(permissions.Select(p => p.Key), StringComparer.OrdinalIgnoreCase).ToArray();
        if (unknown.Length > 0)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["permissions"] = [$"Unknown permission keys: {string.Join(", ", unknown)}"]
            });

        foreach (var permission in permissions)
        {
            await unitOfWork.Identity.RolePermissions.AddAsync(new RolePermission
            {
                RoleId = role.Id,
                PermissionId = permission.Id
            }, ct);
        }
    }
}
