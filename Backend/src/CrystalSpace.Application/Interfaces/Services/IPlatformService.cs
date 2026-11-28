using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Domain.Common;

namespace CrystalSpace.Application.Interfaces.Services;

public interface IPlatformService
{
    Task<IReadOnlyList<PlanDto>> GetPlansAsync(bool includeInactive = false, CancellationToken ct = default);
    Task<PlanDto> GetPlanAsync(Guid id, CancellationToken ct = default);
    Task<PlanDto> CreatePlanAsync(CreatePlanRequest request, CancellationToken ct = default);
    Task<PlanDto> UpdatePlanAsync(Guid id, UpdatePlanRequest request, CancellationToken ct = default);
    Task<OperationResult> DeletePlanAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<PlanDto>> GetPublicPlansAsync(CancellationToken ct = default);

    Task<PagedResult<TenantDto>> GetTenantsAsync(TenantQuery query, CancellationToken ct = default);
    Task<TenantDto> GetTenantAsync(Guid id, CancellationToken ct = default);
    Task<TenantDto> GetTenantBySlugAsync(string slug, CancellationToken ct = default);
    Task<TenantDto> CreateTenantAsync(CreateTenantRequest request, CancellationToken ct = default);
    Task<TenantDto> UpdateTenantAsync(Guid id, UpdateTenantRequest request, CancellationToken ct = default);
    Task<TenantDto> SetTenantStatusAsync(Guid id, TenantStatus status, CancellationToken ct = default);

    Task<SubscriptionDto?> GetSubscriptionAsync(Guid tenantId, CancellationToken ct = default);
    Task<SubscriptionDto> ChangeSubscriptionAsync(Guid tenantId, ChangeSubscriptionRequest request, CancellationToken ct = default);
    Task<SubscriptionDto> CancelSubscriptionAsync(Guid tenantId, CancellationToken ct = default);

    Task<PagedResult<PaymentDto>> GetPaymentsAsync(PaymentQuery query, CancellationToken ct = default);
    Task<PaymentDto> RecordPaymentAsync(RecordPaymentRequest request, CancellationToken ct = default);
    Task<PaymentDto> MarkPaymentPaidAsync(Guid id, string? reference, CancellationToken ct = default);
    Task<PaymentDto> HandlePaymentWebhookAsync(PaymentWebhookRequest request, CancellationToken ct = default);

    Task<OnboardingRequestDto> SubmitOnboardingAsync(CreateOnboardingRequest request, CancellationToken ct = default);
    Task<PagedResult<OnboardingRequestDto>> GetOnboardingAsync(PageQuery query, CancellationToken ct = default);
    Task<OnboardingRequestDto> GetOnboardingAsync(Guid id, CancellationToken ct = default);
    Task<OnboardingRequestDto> UpdateOnboardingStatusAsync(Guid id, UpdateOnboardingStatusRequest request, CancellationToken ct = default);
}
