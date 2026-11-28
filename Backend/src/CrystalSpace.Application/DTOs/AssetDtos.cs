using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Domain.Common;
using FluentValidation;

namespace CrystalSpace.Application.DTOs;



public sealed record AssetCategoryDto(Guid Id, string Name, string? Description, decimal DepreciationRate, bool IsActive, int AssetCount);



public sealed record AssetDto(
    Guid Id, string AssetTag, string Name, Guid CategoryId, string CategoryName, string? Manufacturer,
    string? Model, string? SerialNumber, DateOnly? PurchaseDate, decimal PurchaseCost, string Condition,
    string Status, Guid? AssignedToEmployeeId, string? AssignedToName, DateTime? AssignedAt,
    string? Location, string? Notes);



public sealed class AssetQuery : PageQuery
{
    public Guid? CategoryId { get; set; }
    public AssetStatus? Status { get; set; }
    public Guid? AssignedToEmployeeId { get; set; }
}



public sealed record AssetRequestDto(
    Guid Id, Guid EmployeeId, string EmployeeName, Guid AssetCategoryId, string CategoryName,
    Guid? AssetId, string Justification, string Status, DateTime? ReviewedAt,
    string? ReviewComment, Guid? FulfilledAssetId, DateTime CreatedAt);



public sealed record AssignAssetRequest(Guid EmployeeId, string ConditionOnAssign, string? Notes);



public sealed record CreateAssetCategoryRequest(string Name, string? Description, decimal DepreciationRate);



public sealed record CreateAssetRequest(
    string AssetTag, string Name, Guid CategoryId, string? Manufacturer, string? Model,
    string? SerialNumber, DateOnly? PurchaseDate, decimal PurchaseCost, string? Condition,
    string? Location, string? Notes);



public sealed record CreateAssetRequestRequest(Guid AssetCategoryId, string Justification, Guid? AssetId);



public sealed record FulfillAssetRequestRequest(Guid AssetId, string? Comment);



public sealed record ReturnAssetRequest(string ConditionOnReturn, string? Notes);



public sealed record ReviewAssetRequestRequest(string Decision, string? Comment);



public sealed record UpdateAssetCategoryRequest(string Name, string? Description, decimal DepreciationRate, bool IsActive);



public sealed record UpdateAssetRequest(
    string Name, Guid CategoryId, string? Manufacturer, string? Model, string? SerialNumber,
    DateOnly? PurchaseDate, decimal PurchaseCost, string? Condition, AssetStatus Status,
    string? Location, string? Notes);
