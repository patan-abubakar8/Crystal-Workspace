using CrystalSpace.Api.Filters;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrystalSpace.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/payroll")]
public sealed class PayrollController(IUnitOfService services) : ControllerBase
{
    // ------------------------------------------------------------ structures

    [HttpGet("employees/{employeeId:guid}/salary")]
    [RequirePermission(PermissionCatalog.PayrollView)]
    public async Task<IActionResult> GetStructure(Guid employeeId, CancellationToken ct)
    {
        var structure = await services.Payroll.GetStructureAsync(employeeId, ct);
        return structure is null
            ? NotFound(ApiResponse<SalaryStructureDto>.Fail("No active salary structure for this employee"))
            : Ok(ApiResponse<SalaryStructureDto>.Ok(structure));
    }

    [HttpGet("employees/{employeeId:guid}/salary/history")]
    [RequirePermission(PermissionCatalog.PayrollView)]
    public async Task<IActionResult> GetStructureHistory(Guid employeeId, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<SalaryStructureDto>>.Ok(
            await services.Payroll.GetStructureHistoryAsync(employeeId, ct)));

    [HttpPut("employees/{employeeId:guid}/salary")]
    [RequirePermission(PermissionCatalog.PayrollManage)]
    public async Task<IActionResult> UpsertStructure(
        Guid employeeId, UpsertSalaryStructureRequest request, CancellationToken ct) =>
        Ok(ApiResponse<SalaryStructureDto>.Ok(
            await services.Payroll.UpsertStructureAsync(employeeId, request, ct), "Salary structure saved"));

    // ------------------------------------------------------------ runs

    [HttpGet("runs")]
    [RequirePermission(PermissionCatalog.PayrollView)]
    public async Task<IActionResult> GetRuns([FromQuery] PageQuery query, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<PayrollRunDto>>.Ok(await services.Payroll.GetRunsAsync(query, ct)));

    [HttpGet("runs/{id:guid}")]
    [RequirePermission(PermissionCatalog.PayrollView)]
    public async Task<IActionResult> GetRun(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<PayrollRunDetailsDto>.Ok(await services.Payroll.GetRunAsync(id, ct)));

    [HttpPost("runs")]
    [RequirePermission(PermissionCatalog.PayrollManage)]
    public async Task<IActionResult> CreateRun(CreatePayrollRunRequest request, CancellationToken ct) =>
        Ok(ApiResponse<PayrollRunDto>.Ok(await services.Payroll.CreateRunAsync(request, ct), "Payroll run created"));

    [HttpPost("runs/{id:guid}/calculate")]
    [RequirePermission(PermissionCatalog.PayrollManage)]
    public async Task<IActionResult> CalculateRun(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<PayrollRunDto>.Ok(await services.Payroll.CalculateRunAsync(id, ct), "Payroll calculated"));

    [HttpPost("runs/{id:guid}/approve")]
    [RequirePermission(PermissionCatalog.PayrollApprove)]
    public async Task<IActionResult> ApproveRun(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<PayrollRunDto>.Ok(await services.Payroll.ApproveRunAsync(id, ct), "Payroll approved"));

    [HttpPost("runs/{id:guid}/pay")]
    [RequirePermission(PermissionCatalog.PayrollApprove)]
    public async Task<IActionResult> MarkRunPaid(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<PayrollRunDto>.Ok(await services.Payroll.MarkRunPaidAsync(id, ct), "Payroll marked as paid"));

    [HttpDelete("runs/{id:guid}")]
    [RequirePermission(PermissionCatalog.PayrollManage)]
    public async Task<IActionResult> DeleteRun(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Payroll.DeleteRunAsync(id, ct)));

    // ------------------------------------------------------------ payslips

    [HttpGet("payslips")]
    [RequirePermission(PermissionCatalog.PayrollView)]
    public async Task<IActionResult> GetPayslips([FromQuery] Guid? employeeId, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<PayslipDto>>.Ok(await services.Payroll.GetPayslipsAsync(employeeId, ct)));

    [HttpGet("payslips/{id:guid}")]
    [RequirePermission(PermissionCatalog.PayrollView)]
    public async Task<IActionResult> GetPayslip(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<PayslipDto>.Ok(await services.Payroll.GetPayslipAsync(id, ct)));
}
