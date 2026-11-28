using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Entities;
using FluentValidation;
using CrystalSpace.Application.DTOs;

namespace CrystalSpace.Application.Mappings;

public static class OperationsMappings
{
    public static AttendanceRecordDto ToDto(this AttendanceRecord a) => new(
        a.Id, a.EmployeeId, a.Employee?.FullName ?? string.Empty, a.Employee?.EmployeeCode,
        a.Employee?.Department?.Name, a.Date, a.ClockIn, a.ClockOut, a.TotalMinutes,
        a.Status.ToString(), a.WorkMode.ToString(), a.IpAddress, a.IsRegularized, a.Notes);

    public static AttendancePolicyDto ToDto(this AttendancePolicy p) => new(
        p.Id, p.Name, p.DepartmentId, p.WorkStartTime.ToString("HH:mm"), p.WorkEndTime.ToString("HH:mm"),
        p.GraceMinutes, p.MinimumHours, p.HalfDayHours, p.WeekendDays, p.AllowRemote,
        p.IpRestricted, p.IsDefault, p.IsActive);

    public static RegularizationDto ToDto(this RegularizationRequest r, string employeeName) => new(
        r.Id, r.EmployeeId, employeeName, r.Date, r.RequestedClockIn, r.RequestedClockOut,
        r.Reason, r.Status.ToString(), r.ReviewComment, r.CreatedAt);

    public static LeaveTypeDto ToDto(this LeaveType t) => new(
        t.Id, t.Name, t.Code, t.IsPaid, t.RequiresApproval, t.MaxDaysPerRequest,
        t.CarryForward, t.Color, t.IsActive);

    public static LeavePolicyDto ToDto(this LeavePolicy p) => new(
        p.Id, p.Name, p.LeaveTypeId, p.LeaveType?.Name ?? string.Empty, p.AnnualEntitlement,
        p.AccrualFrequency.ToString(), p.MaxCarryForwardDays, p.DepartmentId, p.IsDefault, p.IsActive);

    public static LeaveBalanceDto ToDto(this LeaveBalance b) => new(
        b.Id, b.EmployeeId, b.Employee?.FullName ?? string.Empty, b.LeaveTypeId,
        b.LeaveType?.Name ?? string.Empty, b.Year, b.EntitledDays, b.UsedDays,
        b.CarriedForwardDays, b.AdjustedDays, b.AvailableDays);

    public static LeaveRequestDto ToDto(this LeaveRequest r) => new(
        r.Id, r.EmployeeId, r.Employee?.FullName ?? string.Empty, r.LeaveTypeId,
        r.LeaveType?.Name ?? string.Empty, r.StartDate, r.EndDate, r.TotalDays, r.Reason,
        r.Status.ToString(), r.AppliedAt, r.ReviewedAt, r.RejectionReason);

    public static SalaryStructureDto ToDto(this SalaryStructure s) => new(
        s.Id, s.EmployeeId, s.Employee?.FullName ?? string.Empty, s.Basic, s.Hra, s.Conveyance,
        s.MedicalAllowance, s.SpecialAllowance, s.ProvidentFund, s.ProfessionalTax, s.Tds,
        s.Gross, s.Net, s.Currency, s.EffectiveFrom, s.EffectiveTo, s.RevisionReason);

    public static PayrollRunDto ToDto(this PayrollRun r) => new(
        r.Id, r.Month, r.Year, r.Status.ToString(), r.TotalGross, r.TotalDeductions, r.TotalNet,
        r.EmployeeCount, r.ProcessedAt, r.Notes);

    public static PayslipDto ToDto(this Payslip p) => new(
        p.Id, p.PayrollRunId, p.PayrollRun?.Month ?? 0, p.PayrollRun?.Year ?? 0, p.EmployeeId,
        p.Employee?.FullName ?? string.Empty, p.Employee?.EmployeeCode ?? string.Empty,
        p.Basic, p.Hra, p.Allowances, p.Gross, p.ProvidentFund, p.ProfessionalTax, p.Tds,
        p.OtherDeductions, p.Net, p.DaysWorked, p.Currency);

    public static AssetCategoryDto ToDto(this AssetCategory c, int assetCount) =>
        new(c.Id, c.Name, c.Description, c.DepreciationRate, c.IsActive, assetCount);

    public static AssetDto ToDto(this Asset a) => new(
        a.Id, a.AssetTag, a.Name, a.CategoryId, a.Category?.Name ?? string.Empty, a.Manufacturer,
        a.Model, a.SerialNumber, a.PurchaseDate, a.PurchaseCost, a.Condition, a.Status.ToString(),
        a.AssignedToEmployeeId, null, a.AssignedAt, a.Location, a.Notes);

    public static AssetRequestDto ToDto(this AssetRequest r) => new(
        r.Id, r.EmployeeId, r.Employee?.FullName ?? string.Empty, r.AssetCategoryId,
        r.AssetCategory?.Name ?? string.Empty, r.AssetId, r.Justification, r.Status.ToString(),
        r.ReviewedAt, r.ReviewComment, r.FulfilledAssetId, r.CreatedAt);

    public static ExpenseCategoryDto ToDto(this ExpenseCategory c, int expenseCount) =>
        new(c.Id, c.Name, c.Code, c.RequiresReceipt, c.MaxAmountPerClaim, c.IsActive, expenseCount);

    public static ExpenseDto ToDto(this Expense e) => new(
        e.Id, e.EmployeeId, e.Employee?.FullName ?? string.Empty, e.CategoryId,
        e.Category?.Name ?? string.Empty, e.Title, e.Description, e.Amount, e.Currency,
        e.ExpenseDate, e.Status.ToString(), e.ReceiptUrl, e.SubmittedAt, e.ReviewedAt,
        e.ReviewComment, e.ReimbursedAt, e.PaymentReference);
}
