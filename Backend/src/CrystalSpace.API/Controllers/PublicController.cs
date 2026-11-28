using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrystalSpace.Api.Controllers;

/// <summary>Unauthenticated surface used by the marketing site and careers pages.</summary>
[ApiController]
[AllowAnonymous]
[Route("api/public")]
public sealed class PublicController(IUnitOfService services) : ControllerBase
{
    [HttpGet("plans")]
    public async Task<IActionResult> GetPlans(CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<PlanDto>>.Ok(await services.Platform.GetPublicPlansAsync(ct)));

    [HttpGet("tenants/{tenantSlug}/jobs")]
    public async Task<IActionResult> GetJobs(string tenantSlug, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<PublicJobDto>>.Ok(
            await services.Recruitment.GetPublicJobsAsync(tenantSlug, ct)));

    [HttpGet("tenants/{tenantSlug}/jobs/{jobSlug}")]
    public async Task<IActionResult> GetJob(string tenantSlug, string jobSlug, CancellationToken ct) =>
        Ok(ApiResponse<PublicJobDto>.Ok(
            await services.Recruitment.GetPublicJobAsync(tenantSlug, jobSlug, ct)));

    [HttpPost("tenants/{tenantSlug}/jobs/apply")]
    public async Task<IActionResult> Apply(string tenantSlug, ApplyToJobRequest request, CancellationToken ct) =>
        Ok(ApiResponse<ApplicationDto>.Ok(
            await services.Recruitment.ApplyPublicAsync(tenantSlug, request, ct), "Application received"));

    [HttpGet("offers/{token}")]
    public async Task<IActionResult> GetOffer(string token, CancellationToken ct) =>
        Ok(ApiResponse<PublicOfferDto>.Ok(await services.Recruitment.GetPublicOfferAsync(token, ct)));

    [HttpPost("offers/{token}/respond")]
    public async Task<IActionResult> RespondToOffer(
        string token, [FromQuery] bool accept, CancellationToken ct)
    {
        var offer = await services.Recruitment.RespondToOfferAsync(token, accept, ct);
        return Ok(ApiResponse<OfferDto>.Ok(offer, accept ? "Offer accepted" : "Offer declined"));
    }
}
