using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Domain.Common;

namespace CrystalSpace.Application.Interfaces.Services;

public interface ISupportService
{
    Task<PagedResult<SupportTicketDto>> GetPagedAsync(PageQuery query, CancellationToken ct = default);
    Task<TicketDetailDto> GetAsync(Guid id, CancellationToken ct = default);
    Task<SupportTicketDto> CreateAsync(CreateTicketRequest request, CancellationToken ct = default);
    Task<TicketDetailDto> AddMessageAsync(Guid id, AddTicketMessageRequest request, CancellationToken ct = default);
    Task<SupportTicketDto> UpdateAsync(Guid id, UpdateTicketRequest request, CancellationToken ct = default);
}
