using CrystalWorkspace.Application.Common;
using CrystalWorkspace.Application.DTOs;
using CrystalWorkspace.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CrystalWorkspace.API.Controllers;

[Route("api/v1/[controller]")]
public sealed class TenantsController(IUnitOfService unitOfService) : BaseApiController(unitOfService)
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<TenantDto>>>> GetPaged(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var tenants = await Services.Tenants.GetPagedAsync(page, pageSize, cancellationToken);
        return OkResponse(tenants);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<TenantDto>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var tenant = await Services.Tenants.GetByIdAsync(id, cancellationToken);
        return OkResponse(tenant);
    }

    [HttpGet("by-slug/{slug}")]
    public async Task<ActionResult<ApiResponse<TenantDto>>> GetBySlug(string slug, CancellationToken cancellationToken)
    {
        var tenant = await Services.Tenants.GetBySlugAsync(slug, cancellationToken);
        return OkResponse(tenant);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<TenantDto>>> Create(
        [FromBody] CreateTenantRequest request,
        CancellationToken cancellationToken)
    {
        var created = await Services.Tenants.CreateAsync(request, cancellationToken);
        return CreatedResponse(nameof(GetById), new { id = created.Id }, created, "Tenant workspace created successfully.");
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<ApiResponse<TenantDto>>> UpdateStatus(
        Guid id,
        [FromBody] UpdateTenantStatusRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await Services.Tenants.UpdateStatusAsync(id, request, cancellationToken);
        return OkResponse(updated, "Tenant status updated.");
    }
}
