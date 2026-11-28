using CrystalSpace.Api.Filters;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces.Services;
using CrystalSpace.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrystalSpace.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/attendance")]
public sealed class AttendanceController(IUnitOfService services) : ControllerBase
{
    [HttpPost("punch")]
    [RequirePermission(PermissionCatalog.AttendanceClock)]
    public async Task<IActionResult> Punch(PunchRequest request, [FromQuery] Guid? employeeId, CancellationToken ct) =>
        Ok(ApiResponse<AttendanceRecordDto>.Ok(await services.Attendance.PunchAsync(request, employeeId, ct)));

    [HttpGet("today")]
    [RequirePermission(PermissionCatalog.AttendanceView)]
    public async Task<IActionResult> GetToday([FromQuery] Guid? employeeId, CancellationToken ct) =>
        Ok(ApiResponse<AttendanceTodayDto>.Ok(await services.Attendance.GetTodayAsync(employeeId, ct)));

    [HttpGet("records")]
    [RequirePermission(PermissionCatalog.AttendanceView)]
    public async Task<IActionResult> GetPaged([FromQuery] AttendanceQuery query, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<AttendanceRecordDto>>.Ok(await services.Attendance.GetPagedAsync(query, ct)));

    [HttpGet("summary")]
    [RequirePermission(PermissionCatalog.AttendanceView)]
    public async Task<IActionResult> GetSummary(
        [FromQuery] Guid? employeeId, [FromQuery] int year, [FromQuery] int month, CancellationToken ct) =>
        Ok(ApiResponse<AttendanceSummaryDto>.Ok(
            await services.Attendance.GetSummaryAsync(employeeId, year, month, ct)));

    [HttpGet("heatmap")]
    [RequirePermission(PermissionCatalog.AttendanceView)]
    public async Task<IActionResult> GetHeatmap(
        [FromQuery] Guid? employeeId, [FromQuery] int year, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<AttendanceDayDto>>.Ok(
            await services.Attendance.GetHeatmapAsync(employeeId, year, ct)));

    [HttpGet("overview")]
    [RequirePermission(PermissionCatalog.AttendanceView)]
    public async Task<IActionResult> GetOverview([FromQuery] DateOnly? date, CancellationToken ct) =>
        Ok(ApiResponse<OrgAttendanceOverviewDto>.Ok(await services.Attendance.GetOrgOverviewAsync(date, ct)));

    [HttpPut("records/{id:guid}/correct")]
    [RequirePermission(PermissionCatalog.AttendanceManage)]
    public async Task<IActionResult> Correct(Guid id, CorrectAttendanceRequest request, CancellationToken ct) =>
        Ok(ApiResponse<AttendanceRecordDto>.Ok(await services.Attendance.CorrectAsync(id, request, ct), "Record corrected"));

    // ------------------------------------------------------------ policies

    [HttpGet("policies")]
    [RequirePermission(PermissionCatalog.AttendanceView)]
    public async Task<IActionResult> GetPolicies(CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<AttendancePolicyDto>>.Ok(await services.Attendance.GetPoliciesAsync(ct)));

    [HttpGet("policies/{id:guid}")]
    [RequirePermission(PermissionCatalog.AttendanceView)]
    public async Task<IActionResult> GetPolicy(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<AttendancePolicyDto>.Ok(await services.Attendance.GetPolicyAsync(id, ct)));

    [HttpPost("policies")]
    [RequirePermission(PermissionCatalog.AttendanceManage)]
    public async Task<IActionResult> CreatePolicy(CreateAttendancePolicyRequest request, CancellationToken ct) =>
        Ok(ApiResponse<AttendancePolicyDto>.Ok(await services.Attendance.CreatePolicyAsync(request, ct), "Policy created"));

    [HttpPut("policies/{id:guid}")]
    [RequirePermission(PermissionCatalog.AttendanceManage)]
    public async Task<IActionResult> UpdatePolicy(Guid id, UpdateAttendancePolicyRequest request, CancellationToken ct) =>
        Ok(ApiResponse<AttendancePolicyDto>.Ok(await services.Attendance.UpdatePolicyAsync(id, request, ct), "Policy updated"));

    [HttpDelete("policies/{id:guid}")]
    [RequirePermission(PermissionCatalog.AttendanceManage)]
    public async Task<IActionResult> DeletePolicy(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Attendance.DeletePolicyAsync(id, ct)));

    // ------------------------------------------------------------ regularizations

    [HttpGet("regularizations")]
    [RequirePermission(PermissionCatalog.AttendanceView)]
    public async Task<IActionResult> GetRegularizations(
        [FromQuery] PageQuery query, [FromQuery] RequestDecision? status, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<RegularizationDto>>.Ok(
            await services.Attendance.GetRegularizationsAsync(query, status, ct)));

    [HttpPost("regularizations")]
    [RequirePermission(PermissionCatalog.AttendanceClock)]
    public async Task<IActionResult> CreateRegularization(CreateRegularizationRequest request, CancellationToken ct) =>
        Ok(ApiResponse<RegularizationDto>.Ok(
            await services.Attendance.CreateRegularizationAsync(request, ct), "Regularization requested"));

    [HttpPut("regularizations/{id:guid}/review")]
    [RequirePermission(PermissionCatalog.AttendanceApprove)]
    public async Task<IActionResult> ReviewRegularization(
        Guid id, ReviewRegularizationRequest request, CancellationToken ct) =>
        Ok(ApiResponse<RegularizationDto>.Ok(await services.Attendance.ReviewRegularizationAsync(id, request, ct)));
}
