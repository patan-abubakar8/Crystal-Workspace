using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Domain.Common;

namespace CrystalSpace.Application.Interfaces.Services;

public interface ICommunicationService
{
    Task<PagedResult<CustomerDto>> GetCustomersAsync(PageQuery query, CancellationToken ct = default);
    Task<CustomerDto> GetCustomerAsync(Guid id, CancellationToken ct = default);
    Task<CustomerDto> CreateCustomerAsync(CreateCustomerRequest request, CancellationToken ct = default);
    Task<CustomerDto> UpdateCustomerAsync(Guid id, UpdateCustomerRequest request, CancellationToken ct = default);
    Task<OperationResult> DeleteCustomerAsync(Guid id, CancellationToken ct = default);

    Task<PagedResult<AnnouncementDto>> GetAnnouncementsAsync(PageQuery query, CancellationToken ct = default);
    Task<AnnouncementDto> GetAnnouncementAsync(Guid id, CancellationToken ct = default);
    Task<AnnouncementDto> CreateAnnouncementAsync(CreateAnnouncementRequest request, CancellationToken ct = default);
    Task<AnnouncementDto> UpdateAnnouncementAsync(Guid id, UpdateAnnouncementRequest request, CancellationToken ct = default);
    Task<AnnouncementDto> PublishAnnouncementAsync(Guid id, CancellationToken ct = default);
    Task<OperationResult> DeleteAnnouncementAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<NotificationDto>> GetNotificationsAsync(CancellationToken ct = default);
    Task<NotificationDto> MarkNotificationReadAsync(Guid id, CancellationToken ct = default);
    Task<OperationResult> MarkAllNotificationsReadAsync(CancellationToken ct = default);
}
