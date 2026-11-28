using CrystalSpace.Api.Filters;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrystalSpace.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/dashboard")]
public sealed class DashboardController(IUnitOfService services) : ControllerBase
{
    [HttpGet("stats")]
    [RequirePermission(PermissionCatalog.DashboardView)]
    public async Task<IActionResult> GetStats(CancellationToken ct) =>
        Ok(ApiResponse<DashboardStatsDto>.Ok(await services.Dashboard.GetStatsAsync(ct)));

    [HttpGet("me")]
    public async Task<IActionResult> GetMine(CancellationToken ct) =>
        Ok(ApiResponse<MyDashboardDto>.Ok(await services.Dashboard.GetMineAsync(ct)));

    [HttpGet("reports/headcount")]
    [RequirePermission(PermissionCatalog.ReportsView)]
    public async Task<IActionResult> GetHeadcountReport(CancellationToken ct) =>
        Ok(ApiResponse<HeadcountReportDto>.Ok(await services.Dashboard.GetHeadcountReportAsync(ct)));

    [HttpGet("reports/attendance")]
    [RequirePermission(PermissionCatalog.ReportsView)]
    public async Task<IActionResult> GetAttendanceReport(
        [FromQuery] DateOnly from, [FromQuery] DateOnly to, CancellationToken ct) =>
        Ok(ApiResponse<AttendanceReportDto>.Ok(await services.Dashboard.GetAttendanceReportAsync(from, to, ct)));

    [HttpGet("reports/leave")]
    [RequirePermission(PermissionCatalog.ReportsView)]
    public async Task<IActionResult> GetLeaveReport([FromQuery] int year, CancellationToken ct) =>
        Ok(ApiResponse<LeaveReportDto>.Ok(await services.Dashboard.GetLeaveReportAsync(year, ct)));

    [HttpGet("reports/expenses")]
    [RequirePermission(PermissionCatalog.ReportsView)]
    public async Task<IActionResult> GetExpenseReport(
        [FromQuery] DateOnly from, [FromQuery] DateOnly to, CancellationToken ct) =>
        Ok(ApiResponse<ExpenseReportDto>.Ok(await services.Dashboard.GetExpenseReportAsync(from, to, ct)));

    [HttpGet("reports/payroll")]
    [RequirePermission(PermissionCatalog.ReportsView)]
    public async Task<IActionResult> GetPayrollReport([FromQuery] int year, CancellationToken ct) =>
        Ok(ApiResponse<PayrollReportDto>.Ok(await services.Dashboard.GetPayrollReportAsync(year, ct)));

    [HttpGet("reports/recruitment")]
    [RequirePermission(PermissionCatalog.ReportsView)]
    public async Task<IActionResult> GetRecruitmentReport(CancellationToken ct) =>
        Ok(ApiResponse<RecruitmentReportDto>.Ok(await services.Dashboard.GetRecruitmentReportAsync(ct)));

    [HttpGet("reports/projects")]
    [RequirePermission(PermissionCatalog.ReportsView)]
    public async Task<IActionResult> GetProjectReport(CancellationToken ct) =>
        Ok(ApiResponse<ProjectReportDto>.Ok(await services.Dashboard.GetProjectReportAsync(ct)));
}
