using CrystalSpace.Application.Common;
using CrystalSpace.Application.DTOs;
using CrystalSpace.Application.Interfaces;
using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Application.Interfaces.Services;
using CrystalSpace.Application.Mappings;
using CrystalSpace.Domain.Entities;
using CrystalSpace.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CrystalSpace.Application.Services;

public sealed class RecruitmentService(
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IDateTimeProvider clock) : IRecruitmentService
{
    // ------------------------------------------------------------ requisitions

    public async Task<PagedResult<RequisitionDto>> GetRequisitionsAsync(PageQuery query, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var requisitions = unitOfWork.Recruitment.Requisitions.Query()
            .Where(r => r.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            requisitions = requisitions.Where(r => r.Title.ToLower().Contains(term));
        }

        var paged = await requisitions
            .OrderByDescending(r => r.CreatedAt)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        var departments = await DepartmentNamesAsync(tenantId, ct);

        return paged.Map(r => r.ToDto(departments.GetValueOrDefault(r.DepartmentId) ?? string.Empty));
    }

    public async Task<RequisitionDto> GetRequisitionAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var requisition = await FindRequisitionAsync(tenantId, id, ct);
        var departments = await DepartmentNamesAsync(tenantId, ct);

        return requisition.ToDto(departments.GetValueOrDefault(requisition.DepartmentId) ?? string.Empty);
    }

    public async Task<RequisitionDto> CreateRequisitionAsync(CreateRequisitionRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        await EnsureDepartmentAsync(tenantId, request.DepartmentId, ct);
        await EnsureDesignationAsync(tenantId, request.DesignationId, ct);

        if (request.Headcount < 1)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["headcount"] = ["Headcount must be at least 1"]
            });

        var requisition = new JobRequisition
        {
            TenantId = tenantId,
            Title = request.Title.Trim(),
            DepartmentId = request.DepartmentId,
            DesignationId = request.DesignationId,
            Headcount = request.Headcount,
            EmploymentType = request.EmploymentType,
            Priority = request.Priority,
            Status = RequisitionStatus.Draft,
            Justification = request.Justification,
            RequestedByUserId = currentUser.RequireUserId(),
            TargetDate = request.TargetDate
        };

        await unitOfWork.Recruitment.Requisitions.AddAsync(requisition, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return await GetRequisitionAsync(requisition.Id, ct);
    }

    public async Task<RequisitionDto> UpdateRequisitionAsync(Guid id, UpdateRequisitionRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var requisition = await FindRequisitionAsync(tenantId, id, ct, tracked: true);

        if (requisition.Status is RequisitionStatus.Closed)
            throw new BusinessRuleException("Closed requisitions cannot be edited");

        await EnsureDepartmentAsync(tenantId, request.DepartmentId, ct);
        await EnsureDesignationAsync(tenantId, request.DesignationId, ct);

        requisition.Title = request.Title.Trim();
        requisition.DepartmentId = request.DepartmentId;
        requisition.DesignationId = request.DesignationId;
        requisition.Headcount = request.Headcount;
        requisition.EmploymentType = request.EmploymentType;
        requisition.Priority = request.Priority;
        requisition.Justification = request.Justification;
        requisition.TargetDate = request.TargetDate;
        requisition.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await GetRequisitionAsync(id, ct);
    }

    public async Task<RequisitionDto> ReviewRequisitionAsync(Guid id, ReviewRequisitionRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var requisition = await FindRequisitionAsync(tenantId, id, ct, tracked: true);

        if (requisition.Status is RequisitionStatus.Approved or RequisitionStatus.Rejected or RequisitionStatus.Closed)
            throw new BusinessRuleException("This requisition has already been decided");

        var decision = (request.Decision ?? string.Empty).Trim().ToLowerInvariant();
        if (decision is not ("approve" or "approved" or "reject" or "rejected"))
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["decision"] = ["Decision must be 'approve' or 'reject'"]
            });

        if (decision.StartsWith("approve"))
        {
            requisition.Status = RequisitionStatus.Approved;
            requisition.ApprovedByUserId = currentUser.UserId;
            requisition.ApprovedAt = clock.UtcNow;
        }
        else
        {
            requisition.Status = RequisitionStatus.Rejected;
        }

        requisition.UpdatedAt = clock.UtcNow;
        await unitOfWork.SaveChangesAsync(ct);

        return await GetRequisitionAsync(id, ct);
    }

    // ------------------------------------------------------------ job postings

    public async Task<PagedResult<JobPostingDto>> GetJobsAsync(PageQuery query, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var jobs = unitOfWork.Recruitment.Query()
            .Where(j => j.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            jobs = jobs.Where(j =>
                j.Title.ToLower().Contains(term) ||
                j.Location.ToLower().Contains(term));
        }

        var paged = await jobs
            .OrderByDescending(j => j.CreatedAt)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        if (paged.Items.Count == 0)
            return new PagedResult<JobPostingDto>([], paged.Page, paged.PageSize, paged.TotalCount);

        var applications = await ApplicationCountsAsync(tenantId, paged.Items.Select(j => j.Id), ct);
        var departments = await DepartmentNamesAsync(tenantId, ct);

        return new PagedResult<JobPostingDto>(
            paged.Items.Select(j => MapJob(j, departments.GetValueOrDefault(j.DepartmentId ?? Guid.Empty), applications.GetValueOrDefault(j.Id))).ToList(),
            paged.Page, paged.PageSize, paged.TotalCount);
    }

    public async Task<JobPostingDto> GetJobAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var job = await FindJobAsync(tenantId, id, ct);
        var count = await unitOfWork.Recruitment.Applications.CountAsync(
            a => a.TenantId == tenantId && a.JobPostingId == id, ct);
        var departments = await DepartmentNamesAsync(tenantId, ct);

        return MapJob(job, departments.GetValueOrDefault(job.DepartmentId ?? Guid.Empty), count);
    }

    public async Task<JobPostingDto> CreateJobAsync(CreateJobPostingRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        _ = await FindRequisitionAsync(tenantId, request.RequisitionId, ct);

        if (request.DepartmentId is { } departmentId)
            await EnsureDepartmentAsync(tenantId, departmentId, ct);

        var title = request.Title.Trim();
        var slug = await UniqueSlugAsync(tenantId, title, ct);

        var job = new JobPosting
        {
            TenantId = tenantId,
            RequisitionId = request.RequisitionId,
            Title = title,
            Slug = slug,
            Description = request.Description.Trim(),
            Requirements = request.Requirements.Trim(),
            Location = request.Location.Trim(),
            EmploymentType = request.EmploymentType,
            SalaryMin = request.SalaryMin,
            SalaryMax = request.SalaryMax,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "USD" : request.Currency.Trim().ToUpperInvariant(),
            Status = JobPostingStatus.Draft,
            Openings = request.Openings < 1 ? 1 : request.Openings,
            HiringManagerEmployeeId = request.HiringManagerEmployeeId,
            DepartmentId = request.DepartmentId
        };

        await unitOfWork.Recruitment.AddAsync(job, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return await GetJobAsync(job.Id, ct);
    }

    public async Task<JobPostingDto> UpdateJobAsync(Guid id, UpdateJobPostingRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var job = await FindJobAsync(tenantId, id, ct, tracked: true);

        if (job.Status == JobPostingStatus.Closed)
            throw new BusinessRuleException("Closed job postings cannot be edited");

        if (request.DepartmentId is { } departmentId)
            await EnsureDepartmentAsync(tenantId, departmentId, ct);

        job.Title = request.Title.Trim();
        job.Description = request.Description.Trim();
        job.Requirements = request.Requirements.Trim();
        job.Location = request.Location.Trim();
        job.EmploymentType = request.EmploymentType;
        job.SalaryMin = request.SalaryMin;
        job.SalaryMax = request.SalaryMax;
        job.Currency = string.IsNullOrWhiteSpace(request.Currency) ? job.Currency : request.Currency.Trim().ToUpperInvariant();
        job.Openings = request.Openings < 1 ? 1 : request.Openings;
        job.HiringManagerEmployeeId = request.HiringManagerEmployeeId;
        job.DepartmentId = request.DepartmentId;
        job.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await GetJobAsync(id, ct);
    }

    public async Task<JobPostingDto> PublishJobAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var job = await FindJobAsync(tenantId, id, ct, tracked: true);

        if (job.Status == JobPostingStatus.Closed)
            throw new BusinessRuleException("Closed job postings cannot be published");

        job.Status = JobPostingStatus.Published;
        job.PublishedAt ??= clock.UtcNow;
        job.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await GetJobAsync(id, ct);
    }

    public async Task<JobPostingDto> CloseJobAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var job = await FindJobAsync(tenantId, id, ct, tracked: true);

        job.Status = JobPostingStatus.Closed;
        job.ClosedAt = clock.UtcNow;
        job.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await GetJobAsync(id, ct);
    }

    // ------------------------------------------------------------ candidates

    public async Task<PagedResult<CandidateDto>> GetCandidatesAsync(PageQuery query, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var candidates = unitOfWork.Recruitment.Candidates.Query()
            .Where(c => c.TenantId == tenantId);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            candidates = candidates.Where(c =>
                c.FirstName.ToLower().Contains(term) ||
                c.LastName.ToLower().Contains(term) ||
                c.Email.ToLower().Contains(term));
        }

        var paged = await candidates
            .OrderByDescending(c => c.CreatedAt)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        return paged.Map(c => c.ToDto());
    }

    public async Task<CandidateDto> GetCandidateAsync(Guid id, CancellationToken ct = default) =>
        (await FindCandidateAsync(id, ct)).ToDto();

    public async Task<CandidateDto> CreateCandidateAsync(CreateCandidateRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var email = request.Email.Trim().ToLowerInvariant();

        if (await unitOfWork.Recruitment.Candidates.ExistsAsync(
                c => c.TenantId == tenantId && c.Email.ToLower() == email, ct))
            throw new ConflictException("A candidate with this email already exists");

        var candidate = new Candidate
        {
            TenantId = tenantId,
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = email,
            Phone = request.Phone.Trim(),
            ResumeUrl = request.ResumeUrl,
            LinkedInUrl = request.LinkedInUrl,
            Source = string.IsNullOrWhiteSpace(request.Source) ? "Direct" : request.Source.Trim(),
            CurrentCompany = request.CurrentCompany,
            ExperienceYears = request.ExperienceYears,
            CurrentCtc = request.CurrentCtc,
            ExpectedCtc = request.ExpectedCtc,
            Notes = request.Notes
        };

        await unitOfWork.Recruitment.Candidates.AddAsync(candidate, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return candidate.ToDto();
    }

    public async Task<CandidateDto> UpdateCandidateAsync(Guid id, UpdateCandidateRequest request, CancellationToken ct = default)
    {
        var candidate = await FindCandidateAsync(id, ct, tracked: true);
        var email = request.Email.Trim().ToLowerInvariant();

        if (await unitOfWork.Recruitment.Candidates.ExistsAsync(
                c => c.TenantId == candidate.TenantId && c.Email.ToLower() == email && c.Id != id, ct))
            throw new ConflictException("A candidate with this email already exists");

        candidate.FirstName = request.FirstName.Trim();
        candidate.LastName = request.LastName.Trim();
        candidate.Email = email;
        candidate.Phone = request.Phone.Trim();
        candidate.ResumeUrl = request.ResumeUrl;
        candidate.LinkedInUrl = request.LinkedInUrl;
        candidate.Source = string.IsNullOrWhiteSpace(request.Source) ? candidate.Source : request.Source.Trim();
        candidate.CurrentCompany = request.CurrentCompany;
        candidate.ExperienceYears = request.ExperienceYears;
        candidate.CurrentCtc = request.CurrentCtc;
        candidate.ExpectedCtc = request.ExpectedCtc;
        candidate.Notes = request.Notes;
        candidate.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return candidate.ToDto();
    }

    // ------------------------------------------------------------ applications

    public async Task<PagedResult<ApplicationDto>> GetApplicationsAsync(ApplicationQuery query, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var applications = unitOfWork.Recruitment.Applications.Query()
            .Where(a => a.TenantId == tenantId)
            .Include(a => a.JobPosting)
            .Include(a => a.Candidate)
            .AsQueryable();

        if (query.JobPostingId is { } jobId)
            applications = applications.Where(a => a.JobPostingId == jobId);

        if (query.Stage is { } stage)
            applications = applications.Where(a => a.Stage == stage);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLowerInvariant();
            applications = applications.Where(a =>
                a.Candidate!.FirstName.ToLower().Contains(term) ||
                a.Candidate!.LastName.ToLower().Contains(term) ||
                a.Candidate!.Email.ToLower().Contains(term));
        }

        var paged = await applications
            .OrderByDescending(a => a.AppliedAt)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        return paged.Map(a => a.ToDto());
    }

    public async Task<ApplicationDto> GetApplicationAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        return await MapApplicationAsync(tenantId, id, ct);
    }

    public async Task<ApplicationDto> ApplyAsync(ApplyToJobRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        return await CreateApplicationAsync(tenantId, request, ct);
    }

    public async Task<ApplicationDto> UpdateStageAsync(Guid id, UpdateApplicationStageRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var application = await unitOfWork.Recruitment.Applications.Query(false)
            .FirstOrDefaultAsync(a => a.Id == id && a.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Application not found");

        application.Stage = request.Stage;
        application.RejectionReason = request.Stage == ApplicationStage.Rejected ? request.RejectionReason : null;
        application.Score = request.Score ?? application.Score;
        application.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return await MapApplicationAsync(tenantId, id, ct);
    }

    // ------------------------------------------------------------ interviews

    public async Task<PagedResult<InterviewDto>> GetInterviewsAsync(PageQuery query, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var interviews = unitOfWork.Recruitment.Interviews.Query()
            .Where(i => i.TenantId == tenantId);

        var paged = await interviews
            .OrderByDescending(i => i.ScheduledAt)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        if (paged.Items.Count == 0)
            return new PagedResult<InterviewDto>([], paged.Page, paged.PageSize, paged.TotalCount);

        var context = await InterviewContextAsync(tenantId, paged.Items.Select(i => i.ApplicationId), ct);

        return new PagedResult<InterviewDto>(
            paged.Items.Select(i => i.ToDto(
                context.Candidates.GetValueOrDefault(i.ApplicationId) ?? string.Empty,
                context.Jobs.GetValueOrDefault(i.ApplicationId) ?? string.Empty,
                context.Employees.GetValueOrDefault(i.InterviewerEmployeeId) ?? string.Empty)).ToList(),
            paged.Page, paged.PageSize, paged.TotalCount);
    }

    public async Task<InterviewDto> ScheduleInterviewAsync(ScheduleInterviewRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var application = await unitOfWork.Recruitment.Applications.Query(false)
            .Include(a => a.JobPosting)
            .Include(a => a.Candidate)
            .FirstOrDefaultAsync(a => a.Id == request.ApplicationId && a.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Application not found");

        if (request.ScheduledAt <= clock.UtcNow)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["scheduledAt"] = ["Interviews must be scheduled in the future"]
            });

        if (!await unitOfWork.Organization.ExistsAsync(
                e => e.Id == request.InterviewerEmployeeId && e.TenantId == tenantId, ct))
            throw new NotFoundException("Interviewer not found");

        var interview = new Interview
        {
            TenantId = tenantId,
            ApplicationId = application.Id,
            Round = request.Round < 1 ? 1 : request.Round,
            Type = string.IsNullOrWhiteSpace(request.Type) ? "Technical" : request.Type.Trim(),
            ScheduledAt = request.ScheduledAt,
            DurationMinutes = request.DurationMinutes <= 0 ? 45 : request.DurationMinutes,
            InterviewerEmployeeId = request.InterviewerEmployeeId,
            Mode = request.Mode,
            MeetingLink = request.MeetingLink,
            Status = InterviewStatus.Scheduled,
            Notes = request.Notes
        };

        await unitOfWork.Recruitment.Interviews.AddAsync(interview, ct);

        application.Stage = ApplicationStage.Interview;
        application.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);

        var interviewer = await EmployeeNameAsync(tenantId, request.InterviewerEmployeeId, ct);

        return interview.ToDto(
            application.Candidate?.FullName ?? string.Empty,
            application.JobPosting?.Title ?? string.Empty,
            interviewer);
    }

    public async Task<InterviewDto> UpdateInterviewStatusAsync(Guid id, InterviewStatus status, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var interview = await unitOfWork.Recruitment.Interviews.Query(false)
            .FirstOrDefaultAsync(i => i.Id == id && i.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Interview not found");

        interview.Status = status;
        interview.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);

        var application = await unitOfWork.Recruitment.Applications.Query()
            .Include(a => a.JobPosting)
            .Include(a => a.Candidate)
            .FirstAsync(a => a.Id == interview.ApplicationId, ct);

        var interviewer = await EmployeeNameAsync(tenantId, interview.InterviewerEmployeeId, ct);

        return interview.ToDto(
            application.Candidate?.FullName ?? string.Empty,
            application.JobPosting?.Title ?? string.Empty,
            interviewer);
    }

    public async Task<InterviewFeedbackDto> AddFeedbackAsync(
        Guid interviewId, SubmitInterviewFeedbackRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var interview = await unitOfWork.Recruitment.Interviews.Query()
            .FirstOrDefaultAsync(i => i.Id == interviewId && i.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Interview not found");

        if (request.Rating is < 1 or > 5)
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["rating"] = ["Rating must be between 1 and 5"]
            });

        var feedback = new InterviewFeedback
        {
            TenantId = tenantId,
            InterviewId = interviewId,
            InterviewerEmployeeId = interview.InterviewerEmployeeId,
            Rating = request.Rating,
            Strengths = request.Strengths,
            Weaknesses = request.Weaknesses,
            Recommendation = request.Recommendation,
            SubmittedAt = clock.UtcNow
        };

        await unitOfWork.Recruitment.InterviewFeedbacks.AddAsync(feedback, ct);

        if (interview.Status == InterviewStatus.Scheduled)
            interview.Status = InterviewStatus.Completed;

        await unitOfWork.SaveChangesAsync(ct);

        var interviewer = await EmployeeNameAsync(tenantId, feedback.InterviewerEmployeeId, ct);
        return feedback.ToDto(interviewer);
    }

    public async Task<IReadOnlyList<InterviewFeedbackDto>> GetFeedbackAsync(Guid interviewId, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var feedback = await unitOfWork.Recruitment.InterviewFeedbacks.Query()
            .Where(f => f.TenantId == tenantId && f.InterviewId == interviewId)
            .OrderByDescending(f => f.SubmittedAt)
            .ToListAsync(ct);

        var names = await EmployeeNamesAsync(
            feedback.Select(f => f.InterviewerEmployeeId), ct);

        return feedback.Select(f => f.ToDto(names.GetValueOrDefault(f.InterviewerEmployeeId) ?? string.Empty)).ToList();
    }

    // ------------------------------------------------------------ offers

    public async Task<PagedResult<OfferDto>> GetOffersAsync(PageQuery query, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var offers = unitOfWork.Recruitment.Offers.Query()
            .Where(o => o.TenantId == tenantId)
            .Include(o => o.Candidate)
            .Include(o => o.Application!).ThenInclude(a => a.JobPosting);

        var paged = await offers
            .OrderByDescending(o => o.CreatedAt)
            .ToPagedResultAsync(query.Page, query.PageSize, ct);

        return paged.Map(o => o.ToDto());
    }

    public async Task<OfferDto> GetOfferAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var offer = await FindOfferAsync(tenantId, id, ct);
        return offer.ToDto();
    }

    public async Task<OfferDto> CreateOfferAsync(CreateOfferRequest request, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();

        var application = await unitOfWork.Recruitment.Applications.Query(false)
            .FirstOrDefaultAsync(a => a.Id == request.ApplicationId && a.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Application not found");

        if (await unitOfWork.Recruitment.Offers.ExistsAsync(
                o => o.TenantId == tenantId && o.ApplicationId == application.Id &&
                     o.Status != OfferStatus.Declined && o.Status != OfferStatus.Expired, ct))
            throw new ConflictException("An active offer already exists for this application");

        var offer = new Offer
        {
            TenantId = tenantId,
            ApplicationId = application.Id,
            CandidateId = application.CandidateId,
            Position = request.Position.Trim(),
            Salary = request.Salary,
            Currency = string.IsNullOrWhiteSpace(request.Currency) ? "USD" : request.Currency.Trim().ToUpperInvariant(),
            JoiningDate = request.JoiningDate,
            Status = OfferStatus.Draft,
            Benefits = request.Benefits,
            ExpiresAt = request.ExpiresAt
        };

        await unitOfWork.Recruitment.Offers.AddAsync(offer, ct);

        if (application.Stage is ApplicationStage.Interview or ApplicationStage.Screening)
        {
            application.Stage = ApplicationStage.Offer;
            application.UpdatedAt = clock.UtcNow;
        }

        await unitOfWork.SaveChangesAsync(ct);

        var created = await FindOfferAsync(tenantId, offer.Id, ct);
        return created.ToDto();
    }

    public async Task<OfferDto> SendOfferAsync(Guid id, CancellationToken ct = default)
    {
        var tenantId = currentUser.RequireTenantId();
        var offer = await FindOfferAsync(tenantId, id, ct, tracked: true);

        if (offer.Status != OfferStatus.Draft)
            throw new BusinessRuleException("Only draft offers can be sent");

        offer.Status = OfferStatus.Sent;
        offer.SentAt = clock.UtcNow;
        offer.UpdatedAt = clock.UtcNow;

        await unitOfWork.SaveChangesAsync(ct);
        return offer.ToDto();
    }

    public async Task<OfferDto> RespondToOfferAsync(string token, bool accept, CancellationToken ct = default)
    {
        var offer = await unitOfWork.Recruitment.Offers.Query(false)
            .Include(o => o.Candidate)
            .Include(o => o.Application!).ThenInclude(a => a.JobPosting)
            .FirstOrDefaultAsync(o => o.Token == token, ct)
            ?? throw new NotFoundException("Offer not found");

        if (offer.Status != OfferStatus.Sent)
            throw new BusinessRuleException("This offer is no longer awaiting a response");

        if (offer.ExpiresAt is { } expiresAt && expiresAt < clock.UtcNow)
        {
            offer.Status = OfferStatus.Expired;
            offer.UpdatedAt = clock.UtcNow;
            await unitOfWork.SaveChangesAsync(ct);
            throw new BusinessRuleException("This offer has expired");
        }

        offer.Status = accept ? OfferStatus.Accepted : OfferStatus.Declined;
        offer.RespondedAt = clock.UtcNow;
        offer.UpdatedAt = clock.UtcNow;

        var application = await unitOfWork.Recruitment.Applications.Query(false)
            .FirstOrDefaultAsync(a => a.Id == offer.ApplicationId, ct);

        if (application is not null)
        {
            application.Stage = accept ? ApplicationStage.Hired : ApplicationStage.Rejected;
            if (!accept)
                application.RejectionReason = "Offer declined by candidate";
            application.UpdatedAt = clock.UtcNow;
        }

        await unitOfWork.SaveChangesAsync(ct);
        return offer.ToDto();
    }

    // ------------------------------------------------------------ public careers

    public async Task<IReadOnlyList<PublicJobDto>> GetPublicJobsAsync(string tenantSlug, CancellationToken ct = default)
    {
        var tenant = await unitOfWork.Platform.GetBySlugAsync(NormalizeSlug(tenantSlug), ct)
            ?? throw new NotFoundException("Company not found");

        var jobs = await unitOfWork.Recruitment.Query()
            .Where(j => j.TenantId == tenant.Id && j.Status == JobPostingStatus.Published)
            .OrderByDescending(j => j.PublishedAt)
            .ToListAsync(ct);

        return jobs.Select(j => j.ToPublicDto(tenant.CompanyName)).ToList();
    }

    public async Task<PublicJobDto> GetPublicJobAsync(string tenantSlug, string jobSlug, CancellationToken ct = default)
    {
        var tenant = await unitOfWork.Platform.GetBySlugAsync(NormalizeSlug(tenantSlug), ct)
            ?? throw new NotFoundException("Company not found");

        var job = await unitOfWork.Recruitment.Query()
            .Where(j => j.TenantId == tenant.Id &&
                        j.Status == JobPostingStatus.Published &&
                        j.Slug.ToLower() == jobSlug.Trim().ToLowerInvariant())
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Job posting not found");

        return job.ToPublicDto(tenant.CompanyName);
    }

    public async Task<ApplicationDto> ApplyPublicAsync(string tenantSlug, ApplyToJobRequest request, CancellationToken ct = default)
    {
        var tenant = await unitOfWork.Platform.GetBySlugAsync(NormalizeSlug(tenantSlug), ct)
            ?? throw new NotFoundException("Company not found");

        var jobExists = await unitOfWork.Recruitment.ExistsAsync(
            j => j.Id == request.JobPostingId && j.TenantId == tenant.Id && j.Status == JobPostingStatus.Published, ct);

        if (!jobExists)
            throw new NotFoundException("Job posting not found");

        return await CreateApplicationAsync(tenant.Id, request, ct);
    }

    public async Task<PublicOfferDto> GetPublicOfferAsync(string token, CancellationToken ct = default)
    {
        var offer = await unitOfWork.Recruitment.Offers.Query()
            .Where(o => o.Token == token)
            .Include(o => o.Candidate)
            .Include(o => o.Application!).ThenInclude(a => a.JobPosting)
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Offer not found");

        var tenant = await unitOfWork.Platform.FindAsync(offer.TenantId, ct);

        return new PublicOfferDto(
            tenant?.CompanyName ?? string.Empty,
            offer.Candidate?.FullName ?? string.Empty,
            offer.Position,
            offer.Salary,
            offer.Currency,
            offer.JoiningDate,
            offer.Status.ToString(),
            offer.ExpiresAt,
            offer.Benefits);
    }

    // ------------------------------------------------------------ helpers

    private async Task<ApplicationDto> CreateApplicationAsync(Guid tenantId, ApplyToJobRequest request, CancellationToken ct)
    {
        var job = await unitOfWork.Recruitment.Query()
            .FirstOrDefaultAsync(j => j.Id == request.JobPostingId && j.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Job posting not found");

        if (job.Status is JobPostingStatus.Closed or JobPostingStatus.Archived)
            throw new BusinessRuleException("This job posting is no longer accepting applications");

        var email = request.Email.Trim().ToLowerInvariant();

        var candidate = await unitOfWork.Recruitment.Candidates.Query()
            .FirstOrDefaultAsync(c => c.TenantId == tenantId && c.Email.ToLower() == email, ct);

        if (candidate is null)
        {
            candidate = new Candidate
            {
                TenantId = tenantId,
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Email = email,
                Phone = request.Phone.Trim(),
                ResumeUrl = request.ResumeUrl,
                LinkedInUrl = request.LinkedInUrl,
                Source = "Careers Page",
                ExperienceYears = request.ExperienceYears,
                CurrentCtc = request.CurrentCtc,
                ExpectedCtc = request.ExpectedCtc
            };
            await unitOfWork.Recruitment.Candidates.AddAsync(candidate, ct);
        }
        else
        {
            candidate.Phone = request.Phone.Trim();
            candidate.ResumeUrl = request.ResumeUrl ?? candidate.ResumeUrl;
            candidate.LinkedInUrl = request.LinkedInUrl ?? candidate.LinkedInUrl;
            candidate.UpdatedAt = clock.UtcNow;
        }

        var existingApplication = await unitOfWork.Recruitment.Applications.Query(false)
            .FirstOrDefaultAsync(a => a.TenantId == tenantId &&
                                      a.JobPostingId == job.Id &&
                                      a.CandidateId == candidate.Id, ct);

        if (existingApplication is not null)
            throw new ConflictException("You have already applied for this role");

        var application = new JobApplication
        {
            TenantId = tenantId,
            JobPostingId = job.Id,
            CandidateId = candidate.Id,
            Stage = ApplicationStage.Applied,
            AppliedAt = clock.UtcNow,
            CoverLetter = request.CoverLetter
        };

        await unitOfWork.Recruitment.Applications.AddAsync(application, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return await MapApplicationAsync(tenantId, application.Id, ct);
    }

    private async Task<ApplicationDto> MapApplicationAsync(Guid tenantId, Guid id, CancellationToken ct)
    {
        var application = await unitOfWork.Recruitment.Applications.Query()
            .Where(a => a.Id == id && a.TenantId == tenantId)
            .Include(a => a.JobPosting)
            .Include(a => a.Candidate)
            .FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException("Application not found");

        return application.ToDto();
    }

    private static JobPostingDto MapJob(JobPosting job, string? departmentName, int applicationCount)
    {
        var dto = job.ToDto(applicationCount);
        return dto with { DepartmentName = departmentName };
    }

    private async Task<string> UniqueSlugAsync(Guid tenantId, string title, CancellationToken ct)
    {
        var baseSlug = new string(title.Trim().ToLowerInvariant()
            .Select(ch => char.IsLetterOrDigit(ch) ? ch : '-')
            .ToArray());

        while (baseSlug.Contains("--"))
            baseSlug = baseSlug.Replace("--", "-");

        baseSlug = baseSlug.Trim('-');
        if (string.IsNullOrWhiteSpace(baseSlug))
            baseSlug = "job";

        var slug = baseSlug;
        var suffix = 1;

        while (await unitOfWork.Recruitment.ExistsAsync(
                   j => j.TenantId == tenantId && j.Slug == slug, ct))
        {
            suffix++;
            slug = $"{baseSlug}-{suffix}";
        }

        return slug;
    }

    private static string NormalizeSlug(string slug) => slug.Trim().ToLowerInvariant();

    private async Task<JobRequisition> FindRequisitionAsync(Guid tenantId, Guid id, CancellationToken ct, bool tracked = false)
    {
        var query = tracked ? unitOfWork.Recruitment.Requisitions.Query(false) : unitOfWork.Recruitment.Requisitions.Query();

        return await query.FirstOrDefaultAsync(r => r.Id == id && r.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Job requisition not found");
    }

    private async Task<JobPosting> FindJobAsync(Guid tenantId, Guid id, CancellationToken ct, bool tracked = false)
    {
        var query = tracked ? unitOfWork.Recruitment.Query(false) : unitOfWork.Recruitment.Query();

        return await query.FirstOrDefaultAsync(j => j.Id == id && j.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Job posting not found");
    }

    private async Task<Candidate> FindCandidateAsync(Guid id, CancellationToken ct, bool tracked = false)
    {
        var tenantId = currentUser.RequireTenantId();
        var query = tracked ? unitOfWork.Recruitment.Candidates.Query(false) : unitOfWork.Recruitment.Candidates.Query();

        return await query.FirstOrDefaultAsync(c => c.Id == id && c.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Candidate not found");
    }

    private async Task<Offer> FindOfferAsync(Guid tenantId, Guid id, CancellationToken ct, bool tracked = false)
    {
        var query = tracked
            ? unitOfWork.Recruitment.Offers.Query(false)
            : unitOfWork.Recruitment.Offers.Query();

        return await query
            .Include(o => o.Candidate)
            .Include(o => o.Application!).ThenInclude(a => a.JobPosting)
            .FirstOrDefaultAsync(o => o.Id == id && o.TenantId == tenantId, ct)
            ?? throw new NotFoundException("Offer not found");
    }

    private async Task<Dictionary<Guid, string>> DepartmentNamesAsync(Guid tenantId, CancellationToken ct) =>
        await unitOfWork.Organization.Departments.Query()
            .Where(d => d.TenantId == tenantId)
            .Select(d => new { d.Id, d.Name })
            .ToDictionaryAsync(d => d.Id, d => d.Name, ct);

    private async Task<Dictionary<Guid, int>> ApplicationCountsAsync(
        Guid tenantId, IEnumerable<Guid> jobIds, CancellationToken ct)
    {
        var distinct = jobIds.Distinct().ToList();
        if (distinct.Count == 0)
            return [];

        return await unitOfWork.Recruitment.Applications.Query()
            .Where(a => a.TenantId == tenantId && distinct.Contains(a.JobPostingId))
            .GroupBy(a => a.JobPostingId)
            .Select(g => new { JobPostingId = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.JobPostingId, x => x.Count, ct);
    }

    private async Task<Dictionary<Guid, string>> EmployeeNamesAsync(IEnumerable<Guid> ids, CancellationToken ct)
    {
        var distinct = ids.Distinct().ToList();
        if (distinct.Count == 0)
            return [];

        return await unitOfWork.Organization.Query()
            .Where(e => distinct.Contains(e.Id))
            .Select(e => new { e.Id, e.FirstName, e.LastName })
            .ToDictionaryAsync(e => e.Id, e => (e.FirstName + " " + e.LastName).Trim(), ct);
    }

    private async Task<string> EmployeeNameAsync(Guid tenantId, Guid employeeId, CancellationToken ct)
    {
        var names = await EmployeeNamesAsync([employeeId], ct);
        return names.GetValueOrDefault(employeeId) ?? string.Empty;
    }

    private async Task<InterviewContext> InterviewContextAsync(
        Guid tenantId, IEnumerable<Guid> applicationIds, CancellationToken ct)
    {
        var distinct = applicationIds.Distinct().ToList();

        var applications = await unitOfWork.Recruitment.Applications.Query()
            .Where(a => a.TenantId == tenantId && distinct.Contains(a.Id))
            .Include(a => a.JobPosting)
            .Include(a => a.Candidate)
            .ToListAsync(ct);

        var candidates = applications.ToDictionary(a => a.Id, a => a.Candidate?.FullName ?? string.Empty);
        var jobs = applications.ToDictionary(a => a.Id, a => a.JobPosting?.Title ?? string.Empty);

        var interviews = await unitOfWork.Recruitment.Interviews.Query()
            .Where(i => i.TenantId == tenantId && distinct.Contains(i.ApplicationId))
            .Select(i => i.InterviewerEmployeeId)
            .Distinct()
            .ToListAsync(ct);

        var employees = await EmployeeNamesAsync(interviews, ct);
        return new InterviewContext(candidates, jobs, employees);
    }

    private async Task EnsureDepartmentAsync(Guid tenantId, Guid departmentId, CancellationToken ct)
    {
        if (!await unitOfWork.Organization.Departments.ExistsAsync(d => d.Id == departmentId && d.TenantId == tenantId, ct))
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["departmentId"] = ["Department was not found in this workspace"]
            });
    }

    private async Task EnsureDesignationAsync(Guid tenantId, Guid? designationId, CancellationToken ct)
    {
        if (designationId is not { } id)
            return;

        if (!await unitOfWork.Organization.Designations.ExistsAsync(d => d.Id == id && d.TenantId == tenantId, ct))
            throw new AppValidationException(new Dictionary<string, string[]>
            {
                ["designationId"] = ["Designation was not found in this workspace"]
            });
    }

    private sealed record InterviewContext(
        Dictionary<Guid, string> Candidates,
        Dictionary<Guid, string> Jobs,
        Dictionary<Guid, string> Employees);
}
