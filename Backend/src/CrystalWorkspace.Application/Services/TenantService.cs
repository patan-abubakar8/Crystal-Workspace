using CrystalWorkspace.Application.Common;
using CrystalWorkspace.Application.DTOs;
using CrystalWorkspace.Application.Interfaces;
using CrystalWorkspace.Application.Interfaces.Services;
using CrystalWorkspace.Domain.Entities;
using CrystalWorkspace.Domain.Enums;
using CrystalWorkspace.Domain.Exceptions;

namespace CrystalWorkspace.Application.Services;

public sealed class TenantService(IUnitOfWork unitOfWork) : ITenantService
{
    public async Task<PagedResult<TenantDto>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var paged = await unitOfWork.Tenants.GetPagedAsync(
            page,
            pageSize,
            orderBy: q => q.OrderByDescending(t => t.CreatedAt),
            cancellationToken: cancellationToken);

        var items = paged.Items.Select(MapToDto).ToList();
        return new PagedResult<TenantDto>(items, paged.TotalCount, paged.Page, paged.PageSize);
    }

    public async Task<TenantDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var tenant = await unitOfWork.Tenants.GetByIdWithPlanAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Tenant), id);
        return MapToDto(tenant);
    }

    public async Task<TenantDto> GetBySlugAsync(string slug, CancellationToken cancellationToken = default)
    {
        var normalizedSlug = slug.Trim().ToLowerInvariant();
        var tenant = await unitOfWork.Tenants.GetBySlugWithPlanAsync(normalizedSlug, cancellationToken)
            ?? throw new NotFoundException(nameof(Tenant), normalizedSlug);
        return MapToDto(tenant);
    }

    public async Task<TenantDto> CreateAsync(CreateTenantRequest request, CancellationToken cancellationToken = default)
    {
        var normalizedSlug = request.Slug.Trim().ToLowerInvariant();

        if (await unitOfWork.Tenants.ExistsAsync(t => t.Slug == normalizedSlug, cancellationToken))
        {
            throw new ConflictException($"Workspace slug '{normalizedSlug}' is already taken.");
        }

        var plan = await unitOfWork.Plans.GetByIdAsync(request.PlanId, cancellationToken)
            ?? throw new NotFoundException(nameof(Plan), request.PlanId);

        var tenant = new Tenant
        {
            CompanyName = request.CompanyName.Trim(),
            Slug = normalizedSlug,
            CustomDomain = request.CustomDomain?.Trim(),
            DbName = $"tenant_{normalizedSlug.Replace('-', '_')}",
            Status = TenantStatus.Trial,
            PlanId = plan.Id,
            Plan = plan,
            TrialEndsAt = DateTime.UtcNow.AddDays(14),
            OwnerEmail = request.OwnerEmail.Trim().ToLowerInvariant(),
            OwnerName = request.OwnerName.Trim(),
            MaxUsers = plan.MaxUsers
        };

        await unitOfWork.Tenants.AddAsync(tenant, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(tenant);
    }

    public async Task<TenantDto> UpdateStatusAsync(Guid id, UpdateTenantStatusRequest request, CancellationToken cancellationToken = default)
    {
        var tenant = await unitOfWork.Tenants.GetByIdWithPlanAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Tenant), id);

        tenant.Status = request.Status;
        tenant.UpdatedAt = DateTime.UtcNow;

        unitOfWork.Tenants.Update(tenant);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(tenant);
    }

    private static TenantDto MapToDto(Tenant t) => new(
        t.Id,
        t.CompanyName,
        t.Slug,
        t.CustomDomain,
        t.DbName,
        t.Status,
        t.PlanId,
        t.Plan?.Name,
        t.TrialEndsAt,
        t.OwnerEmail,
        t.OwnerName,
        t.MaxUsers,
        t.CreatedAt);
}
