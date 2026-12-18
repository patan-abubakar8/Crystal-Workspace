using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Enums;

namespace CrystalSpace.Domain.Entities;

public class Project : TenantEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string? ClientName { get; set; }
    public Guid? CustomerId { get; set; }
    public string? Description { get; set; }
    public Priority Priority { get; set; } = Priority.Medium;
    public string ProjectType { get; set; } = "Fixed";
    public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public DateOnly? EndDate { get; set; }
    public ProjectStatus Status { get; set; } = ProjectStatus.Draft;
    public double BudgetedHours { get; set; }
    public double BillableHoursBudget { get; set; }
    public decimal? BudgetAmount { get; set; }
    public decimal? HourlyRate { get; set; }
    public Guid? ManagerEmployeeId { get; set; }
    public Guid? DepartmentId { get; set; }
    public string Currency { get; set; } = "USD";
    public bool ClientPortalEnabled { get; set; }
    public bool ClientApprovalRequired { get; set; }
    public double ProgressPercent { get; set; }
    public string ProgressMethod { get; set; } = "TaskDerived";
}
