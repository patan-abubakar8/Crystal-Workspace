using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Domain.Common;
using FluentValidation;

namespace CrystalSpace.Application.DTOs;



public sealed record AllocateLeaveBalanceRequest(
    Guid EmployeeId, Guid LeaveTypeId, int Year, double EntitledDays,
    double CarriedForwardDays, double AdjustedDays);



public sealed record ApplyLeaveRequest(
    Guid LeaveTypeId, DateOnly StartDate, DateOnly EndDate, string Reason,
    string? ContactNumber, Guid? HandoverToEmployeeId);



public sealed record CreateLeavePolicyRequest(
    string Name, Guid LeaveTypeId, double AnnualEntitlement, AccrualFrequency AccrualFrequency,
    double MaxCarryForwardDays, Guid? DepartmentId, bool IsDefault);



public sealed record CreateLeaveTypeRequest(
    string Name, string Code, bool IsPaid, bool RequiresApproval, int? MaxDaysPerRequest,
    bool CarryForward, string? Color);



public sealed record LeaveBalanceDto(
    Guid Id, Guid EmployeeId, string EmployeeName, Guid LeaveTypeId, string LeaveTypeName,
    int Year, double EntitledDays, double UsedDays, double CarriedForwardDays,
    double AdjustedDays, double AvailableDays);



public sealed record LeavePolicyDto(
    Guid Id, string Name, Guid LeaveTypeId, string LeaveTypeName, double AnnualEntitlement,
    string AccrualFrequency, double MaxCarryForwardDays, Guid? DepartmentId, bool IsDefault, bool IsActive);



public sealed class LeaveQuery : PageQuery
{
    public Guid? EmployeeId { get; set; }
    public Guid? LeaveTypeId { get; set; }
    public LeaveRequestStatus? Status { get; set; }
    public int? Year { get; set; }
}



public sealed record LeaveRequestDto(
    Guid Id, Guid EmployeeId, string EmployeeName, Guid LeaveTypeId, string LeaveTypeName,
    DateOnly StartDate, DateOnly EndDate, double TotalDays, string Reason, string Status,
    DateTime AppliedAt, DateTime? ReviewedAt, string? RejectionReason);



public sealed record LeaveTypeDto(
    Guid Id, string Name, string Code, bool IsPaid, bool RequiresApproval,
    int? MaxDaysPerRequest, bool CarryForward, string Color, bool IsActive);



public sealed record ReviewLeaveRequest(string Status, string? RejectionReason);



public sealed record UpdateLeavePolicyRequest(
    string Name, double AnnualEntitlement, AccrualFrequency AccrualFrequency,
    double MaxCarryForwardDays, Guid? DepartmentId, bool IsDefault, bool IsActive);



public sealed record UpdateLeaveTypeRequest(
    string Name, string Code, bool IsPaid, bool RequiresApproval, int? MaxDaysPerRequest,
    bool CarryForward, string? Color, bool IsActive);
