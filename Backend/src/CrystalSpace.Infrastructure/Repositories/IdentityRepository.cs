using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Domain.Entities;
using CrystalSpace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CrystalSpace.Infrastructure.Repositories;

/// <summary>Identity module: users, roles, permissions, tokens, IP rules and login audits.</summary>
public sealed class IdentityRepository(ApplicationDbContext context)
    : Repository<User>(context), IIdentityRepository
{
    public IRepository<Role> Roles { get; } = new Repository<Role>(context);
    public IRepository<Permission> Permissions { get; } = new Repository<Permission>(context);
    public IRepository<RolePermission> RolePermissions { get; } = new Repository<RolePermission>(context);
    public IRepository<RefreshToken> RefreshTokens { get; } = new Repository<RefreshToken>(context);
    public IRepository<PasswordResetToken> PasswordResetTokens { get; } = new Repository<PasswordResetToken>(context);
    public IRepository<IpAllowlistEntry> IpAllowlist { get; } = new Repository<IpAllowlistEntry>(context);
    public IRepository<LoginAudit> LoginAudits { get; } = new Repository<LoginAudit>(context);

    public Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default)
    {
        var normalized = email.Trim().ToLowerInvariant();

        return Context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Email.ToLower() == normalized, cancellationToken);
    }

    public Task<User?> GetWithRoleAsync(Guid id, CancellationToken cancellationToken = default) =>
        Context.Users
            .Include(u => u.Role)
            .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    public async Task<List<string>> GetPermissionKeysAsync(Guid roleId, CancellationToken cancellationToken = default) =>
        await Context.RolePermissions
            .Where(rp => rp.RoleId == roleId)
            .Join(Context.Permissions, rp => rp.PermissionId, p => p.Id, (rp, p) => p.Key)
            .OrderBy(key => key)
            .ToListAsync(cancellationToken);

    public Task<Role?> GetRoleByNameAsync(Guid tenantId, string name, CancellationToken cancellationToken = default)
    {
        var normalized = name.Trim().ToLowerInvariant();

        return Context.Roles
            .FirstOrDefaultAsync(r => r.TenantId == tenantId && r.Name.ToLower() == normalized, cancellationToken);
    }
}
