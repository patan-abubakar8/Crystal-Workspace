using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Domain.Common;

namespace CrystalSpace.Application.Interfaces.Services;

public interface IProjectService
{
    Task<PagedResult<ProjectDto>> GetPagedAsync(PageQuery query, CancellationToken ct = default);
    Task<ProjectDto> GetAsync(Guid id, CancellationToken ct = default);
    Task<ProjectDto> CreateAsync(CreateProjectRequest request, CancellationToken ct = default);
    Task<ProjectDto> UpdateAsync(Guid id, UpdateProjectRequest request, CancellationToken ct = default);
    Task<OperationResult> DeleteAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<ProjectTypeOptionDto>> GetProjectTypesAsync(bool activeOnly, CancellationToken ct = default);
    Task<ProjectTypeOptionDto> CreateProjectTypeAsync(CreateProjectTypeOptionRequest request, CancellationToken ct = default);
    Task<ProjectTypeOptionDto> UpdateProjectTypeAsync(Guid id, UpdateProjectTypeOptionRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<ProjectMemberDto>> GetMembersAsync(Guid projectId, CancellationToken ct = default);
    Task<ProjectMemberDto> AddMemberAsync(Guid projectId, AddProjectMemberRequest request, CancellationToken ct = default);
    Task<ProjectMemberDto> UpdateMemberAsync(Guid projectId, Guid memberId, UpdateProjectMemberRequest request, CancellationToken ct = default);
    Task<OperationResult> RemoveMemberAsync(Guid projectId, Guid memberId, CancellationToken ct = default);

    Task<PagedResult<TaskDto>> GetTasksAsync(Guid? projectId, PageQuery query, CancellationToken ct = default);
    Task<TaskDto> GetTaskAsync(Guid id, CancellationToken ct = default);
    Task<TaskDto> CreateTaskAsync(Guid projectId, CreateTaskRequest request, CancellationToken ct = default);
    Task<TaskDto> UpdateTaskAsync(Guid id, UpdateTaskRequest request, CancellationToken ct = default);
    Task<TaskDto> UpdateTaskStatusAsync(Guid id, UpdateTaskStatusRequest request, CancellationToken ct = default);
    Task<OperationResult> DeleteTaskAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<TimeLogDto>> GetTimeLogsAsync(Guid projectId, CancellationToken ct = default);
    Task<TimeLogDto> AddTimeLogAsync(Guid projectId, CreateTimeLogRequest request, Guid? employeeId, CancellationToken ct = default);

    Task<IReadOnlyList<BudgetAdjustmentDto>> GetBudgetAdjustmentsAsync(Guid projectId, CancellationToken ct = default);
    Task<BudgetAdjustmentDto> CreateBudgetAdjustmentAsync(Guid projectId, CreateBudgetAdjustmentRequest request, CancellationToken ct = default);
    Task<BudgetAdjustmentDto> ReviewBudgetAdjustmentAsync(Guid id, ReviewBudgetAdjustmentRequest request, CancellationToken ct = default);

    Task<ProjectBoardDto> GetBoardAsync(Guid projectId, CancellationToken ct = default);

    Task<IReadOnlyList<ProjectMilestoneDto>> GetMilestonesAsync(Guid projectId, CancellationToken ct = default);
    Task<ProjectMilestoneDto> CreateMilestoneAsync(Guid projectId, CreateProjectMilestoneRequest request, CancellationToken ct = default);
    Task<ProjectMilestoneDto> CompleteMilestoneAsync(Guid milestoneId, CancellationToken ct = default);

    Task<IReadOnlyList<ProjectUpdateDto>> GetUpdatesAsync(Guid projectId, CancellationToken ct = default);
    Task<ProjectUpdateDto> CreateUpdateAsync(Guid projectId, CreateProjectUpdateRequest request, CancellationToken ct = default);
    Task<ProjectUpdateDto> PublishUpdateAsync(Guid updateId, CancellationToken ct = default);

    Task<IReadOnlyList<ClientRequirementDto>> GetRequirementsAsync(Guid projectId, CancellationToken ct = default);
    Task<ClientRequirementDto> CreateRequirementAsync(Guid projectId, CreateClientRequirementRequest request, CancellationToken ct = default);
    Task<ClientRequirementDto> EstimateRequirementAsync(Guid requirementId, EstimateClientRequirementRequest request, CancellationToken ct = default);
    Task<ClientRequirementDto> ReviewRequirementAsync(Guid requirementId, ReviewClientRequirementRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<ClientFeedbackDto>> GetFeedbackAsync(Guid projectId, CancellationToken ct = default);
    Task<ClientFeedbackDto> CreateFeedbackAsync(Guid projectId, CreateClientFeedbackRequest request, CancellationToken ct = default);
    Task<ClientFeedbackDto> ReplyFeedbackAsync(Guid feedbackId, ReplyClientFeedbackRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<ProjectDocumentDto>> GetDocumentsAsync(Guid projectId, CancellationToken ct = default);
    Task<ProjectDocumentDto> CreateDocumentAsync(Guid projectId, CreateProjectDocumentRequest request, CancellationToken ct = default);

    Task<TimeLogDto> ReviewTimeLogAsync(Guid timeLogId, ReviewTimeLogRequest request, bool clientReview, CancellationToken ct = default);
    Task<ProjectSummaryDto> GetSummaryAsync(Guid projectId, CancellationToken ct = default);
}
