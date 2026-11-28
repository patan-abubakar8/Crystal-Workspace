using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Entities;
using FluentValidation;
using CrystalSpace.Application.DTOs;

namespace CrystalSpace.Application.Mappings;

public static class PlatformMappings
{
    public static PlanDto ToDto(this Plan p) => new(
        p.Id, p.Name, p.Slug, p.Description, p.PriceMonthly, p.PriceYearly,
        p.MaxUsers, p.MaxStorageGb, p.Features, p.IsActive, p.IsPopular,
        p.DisplayOrder, p.CtaText, p.AccentColor, p.TrialDays);

    public static TenantSummaryDto ToSummary(this Tenant t, string? planName) =>
        new(t.Id, t.CompanyName, t.Slug, t.Status.ToString(), planName, t.TrialEndsAt);

    public static TenantDto ToDto(this Tenant t, int userCount, int employeeCount) => new(
        t.Id, t.CompanyName, t.Slug, t.CustomDomain, t.Status.ToString(), t.PlanId, t.Plan?.Name,
        t.OwnerName, t.OwnerEmail, t.Phone, t.Website, t.Country, t.Timezone, t.Currency,
        t.LogoUrl, t.TrialEndsAt, t.MaxUsers, userCount, employeeCount, t.CreatedAt);

    public static SubscriptionDto ToDto(this Subscription s) => new(
        s.Id, s.TenantId, s.PlanId, s.Plan?.Name ?? string.Empty, s.BillingCycle.ToString(),
        s.Status.ToString(), s.StartsAt, s.EndsAt, s.Amount, s.Currency);

    public static PaymentDto ToDto(this Payment p) => new(
        p.Id, p.TenantId, p.SubscriptionId, p.InvoiceNumber, p.Amount, p.Currency,
        p.Status.ToString(), p.Method, p.DueAt, p.PaidAt, p.Reference, p.Notes);

    public static OnboardingRequestDto ToDto(this OnboardingRequest r) => new(
        r.Id, r.CompanyName, r.Slug, r.OwnerName, r.OwnerEmail, r.Phone, r.EmployeeCount,
        r.PlanId, r.Message, r.Status.ToString(), r.Notes, r.TenantId, r.CreatedAt);

    public static SupportTicketDto ToDto(this SupportTicket t) => new(
        t.Id, t.TenantId, t.Subject, t.Description, t.Priority.ToString(), t.Status.ToString(),
        t.CreatedByEmail, t.AssignedTo, t.ResolvedAt, t.CreatedAt, t.Messages.Count);

    public static TicketMessageDto ToDto(this TicketMessage m) =>
        new(m.Id, m.AuthorEmail, m.Body, m.IsInternal, m.CreatedAt);
}
