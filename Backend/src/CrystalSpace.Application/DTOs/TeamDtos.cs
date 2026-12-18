using CrystalSpace.Application.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Application.DTOs;

// ---------------------------------------------------------------- reads

public sealed record TeamMemberDto(
    Guid AssignmentId, Guid EmployeeId, string FullName, string EmployeeCode,
    string? DesignationTitle, string Role, bool IsPrimary, string Status,
    DateTime JoinedAt, DateTime? EndedAt, bool IsActive);

public sealed record TeamListItemDto(
    Guid Id, string Name, string Code, Guid? DepartmentId, string? DepartmentName,
    Guid? LeaderEmployeeId, string? LeaderName, string? AssistantLeaderName,
    string Status, string? Category, string? Location, string? WorkMode,
    int MemberCount, bool IsArchived, DateTime CreatedAt, DateTime? UpdatedAt);

public sealed record TeamDetailDto(
    Guid Id, string Name, string Code, string? Description,
    Guid? DepartmentId, string? DepartmentName, Guid? DepartmentHeadEmployeeId, string? DepartmentHeadName,
    Guid? LeaderEmployeeId, string? LeaderName,
    Guid? AssistantLeaderEmployeeId, string? AssistantLeaderName,
    string Status, string? Category, string? Location, string? WorkMode,
    int MemberCount, int FormerMemberCount, bool IsArchived, DateTime? ArchivedAt, string? ArchiveReason,
    DateTime CreatedAt, DateTime? UpdatedAt,
    IReadOnlyList<TeamMemberDto> Members);

// ---------------------------------------------------------------- commands

public sealed record CreateTeamRequest(
    string? Name, string? Code, string? Description,
    Guid? DepartmentId, Guid? LeaderEmployeeId, Guid? AssistantLeaderEmployeeId,
    TeamStatus? Status, string? Category, string? Location, string? WorkMode);

public sealed record UpdateTeamRequest(
    string? Name, string? Code, string? Description,
    Guid? DepartmentId, Guid? LeaderEmployeeId, Guid? AssistantLeaderEmployeeId,
    TeamStatus? Status, string? Category, string? Location, string? WorkMode);

public sealed record ChangeTeamStatusRequest(TeamStatus Status, string? Reason);

public sealed record ArchiveTeamRequest(string? Reason);

public sealed record AssignTeamLeadershipRequest(Guid? LeaderEmployeeId, Guid? AssistantLeaderEmployeeId);

public sealed record AddTeamMembersRequest(
    IReadOnlyList<Guid> EmployeeIds, string? Role, bool? IsPrimary, DateOnly? StartDate);

public sealed record TeamMemberResultDto(int Added, int Skipped, IReadOnlyList<string> Messages);

// ---------------------------------------------------------------- query

public sealed class TeamQuery : PageQuery
{
    public Guid? DepartmentId { get; set; }
    public TeamStatus? Status { get; set; }
    public Guid? LeaderEmployeeId { get; set; }
    public bool IncludeArchived { get; set; }
    public bool? ArchivedOnly { get; set; }
    public bool? WithoutLeader { get; set; }
}
