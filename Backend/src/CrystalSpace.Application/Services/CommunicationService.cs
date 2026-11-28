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

public sealed class CommunicationService(
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IDateTimeProvider clock) : ICommunicationService
{
    // ------------------------------------------------------------ customers

    public async Task<PagedResult<CustomerDto>> GetCustomersAsync(PageQuery query, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var customers = unitOfWork.Communication.Customers.Query()
            .Where(c => c.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            customers = customers.Where(c =>
                c.Name.ToLower().Contains(term) ||
                c.Email.ToLower().Contains(term) ||
                (c.Company ?? string.Empty).ToLower().Contains(term));
        }

        var paged = await customers
            .OrderBy(c => c.Name)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        var counts = await ProjectCountsAsync(tenantId, paged.Items.Select(c => c.Id), ct);
        return paged.Map(c => c.ToDto(counts.GetValueOrDefault(c.Id)));
    }

    public async Task<CustomerDto> GetCustomerAsync(Guid id, CancellationToken ct = default)
    {
        var customer = await FindCustomerAsync(id, ct);
        var counts = await ProjectCountsAsync(customer.TenantId, [id], ct);

        return customer.ToDto(counts.GetValueOrDefault(id));
    }

    public async Task<CustomerDto> CreateCustomerAsync(CreateCustomerRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var email = request.Email.Trim().ToLowerInvariant();

        if (await unitOfWork.Communication.Customers.ExistsAsync(
                c => c.TenantId == tenantId && c.Email.ToLower() == email, ct))
            throw new ConflictException("A customer with this email already exists");

        var customer = new Customer
        {
            TenantId = tenantId,
            Name = request.Name.Trim(),
            ContactName = request.ContactName,
            Email = email,
            Phone = request.Phone,
            Company = request.Company,
            Address = request.Address,
            TaxId = request.TaxId,
            Notes = request.Notes,
            IsActive = true
        };

        await unitOfWork.Communication.Customers.AddAsync(customer, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return customer.ToDto(0);
    }

    public async Task<CustomerDto> UpdateCustomerAsync(Guid id, UpdateCustomerRequest request, CancellationToken ct = default)
    {
        var customer = await FindCustomerAsync(id, ct, tracked: true);
        var email = request.Email.Trim().ToLowerInvariant();

        if (await unitOfWork.Communication.Customers.ExistsAsync(
                c => c.TenantId == customer.TenantId && c.Email.ToLower() == email && c.Id != id, ct))
            throw new ConflictException("A customer with this email already exists");

        customer.Name = request.Name.Trim();
        customer.ContactName = request.ContactName;
        customer.Email = email;
        customer.Phone = request.Phone;
        customer.Company = request.Company;
        customer.Address = request.Address;
        customer.TaxId = request.TaxId;
        customer.Notes = request.Notes;
        customer.IsActive = request.IsActive;
        customer.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await GetCustomerAsync(id, ct);
    }

    public async Task<OperationResult> DeleteCustomerAsync(Guid id, CancellationToken ct = default)
    {
        var customer = await FindCustomerAsync(id, ct, tracked: true);

        if (await unitOfWork.Projects.ExistsAsync(p => p.TenantId == customer.TenantId && p.CustomerId == id, ct))
            throw new BusinessRuleException("Projects reference this customer; deactivate it instead");

        unitOfWork.Communication.Customers.Remove(customer);
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Customer deleted");
    }

    // ------------------------------------------------------------ announcements

    public async Task<PagedResult<AnnouncementDto>> GetAnnouncementsAsync(PageQuery query, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var announcements = unitOfWork.Communication.Query()
            .Where(a => a.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            announcements = announcements.Where(a =>
                a.Title.ToLower().Contains(term) || a.Body.ToLower().Contains(term));
        }

        var paged = await announcements
            .OrderByDescending(a => a.IsPinned)
            .ThenByDescending(a => a.CreatedAt)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        return paged.Map(a => a.ToDto());
    }

    public async Task<AnnouncementDto> GetAnnouncementAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var announcement = await unitOfWork.Communication.Query()
            .FirstOrDefaultAsync(a => a.Id == id && a.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Announcement not found");

        return announcement.ToDto();
    }

    public async Task<AnnouncementDto> CreateAnnouncementAsync(CreateAnnouncementRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var announcement = new Announcement
        {
            TenantId = tenantId,
            Title = request.Title.Trim(),
            Body = request.Body.Trim(),
            Audience = request.Audience,
            IsPinned = request.IsPinned,
            ExpiresAt = request.ExpiresAt,
            AuthorUserId = currentUser.UserId,
            IsPublished = false
        };

        await unitOfWork.Communication.AddAsync(announcement, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return announcement.ToDto();
    }

    public async Task<AnnouncementDto> UpdateAnnouncementAsync(Guid id, UpdateAnnouncementRequest request, CancellationToken ct = default)
    {
        var announcement = await FindAnnouncementAsync(id, ct, tracked: true);

        announcement.Title = request.Title.Trim();
        announcement.Body = request.Body.Trim();
        announcement.Audience = request.Audience;
        announcement.IsPinned = request.IsPinned;
        announcement.ExpiresAt = request.ExpiresAt;
        announcement.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return announcement.ToDto();
    }

    public async Task<AnnouncementDto> PublishAnnouncementAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var announcement = await FindAnnouncementAsync(id, ct, tracked: true);

        announcement.IsPublished = true;
        announcement.PublishedAt ??= clock.UtcNow;
        announcement.UpdatedAt = clock.UtcNow;

        var recipients = await unitOfWork.Identity.Query()
            .Where(u => u.TenantId == tenantId && u.IsActive)
            .Select(u => u.Id)
            .ToListAsync(ct);

        foreach (var userId in recipients)
        {
            await unitOfWork.Communication.Notifications.AddAsync(new Notification
            {
                TenantId = tenantId,
                UserId = userId,
                Title = announcement.Title,
                Message = announcement.Body.Length > 240
                    ? announcement.Body[..240] + "…"
                    : announcement.Body,
                Type = NotificationType.Info,
                Link = $"/announcements/{announcement.Id}"
            }, ct);
        }

        await unitOfWork.SaveChangesAsync(ct);
        return announcement.ToDto();
    }

    public async Task<OperationResult> DeleteAnnouncementAsync(Guid id, CancellationToken ct = default)
    {
        var announcement = await FindAnnouncementAsync(id, ct, tracked: true);

        unitOfWork.Communication.Remove(announcement);
        await unitOfWork.SaveChangesAsync(ct);

        return OperationResult.Done("Announcement deleted");
    }

    // ------------------------------------------------------------ notifications

    public async Task<IReadOnlyList<NotificationDto>> GetNotificationsAsync(CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var userId = currentUser.RequireUserId();

        var notifications = await unitOfWork.Communication.Notifications.Query()
            .Where(n => n.TenantId == tenantId && (n.UserId == null || n.UserId == userId))
            .OrderByDescending(n => n.CreatedAt)
            .Take(100)
            .ToListAsync(ct);

        return notifications.Select(n => n.ToDto()).ToList();
    }

    public async Task<NotificationDto> MarkNotificationReadAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var notification = await unitOfWork.Communication.Notifications.Query(false)
            .FirstOrDefaultAsync(n => n.Id == id && n.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Notification not found");

        notification.IsRead = true;
        notification.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return notification.ToDto();
    }

    public async Task<OperationResult> MarkAllNotificationsReadAsync(CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var userId = currentUser.RequireUserId();

        var notifications = await unitOfWork.Communication.Notifications.Query(false)
            .Where(n => n.TenantId == tenantId && n.UserId == userId && !n.IsRead)
            .ToListAsync(ct);

        foreach (var notification in notifications)
        {
            notification.IsRead = true;
            notification.UpdatedAt = clock.UtcNow;
        }

        await unitOfWork.SaveChangesAsync(ct);
        return OperationResult.Done($"{notifications.Count} notification(s) marked as read");
    }

    // ------------------------------------------------------------ helpers

    private async Task<Customer> FindCustomerAsync(Guid id, CancellationToken ct, bool tracked = false)
    {
        var tenantId = currentUser.RequireTenantId();
        var query = tracked ? unitOfWork.Communication.Customers.Query(false) : unitOfWork.Communication.Customers.Query();

        return await query.FirstOrDefaultAsync(c => c.Id == id && c.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Customer not found");
    }

    private async Task<Announcement> FindAnnouncementAsync(Guid id, CancellationToken ct, bool tracked = false)
    {
        var tenantId = currentUser.RequireTenantId();
        var query = tracked ? unitOfWork.Communication.Query(false) : unitOfWork.Communication.Query();

        return await query.FirstOrDefaultAsync(a => a.Id == id && a.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Announcement not found");
    }

    private async Task<Dictionary<Guid, int>> ProjectCountsAsync(
        Guid tenantId, IEnumerable<Guid> customerIds, CancellationToken ct)
    {
        var distinct = customerIds.Distinct().ToList();
        if (distinct.Count == 0)
            return [];

        return await unitOfWork.Projects.Query()
            .Where(p => p.TenantId == tenantId && p.CustomerId != null && distinct.Contains(p.CustomerId.Value))
            .GroupBy(p => p.CustomerId!.Value)
            .Select(g => new { CustomerId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.CustomerId, x => x.Count, ct);
    }
}
