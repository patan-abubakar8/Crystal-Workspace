using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;

namespace CrystalSpace.Application.Interfaces.Services;

public interface IEmployeeChecklistService
{
    Task<IReadOnlyList<EmployeeChecklistDto>> GetAsync(Guid employeeId, CancellationToken ct = default);
    Task<EmployeeChecklistDto> StartAsync(Guid employeeId, StartEmployeeChecklistRequest request, CancellationToken ct = default);
    Task<EmployeeChecklistDto> UpdateTaskAsync(Guid checklistId, Guid taskId, UpdateChecklistTaskRequest request, CancellationToken ct = default);
    Task<EmployeeChecklistDto> AddTaskAsync(Guid checklistId, AddChecklistTaskRequest request, CancellationToken ct = default);
    Task<EmployeeChecklistDto> RemoveTaskAsync(Guid checklistId, Guid taskId, CancellationToken ct = default);
    Task<OperationResult> DeleteAsync(Guid checklistId, CancellationToken ct = default);
}
