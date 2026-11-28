using CrystalSpace.Api.Filters;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrystalSpace.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/projects")]
public sealed class ProjectsController(IUnitOfService services) : ControllerBase
{
    // ------------------------------------------------------------ projects

    [HttpGet]
    [RequirePermission(PermissionCatalog.ProjectsView)]
    public async Task<IActionResult> GetPaged([FromQuery] PageQuery query, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<ProjectDto>>.Ok(await services.Projects.GetPagedAsync(query, ct)));

    [HttpGet("{id:guid}")]
    [RequirePermission(PermissionCatalog.ProjectsView)]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<ProjectDto>.Ok(await services.Projects.GetAsync(id, ct)));

    [HttpPost]
    [RequirePermission(PermissionCatalog.ProjectsManage)]
    public async Task<IActionResult> Create(CreateProjectRequest request, CancellationToken ct) =>
        Ok(ApiResponse<ProjectDto>.Ok(await services.Projects.CreateAsync(request, ct), "Project created"));

    [HttpPut("{id:guid}")]
    [RequirePermission(PermissionCatalog.ProjectsManage)]
    public async Task<IActionResult> Update(Guid id, UpdateProjectRequest request, CancellationToken ct) =>
        Ok(ApiResponse<ProjectDto>.Ok(await services.Projects.UpdateAsync(id, request, ct), "Project updated"));

    [HttpDelete("{id:guid}")]
    [RequirePermission(PermissionCatalog.ProjectsManage)]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Projects.DeleteAsync(id, ct)));

    [HttpGet("{projectId:guid}/board")]
    [RequirePermission(PermissionCatalog.ProjectsView)]
    public async Task<IActionResult> GetBoard(Guid projectId, CancellationToken ct) =>
        Ok(ApiResponse<ProjectBoardDto>.Ok(await services.Projects.GetBoardAsync(projectId, ct)));

    // ------------------------------------------------------------ members

    [HttpGet("{projectId:guid}/members")]
    [RequirePermission(PermissionCatalog.ProjectsView)]
    public async Task<IActionResult> GetMembers(Guid projectId, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<ProjectMemberDto>>.Ok(await services.Projects.GetMembersAsync(projectId, ct)));

    [HttpPost("{projectId:guid}/members")]
    [RequirePermission(PermissionCatalog.ProjectsManage)]
    public async Task<IActionResult> AddMember(Guid projectId, AddProjectMemberRequest request, CancellationToken ct) =>
        Ok(ApiResponse<ProjectMemberDto>.Ok(
            await services.Projects.AddMemberAsync(projectId, request, ct), "Member added"));

    [HttpPut("{projectId:guid}/members/{memberId:guid}")]
    [RequirePermission(PermissionCatalog.ProjectsManage)]
    public async Task<IActionResult> UpdateMember(
        Guid projectId, Guid memberId, UpdateProjectMemberRequest request, CancellationToken ct) =>
        Ok(ApiResponse<ProjectMemberDto>.Ok(
            await services.Projects.UpdateMemberAsync(projectId, memberId, request, ct)));

    [HttpDelete("{projectId:guid}/members/{memberId:guid}")]
    [RequirePermission(PermissionCatalog.ProjectsManage)]
    public async Task<IActionResult> RemoveMember(Guid projectId, Guid memberId, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Projects.RemoveMemberAsync(projectId, memberId, ct)));

    // ------------------------------------------------------------ tasks

    [HttpGet("tasks")]
    [RequirePermission(PermissionCatalog.ProjectsView)]
    public async Task<IActionResult> GetTasks(
        [FromQuery] Guid? projectId, [FromQuery] PageQuery query, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<TaskDto>>.Ok(await services.Projects.GetTasksAsync(projectId, query, ct)));

    [HttpGet("tasks/{id:guid}")]
    [RequirePermission(PermissionCatalog.ProjectsView)]
    public async Task<IActionResult> GetTask(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<TaskDto>.Ok(await services.Projects.GetTaskAsync(id, ct)));

    [HttpPost("{projectId:guid}/tasks")]
    [RequirePermission(PermissionCatalog.ProjectsManage)]
    public async Task<IActionResult> CreateTask(Guid projectId, CreateTaskRequest request, CancellationToken ct) =>
        Ok(ApiResponse<TaskDto>.Ok(await services.Projects.CreateTaskAsync(projectId, request, ct), "Task created"));

    [HttpPut("tasks/{id:guid}")]
    [RequirePermission(PermissionCatalog.ProjectsManage)]
    public async Task<IActionResult> UpdateTask(Guid id, UpdateTaskRequest request, CancellationToken ct) =>
        Ok(ApiResponse<TaskDto>.Ok(await services.Projects.UpdateTaskAsync(id, request, ct), "Task updated"));

    [HttpPatch("tasks/{id:guid}/status")]
    [RequirePermission(PermissionCatalog.ProjectsManage)]
    public async Task<IActionResult> UpdateTaskStatus(Guid id, UpdateTaskStatusRequest request, CancellationToken ct) =>
        Ok(ApiResponse<TaskDto>.Ok(await services.Projects.UpdateTaskStatusAsync(id, request, ct)));

    [HttpDelete("tasks/{id:guid}")]
    [RequirePermission(PermissionCatalog.ProjectsManage)]
    public async Task<IActionResult> DeleteTask(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Projects.DeleteTaskAsync(id, ct)));

    // ------------------------------------------------------------ time logs

    [HttpGet("{projectId:guid}/time-logs")]
    [RequirePermission(PermissionCatalog.ProjectsView)]
    public async Task<IActionResult> GetTimeLogs(Guid projectId, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<TimeLogDto>>.Ok(await services.Projects.GetTimeLogsAsync(projectId, ct)));

    [HttpPost("{projectId:guid}/time-logs")]
    [RequirePermission(PermissionCatalog.ProjectsView)]
    public async Task<IActionResult> AddTimeLog(
        Guid projectId, CreateTimeLogRequest request, [FromQuery] Guid? employeeId, CancellationToken ct) =>
        Ok(ApiResponse<TimeLogDto>.Ok(
            await services.Projects.AddTimeLogAsync(projectId, request, employeeId, ct), "Time logged"));

    // ------------------------------------------------------------ budget adjustments

    [HttpGet("{projectId:guid}/budget-adjustments")]
    [RequirePermission(PermissionCatalog.ProjectsView)]
    public async Task<IActionResult> GetBudgetAdjustments(Guid projectId, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<BudgetAdjustmentDto>>.Ok(
            await services.Projects.GetBudgetAdjustmentsAsync(projectId, ct)));

    [HttpPost("{projectId:guid}/budget-adjustments")]
    [RequirePermission(PermissionCatalog.ProjectsView)]
    public async Task<IActionResult> CreateBudgetAdjustment(
        Guid projectId, CreateBudgetAdjustmentRequest request, CancellationToken ct) =>
        Ok(ApiResponse<BudgetAdjustmentDto>.Ok(
            await services.Projects.CreateBudgetAdjustmentAsync(projectId, request, ct), "Adjustment requested"));

    [HttpPut("budget-adjustments/{id:guid}/review")]
    [RequirePermission(PermissionCatalog.ProjectsManage)]
    public async Task<IActionResult> ReviewBudgetAdjustment(
        Guid id, ReviewBudgetAdjustmentRequest request, CancellationToken ct) =>
        Ok(ApiResponse<BudgetAdjustmentDto>.Ok(
            await services.Projects.ReviewBudgetAdjustmentAsync(id, request, ct)));
}
