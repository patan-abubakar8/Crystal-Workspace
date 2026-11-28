using CrystalSpace.Api.Filters;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrystalSpace.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/communication")]
public sealed class CommunicationController(IUnitOfService services) : ControllerBase
{
    // ------------------------------------------------------------ customers

    [HttpGet("customers")]
    [RequirePermission(PermissionCatalog.CustomersView)]
    public async Task<IActionResult> GetCustomers([FromQuery] PageQuery query, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<CustomerDto>>.Ok(await services.Communication.GetCustomersAsync(query, ct)));

    [HttpGet("customers/{id:guid}")]
    [RequirePermission(PermissionCatalog.CustomersView)]
    public async Task<IActionResult> GetCustomer(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<CustomerDto>.Ok(await services.Communication.GetCustomerAsync(id, ct)));

    [HttpPost("customers")]
    [RequirePermission(PermissionCatalog.CustomersManage)]
    public async Task<IActionResult> CreateCustomer(CreateCustomerRequest request, CancellationToken ct) =>
        Ok(ApiResponse<CustomerDto>.Ok(
            await services.Communication.CreateCustomerAsync(request, ct), "Customer created"));

    [HttpPut("customers/{id:guid}")]
    [RequirePermission(PermissionCatalog.CustomersManage)]
    public async Task<IActionResult> UpdateCustomer(Guid id, UpdateCustomerRequest request, CancellationToken ct) =>
        Ok(ApiResponse<CustomerDto>.Ok(
            await services.Communication.UpdateCustomerAsync(id, request, ct), "Customer updated"));

    [HttpDelete("customers/{id:guid}")]
    [RequirePermission(PermissionCatalog.CustomersManage)]
    public async Task<IActionResult> DeleteCustomer(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Communication.DeleteCustomerAsync(id, ct)));

    // ------------------------------------------------------------ announcements

    [HttpGet("announcements")]
    [RequirePermission(PermissionCatalog.AnnouncementsView)]
    public async Task<IActionResult> GetAnnouncements([FromQuery] PageQuery query, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<AnnouncementDto>>.Ok(
            await services.Communication.GetAnnouncementsAsync(query, ct)));

    [HttpGet("announcements/{id:guid}")]
    [RequirePermission(PermissionCatalog.AnnouncementsView)]
    public async Task<IActionResult> GetAnnouncement(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<AnnouncementDto>.Ok(await services.Communication.GetAnnouncementAsync(id, ct)));

    [HttpPost("announcements")]
    [RequirePermission(PermissionCatalog.AnnouncementsManage)]
    public async Task<IActionResult> CreateAnnouncement(CreateAnnouncementRequest request, CancellationToken ct) =>
        Ok(ApiResponse<AnnouncementDto>.Ok(
            await services.Communication.CreateAnnouncementAsync(request, ct), "Announcement created"));

    [HttpPut("announcements/{id:guid}")]
    [RequirePermission(PermissionCatalog.AnnouncementsManage)]
    public async Task<IActionResult> UpdateAnnouncement(Guid id, UpdateAnnouncementRequest request, CancellationToken ct) =>
        Ok(ApiResponse<AnnouncementDto>.Ok(await services.Communication.UpdateAnnouncementAsync(id, request, ct)));

    [HttpPost("announcements/{id:guid}/publish")]
    [RequirePermission(PermissionCatalog.AnnouncementsManage)]
    public async Task<IActionResult> PublishAnnouncement(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<AnnouncementDto>.Ok(
            await services.Communication.PublishAnnouncementAsync(id, ct), "Announcement published"));

    [HttpDelete("announcements/{id:guid}")]
    [RequirePermission(PermissionCatalog.AnnouncementsManage)]
    public async Task<IActionResult> DeleteAnnouncement(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(await services.Communication.DeleteAnnouncementAsync(id, ct)));

    // ------------------------------------------------------------ notifications

    [HttpGet("notifications")]
    public async Task<IActionResult> GetNotifications(CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<NotificationDto>>.Ok(
            await services.Communication.GetNotificationsAsync(ct)));

    [HttpPatch("notifications/{id:guid}/read")]
    public async Task<IActionResult> MarkNotificationRead(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<NotificationDto>.Ok(
            await services.Communication.MarkNotificationReadAsync(id, ct)));

    [HttpPatch("notifications/read-all")]
    public async Task<IActionResult> MarkAllNotificationsRead(CancellationToken ct) =>
        Ok(ApiResponse<OperationResult>.Ok(
            await services.Communication.MarkAllNotificationsReadAsync(ct)));
}
