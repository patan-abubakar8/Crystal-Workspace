using CrystalSpace.Application.Interfaces.Persistence;
using CrystalSpace.Domain.Entities;
using CrystalSpace.Infrastructure.Persistence;

namespace CrystalSpace.Infrastructure.Repositories;

/// <summary>Project module: projects, members, tasks, time logs and budget adjustments.</summary>
public sealed class ProjectRepository(ApplicationDbContext context)
    : Repository<Project>(context), IProjectRepository
{
    public IRepository<ProjectMember> Members { get; } = new Repository<ProjectMember>(context);
    public IRepository<TaskItem> Tasks { get; } = new Repository<TaskItem>(context);
    public IRepository<ProjectBudgetAdjustment> BudgetAdjustments { get; } = new Repository<ProjectBudgetAdjustment>(context);
    public IRepository<TimeLog> TimeLogs { get; } = new Repository<TimeLog>(context);
}
