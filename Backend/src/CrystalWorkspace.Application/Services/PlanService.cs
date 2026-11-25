using CrystalWorkspace.Application.DTOs;
using CrystalWorkspace.Application.Interfaces;
using CrystalWorkspace.Application.Interfaces.Services;
using CrystalWorkspace.Domain.Entities;
using CrystalWorkspace.Domain.Exceptions;

namespace CrystalWorkspace.Application.Services;

public sealed class PlanService(IUnitOfWork unitOfWork) : IPlanService
{
    public async Task<IReadOnlyList<PlanDto>> GetActivePlansAsync(CancellationToken cancellationToken = default)
    {
        var plans = await unitOfWork.Plans.GetActiveOrderedAsync(cancellationToken);
        return plans.Select(MapToDto).ToList();
    }

    public async Task<IReadOnlyList<PlanDto>> GetAllPlansAsync(CancellationToken cancellationToken = default)
    {
        var plans = await unitOfWork.Plans.GetAllAsync(cancellationToken);
        return plans.OrderBy(p => p.DisplayOrder).Select(MapToDto).ToList();
    }

    public async Task<PlanDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var plan = await unitOfWork.Plans.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Plan), id);
        return MapToDto(plan);
    }

    public async Task<PlanDto> CreateAsync(CreatePlanRequest request, CancellationToken cancellationToken = default)
    {
        var normalizedSlug = request.Slug.Trim().ToLowerInvariant();
        if (await unitOfWork.Plans.ExistsAsync(p => p.Slug == normalizedSlug, cancellationToken))
        {
            throw new ConflictException($"A plan with slug '{normalizedSlug}' already exists.");
        }

        var plan = new Plan
        {
            Name = request.Name.Trim(),
            Slug = normalizedSlug,
            PriceMonthly = request.PriceMonthly,
            PriceYearly = request.PriceYearly,
            MaxUsers = request.MaxUsers,
            MaxStorageGb = request.MaxStorageGb,
            Features = request.Features.ToList(),
            IsPopular = request.IsPopular,
            IsActive = request.IsActive,
            DisplayOrder = request.DisplayOrder,
            CtaText = request.CtaText,
            AccentColor = request.AccentColor
        };

        await unitOfWork.Plans.AddAsync(plan, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return MapToDto(plan);
    }

    public async Task<PlanDto> UpdateAsync(Guid id, UpdatePlanRequest request, CancellationToken cancellationToken = default)
    {
        var plan = await unitOfWork.Plans.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Plan), id);

        plan.Name = request.Name.Trim();
        plan.PriceMonthly = request.PriceMonthly;
        plan.PriceYearly = request.PriceYearly;
        plan.MaxUsers = request.MaxUsers;
        plan.MaxStorageGb = request.MaxStorageGb;
        plan.Features = request.Features.ToList();
        plan.IsPopular = request.IsPopular;
        plan.IsActive = request.IsActive;
        plan.DisplayOrder = request.DisplayOrder;
        plan.CtaText = request.CtaText;
        plan.AccentColor = request.AccentColor;
        plan.UpdatedAt = DateTime.UtcNow;

        unitOfWork.Plans.Update(plan);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return MapToDto(plan);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var plan = await unitOfWork.Plans.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(Plan), id);

        unitOfWork.Plans.Remove(plan);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static PlanDto MapToDto(Plan p) => new(
        p.Id,
        p.Name,
        p.Slug,
        p.PriceMonthly,
        p.PriceYearly,
        p.MaxUsers,
        p.MaxStorageGb,
        p.Features,
        p.IsPopular,
        p.IsActive,
        p.DisplayOrder,
        p.CtaText,
        p.AccentColor);
}
