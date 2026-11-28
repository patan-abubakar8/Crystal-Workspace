using CrystalSpace.Domain.Enums;
using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Domain.Common;

namespace CrystalSpace.Application.Interfaces.Services;

public interface IRecruitmentService
{
    Task<PagedResult<RequisitionDto>> GetRequisitionsAsync(PageQuery query, CancellationToken ct = default);
    Task<RequisitionDto> GetRequisitionAsync(Guid id, CancellationToken ct = default);
    Task<RequisitionDto> CreateRequisitionAsync(CreateRequisitionRequest request, CancellationToken ct = default);
    Task<RequisitionDto> UpdateRequisitionAsync(Guid id, UpdateRequisitionRequest request, CancellationToken ct = default);
    Task<RequisitionDto> ReviewRequisitionAsync(Guid id, ReviewRequisitionRequest request, CancellationToken ct = default);

    Task<PagedResult<JobPostingDto>> GetJobsAsync(PageQuery query, CancellationToken ct = default);
    Task<JobPostingDto> GetJobAsync(Guid id, CancellationToken ct = default);
    Task<JobPostingDto> CreateJobAsync(CreateJobPostingRequest request, CancellationToken ct = default);
    Task<JobPostingDto> UpdateJobAsync(Guid id, UpdateJobPostingRequest request, CancellationToken ct = default);
    Task<JobPostingDto> PublishJobAsync(Guid id, CancellationToken ct = default);
    Task<JobPostingDto> CloseJobAsync(Guid id, CancellationToken ct = default);

    Task<PagedResult<CandidateDto>> GetCandidatesAsync(PageQuery query, CancellationToken ct = default);
    Task<CandidateDto> GetCandidateAsync(Guid id, CancellationToken ct = default);
    Task<CandidateDto> CreateCandidateAsync(CreateCandidateRequest request, CancellationToken ct = default);
    Task<CandidateDto> UpdateCandidateAsync(Guid id, UpdateCandidateRequest request, CancellationToken ct = default);

    Task<PagedResult<ApplicationDto>> GetApplicationsAsync(ApplicationQuery query, CancellationToken ct = default);
    Task<ApplicationDto> GetApplicationAsync(Guid id, CancellationToken ct = default);
    Task<ApplicationDto> ApplyAsync(ApplyToJobRequest request, CancellationToken ct = default);
    Task<ApplicationDto> UpdateStageAsync(Guid id, UpdateApplicationStageRequest request, CancellationToken ct = default);

    Task<PagedResult<InterviewDto>> GetInterviewsAsync(PageQuery query, CancellationToken ct = default);
    Task<InterviewDto> ScheduleInterviewAsync(ScheduleInterviewRequest request, CancellationToken ct = default);
    Task<InterviewDto> UpdateInterviewStatusAsync(Guid id, InterviewStatus status, CancellationToken ct = default);
    Task<InterviewFeedbackDto> AddFeedbackAsync(Guid interviewId, SubmitInterviewFeedbackRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<InterviewFeedbackDto>> GetFeedbackAsync(Guid interviewId, CancellationToken ct = default);

    Task<PagedResult<OfferDto>> GetOffersAsync(PageQuery query, CancellationToken ct = default);
    Task<OfferDto> GetOfferAsync(Guid id, CancellationToken ct = default);
    Task<OfferDto> CreateOfferAsync(CreateOfferRequest request, CancellationToken ct = default);
    Task<OfferDto> SendOfferAsync(Guid id, CancellationToken ct = default);
    Task<OfferDto> RespondToOfferAsync(string token, bool accept, CancellationToken ct = default);

    Task<IReadOnlyList<PublicJobDto>> GetPublicJobsAsync(string tenantSlug, CancellationToken ct = default);
    Task<PublicJobDto> GetPublicJobAsync(string tenantSlug, string jobSlug, CancellationToken ct = default);
    Task<ApplicationDto> ApplyPublicAsync(string tenantSlug, ApplyToJobRequest request, CancellationToken ct = default);
    Task<PublicOfferDto> GetPublicOfferAsync(string token, CancellationToken ct = default);
}
