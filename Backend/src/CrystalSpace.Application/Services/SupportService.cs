using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces;
using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Application.Interfaces.Services;
using CrystalSpace.Application.Mappings;
using CrystalSpace.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CrystalSpace.Application.Services;

public sealed class SupportService(
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IDateTimeProvider clock) : ISupportService
{
    public async Task<PagedResult<SupportTicketDto>> GetPagedAsync(PageQuery query, CancellationToken ct = default)
    {
        var tickets = unitOfWork.Platform.SupportTickets.Query();

        if (currentUser.TenantId is { } tenantId && !currentUser.IsPlatformAdmin)
            tickets = tickets.Where(t => t.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            tickets = tickets.Where(t =>
                t.Subject.ToLower().Contains(term) ||
                t.CreatedByEmail.ToLower().Contains(term));
        }

        var paged = await tickets
            .OrderByDescending(t => t.CreatedAt)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        return paged.Map(t => t.ToDto());
    }

    public async Task<TicketDetailDto> GetAsync(Guid id, CancellationToken ct = default)
    {
        var ticket = await unitOfWork.Platform.SupportTickets.FindAsync(id, ct)
            ?? throw new NotFoundException("Ticket not found");

        EnsureVisible(ticket);

        var messages = await unitOfWork.Platform.TicketMessages.Query()
            .Where(m => m.TicketId == id)
            .OrderBy(m => m.CreatedAt)
            .ToListAsync(ct);

        if (!currentUser.IsPlatformAdmin)
            messages = messages.Where(m => !m.IsInternal).ToList();

        return new TicketDetailDto(ticket.ToDto(), messages.Select(m => m.ToDto()).ToList());
    }

    public async Task<SupportTicketDto> CreateAsync(CreateTicketRequest request, CancellationToken ct = default)
    {
        var ticket = new SupportTicket
        {
            TenantId = currentUser.TenantId,
            Subject = request.Subject.Trim(),
            Description = request.Description.Trim(),
            Priority = request.Priority,
            Status = TicketStatus.Open,
            CreatedByEmail = currentUser.Email ?? "unknown"
        };

        await unitOfWork.Platform.SupportTickets.AddAsync(ticket, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return ticket.ToDto();
    }

    public async Task<TicketDetailDto> AddMessageAsync(Guid id, AddTicketMessageRequest request, CancellationToken ct = default)
    {
        var ticket = await unitOfWork.Platform.SupportTickets.FindAsync(id, ct)
            ?? throw new NotFoundException("Ticket not found");

        EnsureVisible(ticket);

        await unitOfWork.Platform.TicketMessages.AddAsync(new TicketMessage
        {
            TicketId = id,
            AuthorEmail = currentUser.Email ?? "unknown",
            Body = request.Body.Trim(),
            IsInternal = request.IsInternal && currentUser.IsPlatformAdmin
        }, ct);

        ticket.Status = TicketStatus.InProgress;
        ticket.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await GetAsync(id, ct);
    }

    public async Task<SupportTicketDto> UpdateAsync(Guid id, UpdateTicketRequest request, CancellationToken ct = default)
    {
        var ticket = await unitOfWork.Platform.SupportTickets.FindAsync(id, ct)
            ?? throw new NotFoundException("Ticket not found");

        EnsureVisible(ticket);

        if (request.Status is { } status)
        {
            ticket.Status = status;
            ticket.ResolvedAt = status is TicketStatus.Resolved or TicketStatus.Closed
                ? clock.UtcNow
                : null;
        }

        if (request.Priority is { } priority)
            ticket.Priority = priority;

        if (request.AssignedTo is not null)
            ticket.AssignedTo = request.AssignedTo;

        ticket.UpdatedAt = clock.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);

        return ticket.ToDto();
    }

    private void EnsureVisible(SupportTicket ticket)
    {
        if (currentUser.IsPlatformAdmin)
            return;

        if (currentUser.TenantId is null || ticket.TenantId != currentUser.TenantId)
            throw new ForbiddenException("You cannot access this ticket");
    }
}
