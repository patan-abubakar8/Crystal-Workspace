using CrystalWorkspace.Application.Common;
using CrystalWorkspace.Application.DTOs;
using CrystalWorkspace.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CrystalWorkspace.API.Controllers;

[Route("api/v1/[controller]")]
public sealed class PlansController(IUnitOfService unitOfService) : BaseApiController(unitOfService)
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<PlanDto>>>> GetAll(CancellationToken cancellationToken)
    {
        var plans = await Services.Plans.GetAllPlansAsync(cancellationToken);
        return OkResponse(plans);
    }

    [HttpGet("active")]
    [HttpGet("/api/public/plans")]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<PlanDto>>>> GetActive(CancellationToken cancellationToken)
    {
        var plans = await Services.Plans.GetActivePlansAsync(cancellationToken);
        return OkResponse(plans);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<PlanDto>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var plan = await Services.Plans.GetByIdAsync(id, cancellationToken);
        return OkResponse(plan);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<PlanDto>>> Create(
        [FromBody] CreatePlanRequest request,
        CancellationToken cancellationToken)
    {
        var created = await Services.Plans.CreateAsync(request, cancellationToken);
        return CreatedResponse(nameof(GetById), new { id = created.Id }, created, "Plan created successfully.");
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ApiResponse<PlanDto>>> Update(
        Guid id,
        [FromBody] UpdatePlanRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await Services.Plans.UpdateAsync(id, request, cancellationToken);
        return OkResponse(updated, "Plan updated successfully.");
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<ApiResponse<object?>>> Delete(Guid id, CancellationToken cancellationToken)
    {
        await Services.Plans.DeleteAsync(id, cancellationToken);
        return OkResponse<object?>(null, "Plan deleted successfully.");
    }
}
