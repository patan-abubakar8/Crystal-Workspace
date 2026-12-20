using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Domain.Entities;
using CrystalSpace.Infrastructure.Persistence;

namespace CrystalSpace.Infrastructure.Repositories;

/// <summary>Project module: projects, members, tasks, time logs and budget adjustments.</summary>
public sealed class ProjectRepository(ApplicationDbContext context)
    : Repository<Project>(context), IProjectRepository
{
    public IRepository<ProjectTypeOption> TypeOptions { get; } = new Repository<ProjectTypeOption>(context);
    public IRepository<ProjectMember> Members { get; } = new Repository<ProjectMember>(context);
    public IRepository<TaskItem> Tasks { get; } = new Repository<TaskItem>(context);
    public IRepository<ProjectBudgetAdjustment> BudgetAdjustments { get; } = new Repository<ProjectBudgetAdjustment>(context);
    public IRepository<TimeLog> TimeLogs { get; } = new Repository<TimeLog>(context);
    public IRepository<ProjectMilestone> Milestones { get; } = new Repository<ProjectMilestone>(context);
    public IRepository<ProjectUpdate> Updates { get; } = new Repository<ProjectUpdate>(context);
    public IRepository<ClientRequirement> Requirements { get; } = new Repository<ClientRequirement>(context);
    public IRepository<ClientFeedback> Feedback { get; } = new Repository<ClientFeedback>(context);
    public IRepository<ProjectDocumentLink> Documents { get; } = new Repository<ProjectDocumentLink>(context);
    public IRepository<ProjectActivity> Activities { get; } = new Repository<ProjectActivity>(context);
    public IRepository<CustomerContact> CustomerContacts { get; } = new Repository<CustomerContact>(context);
    public IRepository<CustomerPortalUser> CustomerPortalUsers { get; } = new Repository<CustomerPortalUser>(context);
}
