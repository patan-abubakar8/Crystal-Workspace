using CrystalWorkspace.Application.Common;
using CrystalWorkspace.Application.Interfaces.Repositories;
using CrystalWorkspace.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace CrystalWorkspace.Infrastructure.Persistence.Repositories;

public sealed class PlanRepository(AppDbContext context)
    : GenericRepository<Plan>(context), IPlanRepository
{
    public async Task<IReadOnlyList<Plan>> GetActiveOrderedAsync(CancellationToken cancellationToken = default) =>
        await DbSet
            .AsNoTracking()
            .Where(p => p.IsActive)
            .OrderBy(p => p.DisplayOrder)
            .ToListAsync(cancellationToken);

    public async Task<Plan?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default) =>
        await DbSet
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Slug == slug, cancellationToken);
}

public sealed class TenantRepository(AppDbContext context)
    : GenericRepository<Tenant>(context), ITenantRepository
{
    public override async Task<PagedResult<Tenant>> GetPagedAsync(
        int page,
        int pageSize,
        Expression<Func<Tenant, bool>>? predicate = null,
        Func<IQueryable<Tenant>, IOrderedQueryable<Tenant>>? orderBy = null,
        CancellationToken cancellationToken = default)
    {
        var safePage = Math.Max(1, page);
        var safePageSize = Math.Clamp(pageSize, 1, 100);

        IQueryable<Tenant> query = DbSet.AsNoTracking().Include(t => t.Plan);
        if (predicate is not null)
            query = query.Where(predicate);

        var totalCount = await query.CountAsync(cancellationToken);

        if (orderBy is not null)
            query = orderBy(query);

        var items = await query
            .Skip((safePage - 1) * safePageSize)
            .Take(safePageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Tenant>(items, totalCount, safePage, safePageSize);
    }

    public async Task<Tenant?> GetBySlugWithPlanAsync(string slug, CancellationToken cancellationToken = default) =>
        await DbSet
            .AsNoTracking()
            .Include(t => t.Plan)
            .FirstOrDefaultAsync(t => t.Slug == slug, cancellationToken);

    public async Task<Tenant?> GetByIdWithPlanAsync(Guid id, CancellationToken cancellationToken = default) =>
        await DbSet
            .Include(t => t.Plan)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Tenant>> GetAllWithPlansAsync(CancellationToken cancellationToken = default) =>
        await DbSet
            .AsNoTracking()
            .Include(t => t.Plan)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
}

public sealed class OnboardingRequestRepository(AppDbContext context)
    : GenericRepository<OnboardingRequest>(context), IOnboardingRequestRepository
{
    public async Task<IReadOnlyList<OnboardingRequest>> GetRecentAsync(int count, CancellationToken cancellationToken = default) =>
        await DbSet
            .AsNoTracking()
            .OrderByDescending(r => r.CreatedAt)
            .Take(Math.Clamp(count, 1, 100))
            .ToListAsync(cancellationToken);
}
