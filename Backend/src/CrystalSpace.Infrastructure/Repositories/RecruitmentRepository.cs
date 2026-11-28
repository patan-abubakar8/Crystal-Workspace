using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Domain.Entities;
using CrystalSpace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CrystalSpace.Infrastructure.Repositories;

/// <summary>Recruitment module: requisitions, postings, candidates, interviews and offers.</summary>
public sealed class RecruitmentRepository(ApplicationDbContext context)
    : Repository<JobPosting>(context), IRecruitmentRepository
{
    public IRepository<JobRequisition> Requisitions { get; } = new Repository<JobRequisition>(context);
    public IRepository<Candidate> Candidates { get; } = new Repository<Candidate>(context);
    public IRepository<JobApplication> Applications { get; } = new Repository<JobApplication>(context);
    public IRepository<Interview> Interviews { get; } = new Repository<Interview>(context);
    public IRepository<InterviewFeedback> InterviewFeedbacks { get; } = new Repository<InterviewFeedback>(context);
    public IRepository<Offer> Offers { get; } = new Repository<Offer>(context);

    public Task<JobPosting?> GetPublicPostingAsync(
        string tenantSlug, Guid jobId, CancellationToken cancellationToken = default)
    {
        var normalized = tenantSlug.Trim().ToLowerInvariant();

        return (from job in Context.JobPostings.AsNoTracking()
                join tenant in Context.Tenants on job.TenantId equals tenant.Id
                where tenant.Slug.ToLower() == normalized && job.Id == jobId
                select job)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
