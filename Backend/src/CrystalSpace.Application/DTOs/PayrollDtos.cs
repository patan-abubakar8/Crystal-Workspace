using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Domain.Common;
using FluentValidation;

namespace CrystalSpace.Application.DTOs;



public sealed record CreatePayrollRunRequest(int Month, int Year, string? Notes);



public sealed record PayrollRunDetailsDto(PayrollRunDto Run, IReadOnlyList<PayslipDto> Payslips);



public sealed record PayrollRunDto(
    Guid Id, int Month, int Year, string Status, decimal TotalGross, decimal TotalDeductions,
    decimal TotalNet, int EmployeeCount, DateTime? ProcessedAt, string? Notes);



public sealed record PayslipDto(
    Guid Id, Guid PayrollRunId, int Month, int Year, Guid EmployeeId, string EmployeeName,
    string EmployeeCode, decimal Basic, decimal Hra, decimal Allowances, decimal Gross,
    decimal ProvidentFund, decimal ProfessionalTax, decimal Tds, decimal OtherDeductions,
    decimal Net, int DaysWorked, string Currency);



public sealed record SalaryStructureDto(
    Guid Id, Guid EmployeeId, string EmployeeName, decimal Basic, decimal Hra, decimal Conveyance,
    decimal MedicalAllowance, decimal SpecialAllowance, decimal ProvidentFund, decimal ProfessionalTax,
    decimal Tds, decimal Gross, decimal Net, string Currency, DateOnly EffectiveFrom,
    DateOnly? EffectiveTo, string? RevisionReason);



public sealed record UpsertSalaryStructureRequest(
    decimal Basic, decimal Hra, decimal Conveyance, decimal MedicalAllowance, decimal SpecialAllowance,
    decimal ProvidentFund, decimal ProfessionalTax, decimal Tds, string? Currency,
    DateOnly EffectiveFrom, string? RevisionReason);
