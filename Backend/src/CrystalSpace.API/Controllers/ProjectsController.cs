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

    [HttpGet("types")]
    [RequirePermission(PermissionCatalog.ProjectsView)]
    public async Task<IActionResult> GetProjectTypes([FromQuery] bool activeOnly, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<ProjectTypeOptionDto>>.Ok(
            await services.Projects.GetProjectTypesAsync(activeOnly, ct)));

    [HttpPost("types")]
    [RequirePermission(PermissionCatalog.ProjectsManage)]
    public async Task<IActionResult> CreateProjectType(CreateProjectTypeOptionRequest request, CancellationToken ct) =>
        Ok(ApiResponse<ProjectTypeOptionDto>.Ok(
            await services.Projects.CreateProjectTypeAsync(request, ct), "Project type created"));

    [HttpPut("types/{id:guid}")]
    [RequirePermission(PermissionCatalog.ProjectsManage)]
    public async Task<IActionResult> UpdateProjectType(
        Guid id, UpdateProjectTypeOptionRequest request, CancellationToken ct) =>
        Ok(ApiResponse<ProjectTypeOptionDto>.Ok(
            await services.Projects.UpdateProjectTypeAsync(id, request, ct), "Project type updated"));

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

    [HttpGet("{projectId:guid}/summary")]
    [RequirePermission(PermissionCatalog.ProjectsView)]
    public async Task<IActionResult> GetSummary(Guid projectId, CancellationToken ct) =>
        Ok(ApiResponse<ProjectSummaryDto>.Ok(await services.Projects.GetSummaryAsync(projectId, ct)));

    [HttpPut("time-logs/{id:guid}/internal-review")]
    [RequirePermission(PermissionCatalog.ProjectsManage)]
    public async Task<IActionResult> ReviewTimeLogInternal(Guid id, ReviewTimeLogRequest request, CancellationToken ct) =>
        Ok(ApiResponse<TimeLogDto>.Ok(await services.Projects.ReviewTimeLogAsync(id, request, false, ct)));

    [HttpPut("time-logs/{id:guid}/client-review")]
    [RequirePermission(PermissionCatalog.ProjectsManage)]
    public async Task<IActionResult> ReviewTimeLogClient(Guid id, ReviewTimeLogRequest request, CancellationToken ct) =>
        Ok(ApiResponse<TimeLogDto>.Ok(await services.Projects.ReviewTimeLogAsync(id, request, true, ct)));

    [HttpGet("{projectId:guid}/milestones")]
    [RequirePermission(PermissionCatalog.ProjectsView)]
    public async Task<IActionResult> GetMilestones(Guid projectId, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<ProjectMilestoneDto>>.Ok(await services.Projects.GetMilestonesAsync(projectId, ct)));

    [HttpPost("{projectId:guid}/milestones")]
    [RequirePermission(PermissionCatalog.ProjectsManage)]
    public async Task<IActionResult> CreateMilestone(Guid projectId, CreateProjectMilestoneRequest request, CancellationToken ct) =>
        Ok(ApiResponse<ProjectMilestoneDto>.Ok(await services.Projects.CreateMilestoneAsync(projectId, request, ct)));

    [HttpPut("milestones/{id:guid}/complete")]
    [RequirePermission(PermissionCatalog.ProjectsManage)]
    public async Task<IActionResult> CompleteMilestone(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<ProjectMilestoneDto>.Ok(await services.Projects.CompleteMilestoneAsync(id, ct)));

    [HttpGet("{projectId:guid}/updates")]
    [RequirePermission(PermissionCatalog.ProjectsView)]
    public async Task<IActionResult> GetUpdates(Guid projectId, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<ProjectUpdateDto>>.Ok(await services.Projects.GetUpdatesAsync(projectId, ct)));

    [HttpPost("{projectId:guid}/updates")]
    [RequirePermission(PermissionCatalog.ProjectsManage)]
    public async Task<IActionResult> CreateUpdate(Guid projectId, CreateProjectUpdateRequest request, CancellationToken ct) =>
        Ok(ApiResponse<ProjectUpdateDto>.Ok(await services.Projects.CreateUpdateAsync(projectId, request, ct)));

    [HttpPut("updates/{id:guid}/publish")]
    [RequirePermission(PermissionCatalog.ProjectsManage)]
    public async Task<IActionResult> PublishUpdate(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<ProjectUpdateDto>.Ok(await services.Projects.PublishUpdateAsync(id, ct)));

    [HttpGet("{projectId:guid}/requirements")]
    [RequirePermission(PermissionCatalog.ProjectsView)]
    public async Task<IActionResult> GetRequirements(Guid projectId, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<ClientRequirementDto>>.Ok(await services.Projects.GetRequirementsAsync(projectId, ct)));

    [HttpPost("{projectId:guid}/requirements")]
    [RequirePermission(PermissionCatalog.ProjectsManage)]
    public async Task<IActionResult> CreateRequirement(Guid projectId, CreateClientRequirementRequest request, CancellationToken ct) =>
        Ok(ApiResponse<ClientRequirementDto>.Ok(await services.Projects.CreateRequirementAsync(projectId, request, ct)));

    [HttpPut("requirements/{id:guid}/estimate")]
    [RequirePermission(PermissionCatalog.ProjectsManage)]
    public async Task<IActionResult> EstimateRequirement(Guid id, EstimateClientRequirementRequest request, CancellationToken ct) =>
        Ok(ApiResponse<ClientRequirementDto>.Ok(await services.Projects.EstimateRequirementAsync(id, request, ct)));

    [HttpPut("requirements/{id:guid}/review")]
    [RequirePermission(PermissionCatalog.ProjectsManage)]
    public async Task<IActionResult> ReviewRequirement(Guid id, ReviewClientRequirementRequest request, CancellationToken ct) =>
        Ok(ApiResponse<ClientRequirementDto>.Ok(await services.Projects.ReviewRequirementAsync(id, request, ct)));

    [HttpGet("{projectId:guid}/feedback")]
    [RequirePermission(PermissionCatalog.ProjectsView)]
    public async Task<IActionResult> GetFeedback(Guid projectId, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<ClientFeedbackDto>>.Ok(await services.Projects.GetFeedbackAsync(projectId, ct)));

    [HttpPost("{projectId:guid}/feedback")]
    [RequirePermission(PermissionCatalog.ProjectsManage)]
    public async Task<IActionResult> CreateFeedback(Guid projectId, CreateClientFeedbackRequest request, CancellationToken ct) =>
        Ok(ApiResponse<ClientFeedbackDto>.Ok(await services.Projects.CreateFeedbackAsync(projectId, request, ct)));

    [HttpPut("feedback/{id:guid}/reply")]
    [RequirePermission(PermissionCatalog.ProjectsManage)]
    public async Task<IActionResult> ReplyFeedback(Guid id, ReplyClientFeedbackRequest request, CancellationToken ct) =>
        Ok(ApiResponse<ClientFeedbackDto>.Ok(await services.Projects.ReplyFeedbackAsync(id, request, ct)));

    [HttpGet("{projectId:guid}/documents")]
    [RequirePermission(PermissionCatalog.ProjectsView)]
    public async Task<IActionResult> GetDocuments(Guid projectId, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<ProjectDocumentDto>>.Ok(await services.Projects.GetDocumentsAsync(projectId, ct)));

    [HttpPost("{projectId:guid}/documents")]
    [RequirePermission(PermissionCatalog.ProjectsManage)]
    public async Task<IActionResult> CreateDocument(Guid projectId, CreateProjectDocumentRequest request, CancellationToken ct) =>
        Ok(ApiResponse<ProjectDocumentDto>.Ok(await services.Projects.CreateDocumentAsync(projectId, request, ct)));
}
