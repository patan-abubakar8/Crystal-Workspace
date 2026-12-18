using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;

namespace CrystalSpace.Application.Interfaces.Services;

public interface ITeamService
{
    Task<PagedResult<TeamListItemDto>> GetPagedAsync(TeamQuery query, CancellationToken ct = default);
    Task<TeamDetailDto> GetAsync(Guid id, CancellationToken ct = default);

    Task<TeamDetailDto> CreateAsync(CreateTeamRequest request, CancellationToken ct = default);
    Task<TeamDetailDto> UpdateAsync(Guid id, UpdateTeamRequest request, CancellationToken ct = default);
    Task<TeamDetailDto> ChangeStatusAsync(
        Guid id, ChangeTeamStatusRequest request, CancellationToken ct = default);
    Task<TeamDetailDto> ArchiveAsync(Guid id, ArchiveTeamRequest request, CancellationToken ct = default);
    Task<TeamDetailDto> RestoreAsync(Guid id, CancellationToken ct = default);
    Task<TeamDetailDto> AssignLeadershipAsync(
        Guid id, AssignTeamLeadershipRequest request, CancellationToken ct = default);

    Task<IReadOnlyList<TeamMemberDto>> GetMembersAsync(
        Guid id, bool includeFormer, CancellationToken ct = default);
    Task<TeamMemberResultDto> AddMembersAsync(
        Guid id, AddTeamMembersRequest request, CancellationToken ct = default);
    Task<TeamMemberResultDto> RemoveMemberAsync(
        Guid id, Guid employeeId, CancellationToken ct = default);
}
