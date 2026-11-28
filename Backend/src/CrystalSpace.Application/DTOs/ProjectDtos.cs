using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Domain.Common;
using FluentValidation;

namespace CrystalSpace.Application.DTOs;



public sealed record AddProjectMemberRequest(
    Guid EmployeeId, string Role, double AllocatedHours, DateOnly? StartDate, DateOnly? EndDate);



public sealed record BudgetAdjustmentDto(
    Guid Id, Guid ProjectId, string Title, string? Description, Guid RequestedByEmployeeId,
    string RequesterName, double HoursDelta, decimal AmountDelta, string Status,
    DateTime? ApprovedAt, string? Comments);



public sealed record CreateBudgetAdjustmentRequest(string Title, string? Description, double HoursDelta, decimal AmountDelta);



public sealed record CreateProjectRequest(
    string Name, string Code, string? ClientName, Guid? CustomerId, string? Description,
    Priority Priority, string ProjectType, DateOnly StartDate, DateOnly? EndDate,
    double BudgetedHours, double BillableHoursBudget, decimal? BudgetAmount, decimal? HourlyRate,
    Guid? ManagerEmployeeId, Guid? DepartmentId);



public sealed record CreateTaskRequest(
    Guid? ParentTaskId, string Title, string? Description, TaskItemStatus Status, Priority Priority,
    double EstimatedHours, Guid? AssignedToEmployeeId, DateOnly? DueDate);



public sealed record CreateTimeLogRequest(Guid? TaskId, DateOnly Date, double Hours, bool Billable, string? Description);



public sealed record ProjectBoardDto(Guid ProjectId, string ProjectName, IReadOnlyList<TaskColumnDto> Columns);



public sealed record ProjectDto(
    Guid Id, string Name, string Code, string? ClientName, Guid? CustomerId, string? Description,
    string Priority, string ProjectType, DateOnly StartDate, DateOnly? EndDate, string Status,
    double BudgetedHours, double BillableHoursBudget, decimal? BudgetAmount, decimal? HourlyRate,
    Guid? ManagerEmployeeId, string? ManagerName, int MemberCount, int TaskCount, int CompletedTaskCount);



public sealed record ProjectMemberDto(
    Guid Id, Guid ProjectId, Guid EmployeeId, string EmployeeName, string EmployeeCode,
    string Role, double AllocatedHours, DateOnly StartDate, DateOnly? EndDate);



public sealed record ReviewBudgetAdjustmentRequest(string Decision, string? Comments);



public sealed record TaskColumnDto(string Status, IReadOnlyList<TaskDto> Tasks);



public sealed record TaskDto(
    Guid Id, Guid ProjectId, string ProjectName, Guid? ParentTaskId, string Title, string? Description,
    string Status, string Priority, double EstimatedHours, double ActualHours,
    Guid? AssignedToEmployeeId, string? AssigneeName, DateOnly? DueDate, DateTime? CompletedAt);



public sealed record TimeLogDto(
    Guid Id, Guid ProjectId, Guid? TaskId, Guid EmployeeId, string EmployeeName,
    DateOnly Date, double Hours, bool Billable, string? Description);



public sealed record UpdateProjectMemberRequest(string? Role, double? AllocatedHours, DateOnly? EndDate);



public sealed record UpdateProjectRequest(
    string Name, string? ClientName, Guid? CustomerId, string? Description, Priority Priority,
    string ProjectType, DateOnly StartDate, DateOnly? EndDate, ProjectStatus Status,
    double BudgetedHours, double BillableHoursBudget, decimal? BudgetAmount, decimal? HourlyRate,
    Guid? ManagerEmployeeId, Guid? DepartmentId);



public sealed record UpdateTaskRequest(
    string Title, string? Description, Priority Priority, double EstimatedHours,
    double ActualHours, Guid? AssignedToEmployeeId, DateOnly? DueDate);



public sealed record UpdateTaskStatusRequest(TaskItemStatus Status);
