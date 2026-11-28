using CrystalSpace.Api.Filters;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces.Services;
using CrystalSpace.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CrystalSpace.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/recruitment")]
public sealed class RecruitmentController(IUnitOfService services) : ControllerBase
{
    // ------------------------------------------------------------ requisitions

    [HttpGet("requisitions")]
    [RequirePermission(PermissionCatalog.RecruitmentView)]
    public async Task<IActionResult> GetRequisitions([FromQuery] PageQuery query, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<RequisitionDto>>.Ok(await services.Recruitment.GetRequisitionsAsync(query, ct)));

    [HttpGet("requisitions/{id:guid}")]
    [RequirePermission(PermissionCatalog.RecruitmentView)]
    public async Task<IActionResult> GetRequisition(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<RequisitionDto>.Ok(await services.Recruitment.GetRequisitionAsync(id, ct)));

    [HttpPost("requisitions")]
    [RequirePermission(PermissionCatalog.RecruitmentManage)]
    public async Task<IActionResult> CreateRequisition(CreateRequisitionRequest request, CancellationToken ct) =>
        Ok(ApiResponse<RequisitionDto>.Ok(
            await services.Recruitment.CreateRequisitionAsync(request, ct), "Requisition created"));

    [HttpPut("requisitions/{id:guid}")]
    [RequirePermission(PermissionCatalog.RecruitmentManage)]
    public async Task<IActionResult> UpdateRequisition(Guid id, UpdateRequisitionRequest request, CancellationToken ct) =>
        Ok(ApiResponse<RequisitionDto>.Ok(await services.Recruitment.UpdateRequisitionAsync(id, request, ct)));

    [HttpPost("requisitions/{id:guid}/review")]
    [RequirePermission(PermissionCatalog.RecruitmentManage)]
    public async Task<IActionResult> ReviewRequisition(Guid id, ReviewRequisitionRequest request, CancellationToken ct) =>
        Ok(ApiResponse<RequisitionDto>.Ok(await services.Recruitment.ReviewRequisitionAsync(id, request, ct)));

    // ------------------------------------------------------------ jobs

    [HttpGet("jobs")]
    [RequirePermission(PermissionCatalog.RecruitmentView)]
    public async Task<IActionResult> GetJobs([FromQuery] PageQuery query, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<JobPostingDto>>.Ok(await services.Recruitment.GetJobsAsync(query, ct)));

    [HttpGet("jobs/{id:guid}")]
    [RequirePermission(PermissionCatalog.RecruitmentView)]
    public async Task<IActionResult> GetJob(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<JobPostingDto>.Ok(await services.Recruitment.GetJobAsync(id, ct)));

    [HttpPost("jobs")]
    [RequirePermission(PermissionCatalog.RecruitmentManage)]
    public async Task<IActionResult> CreateJob(CreateJobPostingRequest request, CancellationToken ct) =>
        Ok(ApiResponse<JobPostingDto>.Ok(await services.Recruitment.CreateJobAsync(request, ct), "Job created"));

    [HttpPut("jobs/{id:guid}")]
    [RequirePermission(PermissionCatalog.RecruitmentManage)]
    public async Task<IActionResult> UpdateJob(Guid id, UpdateJobPostingRequest request, CancellationToken ct) =>
        Ok(ApiResponse<JobPostingDto>.Ok(await services.Recruitment.UpdateJobAsync(id, request, ct)));

    [HttpPost("jobs/{id:guid}/publish")]
    [RequirePermission(PermissionCatalog.RecruitmentManage)]
    public async Task<IActionResult> PublishJob(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<JobPostingDto>.Ok(await services.Recruitment.PublishJobAsync(id, ct), "Job published"));

    [HttpPost("jobs/{id:guid}/close")]
    [RequirePermission(PermissionCatalog.RecruitmentManage)]
    public async Task<IActionResult> CloseJob(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<JobPostingDto>.Ok(await services.Recruitment.CloseJobAsync(id, ct), "Job closed"));

    // ------------------------------------------------------------ candidates

    [HttpGet("candidates")]
    [RequirePermission(PermissionCatalog.RecruitmentView)]
    public async Task<IActionResult> GetCandidates([FromQuery] PageQuery query, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<CandidateDto>>.Ok(await services.Recruitment.GetCandidatesAsync(query, ct)));

    [HttpGet("candidates/{id:guid}")]
    [RequirePermission(PermissionCatalog.RecruitmentView)]
    public async Task<IActionResult> GetCandidate(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<CandidateDto>.Ok(await services.Recruitment.GetCandidateAsync(id, ct)));

    [HttpPost("candidates")]
    [RequirePermission(PermissionCatalog.RecruitmentManage)]
    public async Task<IActionResult> CreateCandidate(CreateCandidateRequest request, CancellationToken ct) =>
        Ok(ApiResponse<CandidateDto>.Ok(await services.Recruitment.CreateCandidateAsync(request, ct), "Candidate created"));

    [HttpPut("candidates/{id:guid}")]
    [RequirePermission(PermissionCatalog.RecruitmentManage)]
    public async Task<IActionResult> UpdateCandidate(Guid id, UpdateCandidateRequest request, CancellationToken ct) =>
        Ok(ApiResponse<CandidateDto>.Ok(await services.Recruitment.UpdateCandidateAsync(id, request, ct)));

    // ------------------------------------------------------------ applications

    [HttpGet("applications")]
    [RequirePermission(PermissionCatalog.RecruitmentView)]
    public async Task<IActionResult> GetApplications([FromQuery] ApplicationQuery query, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<ApplicationDto>>.Ok(await services.Recruitment.GetApplicationsAsync(query, ct)));

    [HttpGet("applications/{id:guid}")]
    [RequirePermission(PermissionCatalog.RecruitmentView)]
    public async Task<IActionResult> GetApplication(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<ApplicationDto>.Ok(await services.Recruitment.GetApplicationAsync(id, ct)));

    [HttpPost("applications")]
    [RequirePermission(PermissionCatalog.RecruitmentManage)]
    public async Task<IActionResult> Apply(ApplyToJobRequest request, CancellationToken ct) =>
        Ok(ApiResponse<ApplicationDto>.Ok(await services.Recruitment.ApplyAsync(request, ct), "Application recorded"));

    [HttpPut("applications/{id:guid}/stage")]
    [RequirePermission(PermissionCatalog.RecruitmentManage)]
    public async Task<IActionResult> UpdateStage(Guid id, UpdateApplicationStageRequest request, CancellationToken ct) =>
        Ok(ApiResponse<ApplicationDto>.Ok(await services.Recruitment.UpdateStageAsync(id, request, ct)));

    // ------------------------------------------------------------ interviews

    [HttpGet("interviews")]
    [RequirePermission(PermissionCatalog.RecruitmentView)]
    public async Task<IActionResult> GetInterviews([FromQuery] PageQuery query, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<InterviewDto>>.Ok(await services.Recruitment.GetInterviewsAsync(query, ct)));

    [HttpPost("interviews")]
    [RequirePermission(PermissionCatalog.RecruitmentManage)]
    public async Task<IActionResult> ScheduleInterview(ScheduleInterviewRequest request, CancellationToken ct) =>
        Ok(ApiResponse<InterviewDto>.Ok(
            await services.Recruitment.ScheduleInterviewAsync(request, ct), "Interview scheduled"));

    [HttpPatch("interviews/{id:guid}/status")]
    [RequirePermission(PermissionCatalog.RecruitmentManage)]
    public async Task<IActionResult> UpdateInterviewStatus(Guid id, [FromQuery] InterviewStatus status, CancellationToken ct) =>
        Ok(ApiResponse<InterviewDto>.Ok(await services.Recruitment.UpdateInterviewStatusAsync(id, status, ct)));

    [HttpPost("interviews/{interviewId:guid}/feedback")]
    [RequirePermission(PermissionCatalog.RecruitmentManage)]
    public async Task<IActionResult> AddFeedback(
        Guid interviewId, SubmitInterviewFeedbackRequest request, CancellationToken ct) =>
        Ok(ApiResponse<InterviewFeedbackDto>.Ok(
            await services.Recruitment.AddFeedbackAsync(interviewId, request, ct), "Feedback recorded"));

    [HttpGet("interviews/{interviewId:guid}/feedback")]
    [RequirePermission(PermissionCatalog.RecruitmentView)]
    public async Task<IActionResult> GetFeedback(Guid interviewId, CancellationToken ct) =>
        Ok(ApiResponse<IReadOnlyList<InterviewFeedbackDto>>.Ok(
            await services.Recruitment.GetFeedbackAsync(interviewId, ct)));

    // ------------------------------------------------------------ offers

    [HttpGet("offers")]
    [RequirePermission(PermissionCatalog.RecruitmentView)]
    public async Task<IActionResult> GetOffers([FromQuery] PageQuery query, CancellationToken ct) =>
        Ok(ApiResponse<PagedResult<OfferDto>>.Ok(await services.Recruitment.GetOffersAsync(query, ct)));

    [HttpGet("offers/{id:guid}")]
    [RequirePermission(PermissionCatalog.RecruitmentView)]
    public async Task<IActionResult> GetOffer(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OfferDto>.Ok(await services.Recruitment.GetOfferAsync(id, ct)));

    [HttpPost("offers")]
    [RequirePermission(PermissionCatalog.RecruitmentHire)]
    public async Task<IActionResult> CreateOffer(CreateOfferRequest request, CancellationToken ct) =>
        Ok(ApiResponse<OfferDto>.Ok(await services.Recruitment.CreateOfferAsync(request, ct), "Offer created"));

    [HttpPost("offers/{id:guid}/send")]
    [RequirePermission(PermissionCatalog.RecruitmentHire)]
    public async Task<IActionResult> SendOffer(Guid id, CancellationToken ct) =>
        Ok(ApiResponse<OfferDto>.Ok(await services.Recruitment.SendOfferAsync(id, ct), "Offer sent"));
}
