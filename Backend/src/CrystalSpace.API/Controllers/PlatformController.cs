using CrystalSpace.Api.Filters;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces.Services;
using CrystalSpace.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrystalSpace.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/platform")]
public sealed class PlatformController(IUnitOfService services) : ControllerBase
{
    // ------------------------------------------------------------ plans

    [HttpGet("plans")]
    public async Task<IActionResult> GetPlans([FromQuery] bool includeInactive, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<PlanDto>>.Ok(await services.Platform.GetPlansAsync(includeInactive, ct)));

    [HttpGet("plans/{id:guid}")]
    public async Task<IActionResult> GetPlan(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<PlanDto>.Ok(await services.Platform.GetPlanAsync(id, ct)));

    [HttpPost("plans")]
    [RequirePermission(PermissionCatalog.SettingsManage)]
    public async Task<IActionResult> CreatePlan(CreatePlanRequest request, CancellationToken ct) =>
        Ok(ApiResponse<PlanDto>.Ok(await services.Platform.CreatePlanAsync(request, ct), "Plan created"));

    [HttpPut("plans/{id:guid}")]
    [RequirePermission(PermissionCatalog.SettingsManage)]
    public async Task<IActionResult> UpdatePlan(Guid id, UpdatePlanRequest request, CancellationToken ct) =>
        Ok(ApiResponse<PlanDto>.Ok(await services.Platform.UpdatePlanAsync(id, request, ct), "Plan updated"));

    [HttpDelete("plans/{id:guid}")]
    [RequirePermission(PermissionCatalog.SettingsManage)]
    public async Task<IActionResult> DeletePlan(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Platform.DeletePlanAsync(id, ct)));

    // ------------------------------------------------------------ tenants

    [HttpGet("tenants")]
    [RequirePermission(PermissionCatalog.SettingsView)]
    public async Task<IActionResult> GetTenants([FromQuery] TenantQuery query, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<TenantDto>>.Ok(await services.Platform.GetTenantsAsync(query, ct)));

    [HttpGet("tenants/{id:guid}")]
    [RequirePermission(PermissionCatalog.SettingsView)]
    public async Task<IActionResult> GetTenant(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<TenantDto>.Ok(await services.Platform.GetTenantAsync(id, ct)));

    [HttpGet("tenants/by-slug/{slug}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetTenantBySlug(string slug, CancellationToken ct) =>
        Ok(ApiResponse<TenantDto>.Ok(await services.Platform.GetTenantBySlugAsync(slug, ct)));

    [HttpPost("tenants")]
    [RequirePermission(PermissionCatalog.SettingsManage)]
    public async Task<IActionResult> CreateTenant(CreateTenantRequest request, CancellationToken ct) =>
        Ok(ApiResponse<TenantDto>.Ok(await services.Platform.CreateTenantAsync(request, ct), "Tenant created"));

    [HttpPut("tenants/{id:guid}")]
    [RequirePermission(PermissionCatalog.SettingsManage)]
    public async Task<IActionResult> UpdateTenant(Guid id, UpdateTenantRequest request, CancellationToken ct) =>
        Ok(ApiResponse<TenantDto>.Ok(await services.Platform.UpdateTenantAsync(id, request, ct), "Tenant updated"));

    [HttpPatch("tenants/{id:guid}/status")]
    [RequirePermission(PermissionCatalog.SettingsManage)]
    public async Task<IActionResult> SetTenantStatus(Guid id, [FromQuery] TenantStatus status, CancellationToken ct) =>
        Ok(ApiResponse<TenantDto>.Ok(await services.Platform.SetTenantStatusAsync(id, status, ct)));

    // ------------------------------------------------------------ subscription and billing

    [HttpGet("tenants/{tenantId:guid}/subscription")]
    [RequirePermission(PermissionCatalog.BillingView)]
    public async Task<IActionResult> GetSubscription(Guid tenantId, CancellationToken ct)
    {
        var subscription = await services.Platform.GetSubscriptionAsync(tenantId, ct);
        return subscription is null
            ? NotFound(ApiResponse<SubscriptionDto>.Fail("No subscription found for this workspace"))
            : Ok(ApiResponse<SubscriptionDto>.Ok(subscription));
    }

    [HttpPut("tenants/{tenantId:guid}/subscription")]
    [RequirePermission(PermissionCatalog.BillingManage)]
    public async Task<IActionResult> ChangeSubscription(
        Guid tenantId, ChangeSubscriptionRequest request, CancellationToken ct) =>
        Ok(ApiResponse<SubscriptionDto>.Ok(
            await services.Platform.ChangeSubscriptionAsync(tenantId, request, ct), "Subscription updated"));

    [HttpDelete("tenants/{tenantId:guid}/subscription")]
    [RequirePermission(PermissionCatalog.BillingManage)]
    public async Task<IActionResult> CancelSubscription(Guid tenantId, CancellationToken ct) =>
        Ok(ApiResponse<SubscriptionDto>.Ok(await services.Platform.CancelSubscriptionAsync(tenantId, ct)));

    [HttpGet("payments")]
    [RequirePermission(PermissionCatalog.BillingView)]
    public async Task<IActionResult> GetPayments([FromQuery] PaymentQuery query, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<PaymentDto>>.Ok(await services.Platform.GetPaymentsAsync(query, ct)));

    [HttpPost("payments")]
    [RequirePermission(PermissionCatalog.BillingManage)]
    public async Task<IActionResult> RecordPayment(RecordPaymentRequest request, CancellationToken ct) =>
        Ok(ApiResponse<PaymentDto>.Ok(await services.Platform.RecordPaymentAsync(request, ct), "Payment recorded"));

    [HttpPost("payments/{id:guid}/pay")]
    [RequirePermission(PermissionCatalog.BillingManage)]
    public async Task<IActionResult> MarkPaymentPaid(Guid id, [FromQuery] string? reference, CancellationToken ct) =>
        Ok(ApiResponse<PaymentDto>.Ok(await services.Platform.MarkPaymentPaidAsync(id, reference, ct)));

    [HttpPost("payments/webhook")]
    [AllowAnonymous]
    public async Task<IActionResult> PaymentWebhook(PaymentWebhookRequest request, CancellationToken ct) =>
        Ok(ApiResponse<PaymentDto>.Ok(await services.Platform.HandlePaymentWebhookAsync(request, ct)));

    // ------------------------------------------------------------ onboarding

    [HttpPost("onboarding")]
    [AllowAnonymous]
    public async Task<IActionResult> SubmitOnboarding(CreateOnboardingRequest request, CancellationToken ct) =>
        Ok(ApiResponse<OnboardingRequestDto>.Ok(
            await services.Platform.SubmitOnboardingAsync(request, ct), "Request received"));

    [HttpGet("onboarding")]
    [RequirePermission(PermissionCatalog.SettingsView)]
    public async Task<IActionResult> GetOnboarding([FromQuery] PageQuery query, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<OnboardingRequestDto>>.Ok(await services.Platform.GetOnboardingAsync(query, ct)));

    [HttpGet("onboarding/{id:guid}")]
    [RequirePermission(PermissionCatalog.SettingsView)]
    public async Task<IActionResult> GetOnboarding(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OnboardingRequestDto>.Ok(await services.Platform.GetOnboardingAsync(id, ct)));

    [HttpPatch("onboarding/{id:guid}/status")]
    [RequirePermission(PermissionCatalog.SettingsManage)]
    public async Task<IActionResult> UpdateOnboardingStatus(
        Guid id, UpdateOnboardingStatusRequest request, CancellationToken ct) =>
        Ok(ApiResponse<OnboardingRequestDto>.Ok(
            await services.Platform.UpdateOnboardingStatusAsync(id, request, ct)));
}
