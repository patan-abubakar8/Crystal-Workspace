using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces;
using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Application.Interfaces.Services;
using CrystalSpace.Application.Mappings;
using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Entities;
using CrystalSpace.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CrystalSpace.Application.Services;

public sealed class PlatformService(
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IDateTimeProvider clock) : IPlatformService
{
    // ------------------------------------------------------------ plans

    public async Task<IReadOnlyList<PlanDto>> GetPlansAsync(bool includeInactive = false, CancellationToken ct = default)
    {
        var query = unitOfWork.Platform.Plans.Query();
        if (!includeInactive)
            query = query.Where(p => p.IsActive);

        var plans = await query.OrderBy(p => p.DisplayOrder).ToListAsync(ct);
        return plans.Select(p => p.ToDto()).ToList();
    }

    public async Task<PlanDto> GetPlanAsync(Guid id, CancellationToken ct = default)
    {
        var plan = await unitOfWork.Platform.Plans.FindAsync(id, ct)
            ?? throw new NotFoundException("Plan not found");
        return plan.ToDto();
    }

    public async Task<PlanDto> CreatePlanAsync(CreatePlanRequest request, CancellationToken ct = default)
    {
        var slug = request.Slug.Trim().ToLowerInvariant();
        if (await unitOfWork.Platform.Plans.ExistsAsync(p => p.Slug == slug, ct))
            throw new ConflictException($"A plan with slug '{slug}' already exists");

        var plan = new Plan
        {
            Name = request.Name.Trim(),
            Slug = slug,
            Description = request.Description,
            PriceMonthly = request.PriceMonthly,
            PriceYearly = request.PriceYearly,
            MaxUsers = request.MaxUsers,
            MaxStorageGb = request.MaxStorageGb,
            Features = request.Features?.ToList() ?? [],
            IsPopular = request.IsPopular,
            DisplayOrder = request.DisplayOrder,
            CtaText = string.IsNullOrWhiteSpace(request.CtaText) ? "Get Started" : request.CtaText,
            AccentColor = string.IsNullOrWhiteSpace(request.AccentColor) ? "#10B981" : request.AccentColor,
            TrialDays = request.TrialDays,
            IsActive = true
        };

        await unitOfWork.Platform.Plans.AddAsync(plan, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return plan.ToDto();
    }

    public async Task<PlanDto> UpdatePlanAsync(Guid id, UpdatePlanRequest request, CancellationToken ct = default)
    {
        var plan = await unitOfWork.Platform.Plans.FindAsync(id, ct)
            ?? throw new NotFoundException("Plan not found");

        plan.Name = request.Name.Trim();
        plan.Description = request.Description;
        plan.PriceMonthly = request.PriceMonthly;
        plan.PriceYearly = request.PriceYearly;
        plan.MaxUsers = request.MaxUsers;
        plan.MaxStorageGb = request.MaxStorageGb;
        plan.Features = request.Features?.ToList() ?? plan.Features;
        plan.IsActive = request.IsActive;
        plan.IsPopular = request.IsPopular;
        plan.DisplayOrder = request.DisplayOrder;
        plan.CtaText = request.CtaText ?? plan.CtaText;
        plan.AccentColor = request.AccentColor ?? plan.AccentColor;
        plan.TrialDays = request.TrialDays;
        plan.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return plan.ToDto();
    }

    public async Task<OperationResult> DeletePlanAsync(Guid id, CancellationToken ct = default)
    {
        var plan = await unitOfWork.Platform.Plans.FindAsync(id, ct)
            ?? throw new NotFoundException("Plan not found");

        var inUse = await unitOfWork.Platform.ExistsAsync(t => t.PlanId == id && !t.IsDeleted, ct);
        if (inUse)
            throw new BusinessRuleException("This plan is assigned to tenants and cannot be deleted");

        plan.IsActive = false;
        plan.IsDeleted = true;
        plan.UpdatedAt = clock.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);
        return OperationResult.Done("Plan removed");
    }

    public async Task<IReadOnlyList<PlanDto>> GetPublicPlansAsync(CancellationToken ct = default)
    {
        var plans = await unitOfWork.Platform.Plans.Query()
            .Where(p => p.IsActive)
            .OrderBy(p => p.DisplayOrder)
            .ToListAsync(ct);
        return plans.Select(p => p.ToDto()).ToList();
    }

    // ------------------------------------------------------------ tenants

    public async Task<PagedResult<TenantDto>> GetTenantsAsync(TenantQuery query, CancellationToken ct = default)
    {
        var tenants = unitOfWork.Platform.Query().Include(t => t.Plan).AsQueryable();

        if (query.Status is { } status)
            tenants = tenants.Where(t => t.Status == status);

        if (query.PlanId is { } planId)
            tenants = tenants.Where(t => t.PlanId == planId);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            tenants = tenants.Where(t =>
                t.CompanyName.ToLower().Contains(term) ||
                t.Slug.ToLower().Contains(term) ||
                t.OwnerEmail.ToLower().Contains(term));
        }

        var paged = await tenants
            .OrderByDescending(t => t.CreatedAt)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        var items = new List<TenantDto>(paged.Items.Count);
        foreach (var tenant in paged.Items)
            items.Add(await MapTenantAsync(tenant, ct));

        return new PagedResult<TenantDto>(items, paged.Page, paged.PageSize, paged.TotalCount);
    }

    public async Task<TenantDto> GetTenantAsync(Guid id, CancellationToken ct = default)
    {
        var tenant = await unitOfWork.Platform.Query()
            .Include(t => t.Plan)
            .FirstOrDefaultAsync(t => t.Id == id, ct)
            ?? throw new NotFoundException("Tenant not found");

        return await MapTenantAsync(tenant, ct);
    }

    public async Task<TenantDto> GetTenantBySlugAsync(string slug, CancellationToken ct = default)
    {
        var tenant = await unitOfWork.Platform.Query()
            .Include(t => t.Plan)
            .FirstOrDefaultAsync(t => t.Slug == slug.Trim().ToLowerInvariant(), ct)
            ?? throw new NotFoundException($"Workspace '{slug}' was not found");

        return await MapTenantAsync(tenant, ct);
    }

    public async Task<TenantDto> CreateTenantAsync(CreateTenantRequest request, CancellationToken ct = default)
    {
        var slug = request.Slug.Trim().ToLowerInvariant();
        if (await unitOfWork.Platform.SlugExistsAsync(slug, ct))
            throw new ConflictException($"The workspace slug '{slug}' is already taken");

        var plan = await unitOfWork.Platform.Plans.Query()
            .FirstOrDefaultAsync(p => p.Slug == (request.PlanSlug ?? "pro") && p.IsActive, ct);

        var now = clock.UtcNow;
        var tenant = new Tenant
        {
            CompanyName = request.CompanyName.Trim(),
            Slug = slug,
            OwnerName = request.OwnerName.Trim(),
            OwnerEmail = request.OwnerEmail.Trim().ToLowerInvariant(),
            PlanId = plan?.Id,
            Plan = plan,
            Status = TenantStatus.Trial,
            TrialEndsAt = plan is null ? now.AddDays(14) : now.AddDays(plan.TrialDays),
            MaxUsers = plan?.MaxUsers,
            Timezone = string.IsNullOrWhiteSpace(request.Timezone) ? "UTC" : request.Timezone,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "USD" : request.Currency
        };

        await unitOfWork.Platform.AddAsync(tenant, ct);

        foreach (var name in new[] { "Fixed", "Retainer", "Internal" })
        {
            await unitOfWork.Projects.TypeOptions.AddAsync(new ProjectTypeOption
            {
                TenantId = tenant.Id,
                Name = name,
                NormalizedName = name.ToUpperInvariant()
            }, ct);
        }

        if (plan is not null)
        {
            await unitOfWork.Platform.Subscriptions.AddAsync(new Subscription
            {
                TenantId = tenant.Id,
                PlanId = plan.Id,
                BillingCycle = BillingCycle.Monthly,
                Status = SubscriptionStatus.Active,
                StartsAt = now,
                Amount = plan.PriceMonthly,
                Currency = tenant.Currency
            }, ct);
        }

        await unitOfWork.SaveChangesAsync(ct);
        return await MapTenantAsync(tenant, ct);
    }

    public async Task<TenantDto> UpdateTenantAsync(Guid id, UpdateTenantRequest request, CancellationToken ct = default)
    {
        var tenant = await unitOfWork.Platform.Query(false)
            .Include(t => t.Plan)
            .FirstOrDefaultAsync(t => t.Id == id, ct)
            ?? throw new NotFoundException("Tenant not found");

        tenant.CompanyName = request.CompanyName.Trim();
        tenant.CustomDomain = request.CustomDomain;
        tenant.OwnerName = request.OwnerName.Trim();
        tenant.OwnerEmail = request.OwnerEmail.Trim().ToLowerInvariant();
        tenant.Phone = request.Phone;
        tenant.Website = request.Website;
        tenant.Country = request.Country;
        tenant.Timezone = request.Timezone ?? tenant.Timezone;
        tenant.Currency = request.Currency ?? tenant.Currency;
        tenant.LogoUrl = request.LogoUrl;
        tenant.MaxUsers = request.MaxUsers;
        tenant.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await MapTenantAsync(tenant, ct);
    }

    public async Task<TenantDto> SetTenantStatusAsync(Guid id, TenantStatus status, CancellationToken ct = default)
    {
        var tenant = await unitOfWork.Platform.Query(false)
            .Include(t => t.Plan)
            .FirstOrDefaultAsync(t => t.Id == id, ct)
            ?? throw new NotFoundException("Tenant not found");

        tenant.Status = status;
        tenant.UpdatedAt = clock.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);

        return await MapTenantAsync(tenant, ct);
    }

    // ------------------------------------------------------------ subscriptions

    public async Task<SubscriptionDto?> GetSubscriptionAsync(Guid tenantId, CancellationToken ct = default)
    {
        var subscription = await unitOfWork.Platform.Subscriptions.Query()
            .Include(s => s.Plan)
            .Where(s => s.TenantId == tenantId)
            .OrderByDescending(s => s.StartsAt)
            .FirstOrDefaultAsync(ct);

        return subscription?.ToDto();
    }

    public async Task<SubscriptionDto> ChangeSubscriptionAsync(Guid tenantId, ChangeSubscriptionRequest request, CancellationToken ct = default)
    {
        var tenant = await unitOfWork.Platform.FindAsync(tenantId, ct)
            ?? throw new NotFoundException("Tenant not found");

        var plan = await unitOfWork.Platform.Plans.FindAsync(request.PlanId, ct)
            ?? throw new NotFoundException("Plan not found");

        var current = await unitOfWork.Platform.Subscriptions.Query(false)
            .Where(s => s.TenantId == tenantId && s.Status == SubscriptionStatus.Active)
            .ToListAsync(ct);

        foreach (var existing in current)
        {
            existing.Status = SubscriptionStatus.Cancelled;
            existing.EndsAt = clock.UtcNow;
            existing.CancelledAt = clock.UtcNow;
        }

        var now = clock.UtcNow;
        var subscription = new Subscription
        {
            TenantId = tenantId,
            PlanId = plan.Id,
            Plan = plan,
            BillingCycle = request.BillingCycle,
            Status = SubscriptionStatus.Active,
            StartsAt = now,
            EndsAt = request.BillingCycle == BillingCycle.Monthly ? now.AddMonths(1) : now.AddYears(1),
            Amount = request.BillingCycle == BillingCycle.Monthly ? plan.PriceMonthly : plan.PriceYearly,
            Currency = tenant.Currency
        };

        await unitOfWork.Platform.Subscriptions.AddAsync(subscription, ct);

        tenant.PlanId = plan.Id;
        tenant.MaxUsers = plan.MaxUsers;
        tenant.Status = TenantStatus.Active;
        tenant.UpdatedAt = now;

        await unitOfWork.SaveChangesAsync(ct);
        return subscription.ToDto();
    }

    public async Task<SubscriptionDto> CancelSubscriptionAsync(Guid tenantId, CancellationToken ct = default)
    {
        var subscription = await unitOfWork.Platform.Subscriptions.Query(false)
            .Include(s => s.Plan)
            .Where(s => s.TenantId == tenantId && s.Status == SubscriptionStatus.Active)
            .OrderByDescending(s => s.StartsAt)
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("No active subscription found");

        subscription.Status = SubscriptionStatus.Cancelled;
        subscription.CancelledAt = clock.UtcNow;
        subscription.EndsAt = clock.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);

        return subscription.ToDto();
    }

    // ------------------------------------------------------------ payments

    public async Task<PagedResult<PaymentDto>> GetPaymentsAsync(PaymentQuery query, CancellationToken ct = default)
    {
        var payments = unitOfWork.Platform.Payments.Query().AsQueryable();

        if (query.TenantId is { } tenantId)
            payments = payments.Where(p => p.TenantId == tenantId);

        if (query.Status is { } status)
            payments = payments.Where(p => p.Status == status);

        var paged = await payments
            .OrderByDescending(p => p.CreatedAt)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        return paged.Map(p => p.ToDto());
    }

    public async Task<PaymentDto> RecordPaymentAsync(RecordPaymentRequest request, CancellationToken ct = default)
    {
        if (!await unitOfWork.Platform.ExistsAsync(t => t.Id == request.TenantId, ct))
            throw new NotFoundException("Tenant not found");

        var payment = new Payment
        {
            TenantId = request.TenantId,
            SubscriptionId = request.SubscriptionId,
            InvoiceNumber = $"INV-{clock.UtcNow:yyyyMM}-{Random.Shared.Next(1000, 9999)}",
            Amount = request.Amount,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "USD" : request.Currency,
            Method = request.Method,
            Status = PaymentStatus.Pending,
            DueAt = clock.UtcNow,
            Reference = request.Reference,
            Notes = request.Notes
        };

        await unitOfWork.Platform.Payments.AddAsync(payment, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return payment.ToDto();
    }

    public async Task<PaymentDto> MarkPaymentPaidAsync(Guid id, string? reference, CancellationToken ct = default)
    {
        var payment = await unitOfWork.Platform.Payments.FindAsync(id, ct)
            ?? throw new NotFoundException("Payment not found");

        payment.Status = PaymentStatus.Paid;
        payment.PaidAt = clock.UtcNow;
        payment.Reference = reference ?? payment.Reference;
        payment.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return payment.ToDto();
    }

    public async Task<PaymentDto> HandlePaymentWebhookAsync(PaymentWebhookRequest request, CancellationToken ct = default)
    {
        var payment = await unitOfWork.Platform.Payments.Query(false)
            .FirstOrDefaultAsync(p => p.InvoiceNumber == request.InvoiceNumber, ct)
            ?? throw new NotFoundException($"Invoice '{request.InvoiceNumber}' not found");

        payment.Status = request.Status;
        payment.Reference = request.Reference ?? payment.Reference;
        payment.PaidAt = request.Status == PaymentStatus.Paid ? clock.UtcNow : payment.PaidAt;
        payment.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return payment.ToDto();
    }

    // ------------------------------------------------------------ onboarding

    public async Task<OnboardingRequestDto> SubmitOnboardingAsync(CreateOnboardingRequest request, CancellationToken ct = default)
    {
        Guid? planId = null;
        if (!string.IsNullOrWhiteSpace(request.PlanSlug))
        {
            planId = await unitOfWork.Platform.Plans.Query()
                .Where(p => p.Slug == request.PlanSlug)
                .Select(p => (Guid?)p.Id)
                .FirstOrDefaultAsync(ct);
        }

        var entity = new OnboardingRequest
        {
            CompanyName = request.CompanyName.Trim(),
            OwnerName = request.OwnerName.Trim(),
            OwnerEmail = request.OwnerEmail.Trim().ToLowerInvariant(),
            Phone = request.Phone,
            EmployeeCount = request.EmployeeCount,
            PlanId = planId,
            Message = request.Message,
            Status = OnboardingStatus.Pending
        };

        await unitOfWork.Platform.OnboardingRequests.AddAsync(entity, ct);
        await unitOfWork.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    public async Task<PagedResult<OnboardingRequestDto>> GetOnboardingAsync(PageQuery query, CancellationToken ct = default)
    {
        var requests = unitOfWork.Platform.OnboardingRequests.Query().AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            requests = requests.Where(r =>
                r.CompanyName.ToLower().Contains(term) ||
                r.OwnerEmail.ToLower().Contains(term));
        }

        var paged = await requests
            .OrderByDescending(r => r.CreatedAt)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        return paged.Map(r => r.ToDto());
    }

    public async Task<OnboardingRequestDto> GetOnboardingAsync(Guid id, CancellationToken ct = default)
    {
        var entity = await unitOfWork.Platform.OnboardingRequests.FindAsync(id, ct)
            ?? throw new NotFoundException("Onboarding request not found");
        return entity.ToDto();
    }

    public async Task<OnboardingRequestDto> UpdateOnboardingStatusAsync(Guid id, UpdateOnboardingStatusRequest request, CancellationToken ct = default)
    {
        var entity = await unitOfWork.Platform.OnboardingRequests.FindAsync(id, ct)
            ?? throw new NotFoundException("Onboarding request not found");

        entity.Status = request.Status;
        entity.Notes = request.Notes;
        entity.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return entity.ToDto();
    }

    // ------------------------------------------------------------ helpers

    private async Task<TenantDto> MapTenantAsync(Tenant tenant, CancellationToken ct)
    {
        var userCount = await unitOfWork.Identity.CountAsync(u => u.TenantId == tenant.Id && !u.IsDeleted, ct);
        var employeeCount = await unitOfWork.Organization.CountAsync(e => e.TenantId == tenant.Id && !e.IsDeleted, ct);
        return tenant.ToDto(userCount, employeeCount);
    }
}
