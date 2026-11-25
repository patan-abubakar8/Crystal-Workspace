using System.ComponentModel.DataAnnotations;

namespace CrystalWorkspace.Application.DTOs;

public sealed record PlanDto(
    Guid Id,
    string Name,
    string Slug,
    decimal PriceMonthly,
    decimal PriceYearly,
    int? MaxUsers,
    int MaxStorageGb,
    IReadOnlyList<string> Features,
    bool IsPopular,
    bool IsActive,
    int DisplayOrder,
    string CtaText,
    string AccentColor);

public sealed record CreatePlanRequest(
    [Required, StringLength(100, MinimumLength = 2)] string Name,
    [Required, StringLength(100, MinimumLength = 2)] string Slug,
    [Range(0, 100000)] decimal PriceMonthly,
    [Range(0, 1000000)] decimal PriceYearly,
    [Range(1, 1000000)] int? MaxUsers,
    [Range(1, 100000)] int MaxStorageGb,
    IReadOnlyList<string> Features,
    bool IsPopular = false,
    bool IsActive = true,
    int DisplayOrder = 0,
    [StringLength(50)] string CtaText = "Get Started",
    [StringLength(20)] string AccentColor = "#10B981");

public sealed record UpdatePlanRequest(
    [Required, StringLength(100, MinimumLength = 2)] string Name,
    [Range(0, 100000)] decimal PriceMonthly,
    [Range(0, 1000000)] decimal PriceYearly,
    [Range(1, 1000000)] int? MaxUsers,
    [Range(1, 100000)] int MaxStorageGb,
    IReadOnlyList<string> Features,
    bool IsPopular,
    bool IsActive,
    int DisplayOrder,
    [StringLength(50)] string CtaText,
    [StringLength(20)] string AccentColor);
