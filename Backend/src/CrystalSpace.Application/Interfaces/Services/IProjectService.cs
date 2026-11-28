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
}
