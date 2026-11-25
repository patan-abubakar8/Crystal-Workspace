using System.ComponentModel.DataAnnotations;
using CrystalWorkspace.Domain.Enums;

namespace CrystalWorkspace.Application.DTOs;

public sealed record OnboardingRequestDto(
    Guid Id,
    string CompanyName,
    string ContactName,
    string Email,
    string? Phone,
    int? EmployeeCount,
    string? Message,
    string? RequestedPlanSlug,
    OnboardingStatus Status,
    DateTime CreatedAt);

public sealed record CreateOnboardingRequest(
    [Required, StringLength(255, MinimumLength = 2)] string CompanyName,
    [Required, StringLength(255, MinimumLength = 2)] string ContactName,
    [Required, EmailAddress, StringLength(255)] string Email,
    [StringLength(50)] string? Phone = null,
    [Range(1, 1000000)] int? EmployeeCount = null,
    [StringLength(2000)] string? Message = null,
    [StringLength(100)] string? RequestedPlanSlug = null);

public sealed record UpdateOnboardingStatusRequest(
    [Required] OnboardingStatus Status);
