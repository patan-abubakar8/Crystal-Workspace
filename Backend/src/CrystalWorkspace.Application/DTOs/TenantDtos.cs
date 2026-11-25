using System.ComponentModel.DataAnnotations;
using CrystalWorkspace.Domain.Enums;

namespace CrystalWorkspace.Application.DTOs;

public sealed record TenantDto(
    Guid Id,
    string CompanyName,
    string Slug,
    string? CustomDomain,
    string DbName,
    TenantStatus Status,
    Guid PlanId,
    string? PlanName,
    DateTime? TrialEndsAt,
    string OwnerEmail,
    string OwnerName,
    int? MaxUsers,
    DateTime CreatedAt);

public sealed record CreateTenantRequest(
    [Required, StringLength(255, MinimumLength = 2)] string CompanyName,
    [Required, StringLength(100, MinimumLength = 2), RegularExpression(@"^[a-z0-9-]+$", ErrorMessage = "Slug must contain only lowercase letters, numbers, and hyphens.")] string Slug,
    [Required] Guid PlanId,
    [Required, EmailAddress, StringLength(255)] string OwnerEmail,
    [Required, StringLength(255, MinimumLength = 2)] string OwnerName,
    [StringLength(255)] string? CustomDomain = null);

public sealed record UpdateTenantStatusRequest(
    [Required] TenantStatus Status);
