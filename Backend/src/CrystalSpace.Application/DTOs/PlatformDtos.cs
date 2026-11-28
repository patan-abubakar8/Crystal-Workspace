using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Domain.Common;
using FluentValidation;

namespace CrystalSpace.Application.DTOs;



public sealed record AddTicketMessageRequest(string Body, bool IsInternal);



public sealed record ChangeSubscriptionRequest(Guid PlanId, BillingCycle BillingCycle);



public sealed record CreateOnboardingRequest(
    string CompanyName,
    string OwnerName,
    string OwnerEmail,
    string? Phone,
    int EmployeeCount,
    string? PlanSlug,
    string? Message);



public sealed record CreatePlanRequest(
    string Name,
    string Slug,
    string? Description,
    decimal PriceMonthly,
    decimal PriceYearly,
    int? MaxUsers,
    int MaxStorageGb,
    IReadOnlyList<string>? Features,
    bool IsPopular,
    int DisplayOrder,
    string? CtaText,
    string? AccentColor,
    int TrialDays);



public sealed record CreateTenantRequest(
    string CompanyName,
    string Slug,
    string OwnerName,
    string OwnerEmail,
    string? PlanSlug,
    string? Timezone,
    string? Currency);



public sealed record CreateTicketRequest(string Subject, string Description, TicketPriority Priority);



public sealed record OnboardingRequestDto(
    Guid Id,
    string CompanyName,
    string? Slug,
    string OwnerName,
    string OwnerEmail,
    string? Phone,
    int EmployeeCount,
    Guid? PlanId,
    string? Message,
    string Status,
    string? Notes,
    Guid? TenantId,
    DateTime CreatedAt);



public sealed record PaymentDto(
    Guid Id,
    Guid TenantId,
    Guid? SubscriptionId,
    string InvoiceNumber,
    decimal Amount,
    string Currency,
    string Status,
    string Method,
    DateTime DueAt,
    DateTime? PaidAt,
    string? Reference,
    string? Notes);



public sealed class PaymentQuery : PageQuery
{
    public Guid? TenantId { get; set; }
    public PaymentStatus? Status { get; set; }
}



public sealed record PaymentWebhookRequest(string InvoiceNumber, PaymentStatus Status, string? Reference);



public sealed record PlanDto(
    Guid Id,
    string Name,
    string Slug,
    string? Description,
    decimal PriceMonthly,
    decimal PriceYearly,
    int? MaxUsers,
    int MaxStorageGb,
    IReadOnlyList<string> Features,
    bool IsActive,
    bool IsPopular,
    int DisplayOrder,
    string CtaText,
    string AccentColor,
    int TrialDays);



public sealed record RecordPaymentRequest(
    Guid TenantId,
    Guid? SubscriptionId,
    decimal Amount,
    string? Currency,
    string Method,
    string? Reference,
    string? Notes);



public sealed record SetTenantStatusRequest(TenantStatus Status);



public sealed record SubscriptionDto(
    Guid Id,
    Guid TenantId,
    Guid PlanId,
    string PlanName,
    string BillingCycle,
    string Status,
    DateTime StartsAt,
    DateTime? EndsAt,
    decimal Amount,
    string Currency);



public sealed record SupportTicketDto(
    Guid Id,
    Guid? TenantId,
    string Subject,
    string Description,
    string Priority,
    string Status,
    string CreatedByEmail,
    string? AssignedTo,
    DateTime? ResolvedAt,
    DateTime CreatedAt,
    int MessageCount);



public sealed record TenantDto(
    Guid Id,
    string CompanyName,
    string Slug,
    string? CustomDomain,
    string Status,
    Guid? PlanId,
    string? PlanName,
    string OwnerName,
    string OwnerEmail,
    string? Phone,
    string? Website,
    string? Country,
    string Timezone,
    string Currency,
    string? LogoUrl,
    DateTime? TrialEndsAt,
    int? MaxUsers,
    int UserCount,
    int EmployeeCount,
    DateTime CreatedAt);



public sealed class TenantQuery : PageQuery
{
    public TenantStatus? Status { get; set; }
    public Guid? PlanId { get; set; }
}



public sealed record TenantSummaryDto(Guid Id, string CompanyName, string Slug, string Status, string? PlanName, DateTime? TrialEndsAt);



public sealed record TicketDetailDto(SupportTicketDto Ticket, IReadOnlyList<TicketMessageDto> Messages);



public sealed record TicketMessageDto(Guid Id, string AuthorEmail, string Body, bool IsInternal, DateTime CreatedAt);



public sealed record UpdateOnboardingStatusRequest(OnboardingStatus Status, string? Notes);



public sealed record UpdatePlanRequest(
    string Name,
    string? Description,
    decimal PriceMonthly,
    decimal PriceYearly,
    int? MaxUsers,
    int MaxStorageGb,
    IReadOnlyList<string>? Features,
    bool IsActive,
    bool IsPopular,
    int DisplayOrder,
    string? CtaText,
    string? AccentColor,
    int TrialDays);



public sealed record UpdateTenantRequest(
    string CompanyName,
    string? CustomDomain,
    string OwnerName,
    string OwnerEmail,
    string? Phone,
    string? Website,
    string? Country,
    string? Timezone,
    string? Currency,
    string? LogoUrl,
    int? MaxUsers);



public sealed record UpdateTicketRequest(TicketStatus? Status, TicketPriority? Priority, string? AssignedTo);
