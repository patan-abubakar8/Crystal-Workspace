using CrystalSpace.Api.Filters;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrystalSpace.Api.Controllers;

/// <summary>
/// Teams are the working groups inside a department. Membership is expressed through
/// <c>EmployeeAssignment</c> rows so roles and history survive, while
/// <c>Employee.TeamId</c> stays the canonical primary team.
/// </summary>
[ApiController]
[Authorize]
[Route("api/v1/teams")]
public sealed class TeamsController(IUnitOfService services) : ControllerBase
{
    [HttpGet]
    [RequirePermission(PermissionCatalog.DepartmentsView)]
    public async Task<IActionResult> GetPaged([FromQuery] TeamQuery query, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<TeamListItemDto>>.Ok(
            await services.Teams.GetPagedAsync(query, ct)));

    [HttpGet("{id:guid}")]
    [RequirePermission(PermissionCatalog.DepartmentsView)]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<TeamDetailDto>.Ok(await services.Teams.GetAsync(id, ct)));

    [HttpGet("{id:guid}/members")]
    [RequirePermission(PermissionCatalog.DepartmentsView)]
    public async Task<IActionResult> GetMembers(
        Guid id, [FromQuery] bool includeFormer, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<TeamMemberDto>>.Ok(
            await services.Teams.GetMembersAsync(id, includeFormer, ct)));

    [HttpPost]
    [RequirePermission(PermissionCatalog.DepartmentsManage)]
    public async Task<IActionResult> Create(CreateTeamRequest request, CancellationToken ct) =>
        Ok(ApiResponse<TeamDetailDto>.Ok(
            await services.Teams.CreateAsync(request, ct), "Team created"));

    [HttpPut("{id:guid}")]
    [RequirePermission(PermissionCatalog.DepartmentsManage)]
    public async Task<IActionResult> Update(Guid id, UpdateTeamRequest request, CancellationToken ct) =>
        Ok(ApiResponse<TeamDetailDto>.Ok(
            await services.Teams.UpdateAsync(id, request, ct), "Team updated"));

    [HttpPatch("{id:guid}/status")]
    [RequirePermission(PermissionCatalog.DepartmentsManage)]
    public async Task<IActionResult> ChangeStatus(
        Guid id, ChangeTeamStatusRequest request, CancellationToken ct) =>
        Ok(ApiResponse<TeamDetailDto>.Ok(await services.Teams.ChangeStatusAsync(id, request, ct)));

    [HttpPatch("{id:guid}/leadership")]
    [RequirePermission(PermissionCatalog.DepartmentsManage)]
    public async Task<IActionResult> AssignLeadership(
        Guid id, AssignTeamLeadershipRequest request, CancellationToken ct) =>
        Ok(ApiResponse<TeamDetailDto>.Ok(
            await services.Teams.AssignLeadershipAsync(id, request, ct), "Team leadership updated"));

    [HttpPost("{id:guid}/archive")]
    [RequirePermission(PermissionCatalog.DepartmentsArchive)]
    public async Task<IActionResult> Archive(Guid id, ArchiveTeamRequest request, CancellationToken ct) =>
        Ok(ApiResponse<TeamDetailDto>.Ok(
            await services.Teams.ArchiveAsync(id, request, ct), "Team archived"));

    [HttpPost("{id:guid}/restore")]
    [RequirePermission(PermissionCatalog.DepartmentsArchive)]
    public async Task<IActionResult> Restore(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<TeamDetailDto>.Ok(await services.Teams.RestoreAsync(id, ct), "Team restored"));

    [HttpPost("{id:guid}/members")]
    [RequirePermission(PermissionCatalog.DepartmentsManage)]
    public async Task<IActionResult> AddMembers(
        Guid id, AddTeamMembersRequest request, CancellationToken ct) =>
        Ok(ApiResponse<TeamMemberResultDto>.Ok(
            await services.Teams.AddMembersAsync(id, request, ct), "Team members added"));

    [HttpDelete("{id:guid}/members/{employeeId:guid}")]
    [RequirePermission(PermissionCatalog.DepartmentsManage)]
    public async Task<IActionResult> RemoveMember(Guid id, Guid employeeId, CancellationToken ct) =>
        Ok(ApiResponse<TeamMemberResultDto>.Ok(
            await services.Teams.RemoveMemberAsync(id, employeeId, ct), "Member removed"));
}
