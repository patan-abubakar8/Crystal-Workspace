using CrystalWorkspace.Application.Common;
using CrystalWorkspace.Application.DTOs;
using CrystalWorkspace.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CrystalWorkspace.API.Controllers;

[Route("api/v1/[controller]")]
public sealed class OnboardingController(IUnitOfService unitOfService) : BaseApiController(unitOfService)
{
    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<OnboardingRequestDto>>>> GetPaged(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var requests = await Services.Onboarding.GetPagedAsync(page, pageSize, cancellationToken);
        return OkResponse(requests);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ApiResponse<OnboardingRequestDto>>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var item = await Services.Onboarding.GetByIdAsync(id, cancellationToken);
        return OkResponse(item);
    }

    [HttpPost]
    [HttpPost("/api/public/onboarding")]
    public async Task<ActionResult<ApiResponse<OnboardingRequestDto>>> Submit(
        [FromBody] CreateOnboardingRequest request,
        CancellationToken cancellationToken)
    {
        var created = await Services.Onboarding.SubmitAsync(request, cancellationToken);
        return CreatedResponse(nameof(GetById), new { id = created.Id }, created, "Onboarding request submitted.");
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<ApiResponse<OnboardingRequestDto>>> UpdateStatus(
        Guid id,
        [FromBody] UpdateOnboardingStatusRequest request,
        CancellationToken cancellationToken)
    {
        var updated = await Services.Onboarding.UpdateStatusAsync(id, request, cancellationToken);
        return OkResponse(updated, "Onboarding request status updated.");
    }
}
