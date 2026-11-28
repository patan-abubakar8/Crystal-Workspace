using CrystalSpace.Api.Filters;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrystalSpace.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/support/tickets")]
public sealed class SupportController(IUnitOfService services) : ControllerBase
{
    [HttpGet]
    [RequirePermission(PermissionCatalog.SupportView)]
    public async Task<IActionResult> GetPaged([FromQuery] PageQuery query, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<SupportTicketDto>>.Ok(await services.Support.GetPagedAsync(query, ct)));

    [HttpGet("{id:guid}")]
    [RequirePermission(PermissionCatalog.SupportView)]
    public async Task<IActionResult> Get(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<TicketDetailDto>.Ok(await services.Support.GetAsync(id, ct)));

    [HttpPost]
    public async Task<IActionResult> Create(CreateTicketRequest request, CancellationToken ct) =>
        Ok(ApiResponse<SupportTicketDto>.Ok(await services.Support.CreateAsync(request, ct), "Ticket created"));

    [HttpPost("{id:guid}/messages")]
    public async Task<IActionResult> AddMessage(Guid id, AddTicketMessageRequest request, CancellationToken ct) =>
        Ok(ApiResponse<TicketDetailDto>.Ok(await services.Support.AddMessageAsync(id, request, ct)));

    [HttpPatch("{id:guid}")]
    [RequirePermission(PermissionCatalog.SupportManage)]
    public async Task<IActionResult> Update(Guid id, UpdateTicketRequest request, CancellationToken ct) =>
        Ok(ApiResponse<SupportTicketDto>.Ok(await services.Support.UpdateAsync(id, request, ct)));
}
