using CrystalSpace.Api.Filters;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrystalSpace.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/leaves")]
public sealed class LeavesController(IUnitOfService services) : ControllerBase
{
    // ------------------------------------------------------------ types

    [HttpGet("types")]
    [RequirePermission(PermissionCatalog.LeaveView)]
    public async Task<IActionResult> GetTypes(CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<LeaveTypeDto>>.Ok(await services.Leaves.GetTypesAsync(ct)));

    [HttpGet("types/{id:guid}")]
    [RequirePermission(PermissionCatalog.LeaveView)]
    public async Task<IActionResult> GetType(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<LeaveTypeDto>.Ok(await services.Leaves.GetTypeAsync(id, ct)));

    [HttpPost("types")]
    [RequirePermission(PermissionCatalog.LeaveManage)]
    public async Task<IActionResult> CreateType(CreateLeaveTypeRequest request, CancellationToken ct) =>
        Ok(ApiResponse<LeaveTypeDto>.Ok(await services.Leaves.CreateTypeAsync(request, ct), "Leave type created"));

    [HttpPut("types/{id:guid}")]
    [RequirePermission(PermissionCatalog.LeaveManage)]
    public async Task<IActionResult> UpdateType(Guid id, UpdateLeaveTypeRequest request, CancellationToken ct) =>
        Ok(ApiResponse<LeaveTypeDto>.Ok(await services.Leaves.UpdateTypeAsync(id, request, ct), "Leave type updated"));

    [HttpDelete("types/{id:guid}")]
    [RequirePermission(PermissionCatalog.LeaveManage)]
    public async Task<IActionResult> DeleteType(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Leaves.DeleteTypeAsync(id, ct)));

    // ------------------------------------------------------------ policies

    [HttpGet("policies")]
    [RequirePermission(PermissionCatalog.LeaveView)]
    public async Task<IActionResult> GetPolicies(CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<LeavePolicyDto>>.Ok(await services.Leaves.GetPoliciesAsync(ct)));

    [HttpPost("policies")]
    [RequirePermission(PermissionCatalog.LeaveManage)]
    public async Task<IActionResult> CreatePolicy(CreateLeavePolicyRequest request, CancellationToken ct) =>
        Ok(ApiResponse<LeavePolicyDto>.Ok(await services.Leaves.CreatePolicyAsync(request, ct), "Leave policy created"));

    [HttpPut("policies/{id:guid}")]
    [RequirePermission(PermissionCatalog.LeaveManage)]
    public async Task<IActionResult> UpdatePolicy(Guid id, UpdateLeavePolicyRequest request, CancellationToken ct) =>
        Ok(ApiResponse<LeavePolicyDto>.Ok(await services.Leaves.UpdatePolicyAsync(id, request, ct), "Leave policy updated"));

    [HttpDelete("policies/{id:guid}")]
    [RequirePermission(PermissionCatalog.LeaveManage)]
    public async Task<IActionResult> DeletePolicy(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Leaves.DeletePolicyAsync(id, ct)));

    // ------------------------------------------------------------ balances

    [HttpGet("balances")]
    [RequirePermission(PermissionCatalog.LeaveView)]
    public async Task<IActionResult> GetBalances(
        [FromQuery] Guid? employeeId, [FromQuery] int? year, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<LeaveBalanceDto>>.Ok(
            await services.Leaves.GetBalancesAsync(employeeId, year, ct)));

    [HttpPost("balances")]
    [RequirePermission(PermissionCatalog.LeaveManage)]
    public async Task<IActionResult> AllocateBalance(AllocateLeaveBalanceRequest request, CancellationToken ct) =>
        Ok(ApiResponse<LeaveBalanceDto>.Ok(await services.Leaves.AllocateBalanceAsync(request, ct), "Balance allocated"));

    // ------------------------------------------------------------ requests

    [HttpPost("requests")]
    [RequirePermission(PermissionCatalog.LeaveApply)]
    public async Task<IActionResult> Apply(
        ApplyLeaveRequest request, [FromQuery] Guid? employeeId, CancellationToken ct) =>
        Ok(ApiResponse<LeaveRequestDto>.Ok(await services.Leaves.ApplyAsync(request, employeeId, ct), "Leave applied"));

    [HttpGet("requests/mine")]
    [RequirePermission(PermissionCatalog.LeaveView)]
    public async Task<IActionResult> GetMine(
        [FromQuery] Guid? employeeId, [FromQuery] int? year, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<LeaveRequestDto>>.Ok(
            await services.Leaves.GetMyAsync(employeeId, year, ct)));

    [HttpGet("requests")]
    [RequirePermission(PermissionCatalog.LeaveView)]
    public async Task<IActionResult> GetPaged([FromQuery] LeaveQuery query, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<LeaveRequestDto>>.Ok(await services.Leaves.GetPagedAsync(query, ct)));

    [HttpGet("requests/{id:guid}")]
    [RequirePermission(PermissionCatalog.LeaveView)]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<LeaveRequestDto>.Ok(await services.Leaves.GetAsync(id, ct)));

    [HttpPut("requests/{id:guid}/review")]
    [RequirePermission(PermissionCatalog.LeaveApprove)]
    public async Task<IActionResult> Review(Guid id, ReviewLeaveRequest request, CancellationToken ct) =>
        Ok(ApiResponse<LeaveRequestDto>.Ok(await services.Leaves.ReviewAsync(id, request, ct)));

    [HttpPut("requests/{id:guid}/cancel")]
    [RequirePermission(PermissionCatalog.LeaveApply)]
    public async Task<IActionResult> Cancel(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<LeaveRequestDto>.Ok(await services.Leaves.CancelAsync(id, ct)));
}
