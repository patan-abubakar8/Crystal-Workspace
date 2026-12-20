using CrystalSpace.Domain.Entities;

namespace CrystalSpace.Application.Interfaces.Persistence;

public interface IIdentityRepository : IRepository<User>
{
    IRepository<Role> Roles { get; }
    IRepository<Permission> Permissions { get; }
    IRepository<RolePermission> RolePermissions { get; }
    IRepository<RefreshToken> RefreshTokens { get; }
    IRepository<PasswordResetToken> PasswordResetTokens { get; }
    IRepository<IpAllowlistEntry> IpAllowlist { get; }
    IRepository<LoginAudit> LoginAudits { get; }

    Task<User?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
    Task<User?> GetWithRoleAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<string>> GetPermissionKeysAsync(Guid roleId, CancellationToken cancellationToken = default);
    Task<Role?> GetRoleByNameAsync(Guid tenantId, string name, CancellationToken cancellationToken = default);
}

public interface IPlatformRepository : IRepository<Tenant>
{
    IRepository<Plan> Plans { get; }
    IRepository<Subscription> Subscriptions { get; }
    IRepository<Payment> Payments { get; }
    IRepository<OnboardingRequest> OnboardingRequests { get; }
    IRepository<SupportTicket> SupportTickets { get; }
    IRepository<TicketMessage> TicketMessages { get; }

    Task<Tenant?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<bool> SlugExistsAsync(string slug, CancellationToken cancellationToken = default);
}

public interface IOrganizationRepository : IRepository<Employee>
{
    IRepository<Department> Departments { get; }
    IRepository<DepartmentHistory> DepartmentHistory { get; }
    IRepository<DepartmentTransfer> DepartmentTransfers { get; }
    IRepository<Designation> Designations { get; }
    IRepository<EmployeeDocument> Documents { get; }
    IRepository<EmergencyContact> EmergencyContacts { get; }
    IRepository<OrganizationalUnit> OrganizationalUnits { get; }
    IRepository<EmployeeAssignment> Assignments { get; }
    IRepository<ReportingRelationship> ReportingRelationships { get; }
    IRepository<EmployeeHistory> History { get; }
    IRepository<EmployeeDraft> Drafts { get; }
    IRepository<EmployeeChecklist> Checklists { get; }
    IRepository<EmployeeChecklistTask> ChecklistTasks { get; }

    Task<Employee?> GetByEmailAsync(Guid tenantId, string email, CancellationToken cancellationToken = default);
    Task<Employee?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Employee?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<List<Employee>> GetByDepartmentAsync(Guid tenantId, Guid departmentId, CancellationToken cancellationToken = default);
    Task<bool> EmployeeCodeExistsAsync(Guid tenantId, string code, CancellationToken cancellationToken = default);
    IQueryable<Employee> QueryWithDepartment();
}

public interface IAttendanceRepository : IRepository<AttendanceRecord>
{
    IRepository<AttendancePolicy> Policies { get; }
    IRepository<RegularizationRequest> Regularizations { get; }

    Task<AttendanceRecord?> GetForDayAsync(Guid employeeId, DateOnly date, CancellationToken cancellationToken = default);
    Task<List<AttendanceRecord>> GetRangeAsync(Guid employeeId, DateOnly from, DateOnly to, CancellationToken cancellationToken = default);
}

public interface ILeaveRepository : IRepository<LeaveRequest>
{
    IRepository<LeaveType> Types { get; }
    IRepository<LeavePolicy> Policies { get; }
    IRepository<LeavePolicyAssignment> PolicyAssignments { get; }
    IRepository<LeaveBalance> Balances { get; }

    Task<LeaveBalance?> GetBalanceAsync(Guid employeeId, Guid leaveTypeId, int year, CancellationToken cancellationToken = default);
}

public interface IPayrollRepository : IRepository<SalaryStructure>
{
    IRepository<PayrollRun> Runs { get; }
    IRepository<Payslip> Payslips { get; }

    Task<SalaryStructure?> GetActiveStructureAsync(Guid employeeId, CancellationToken cancellationToken = default);
}

public interface IAssetRepository : IRepository<Asset>
{
    IRepository<AssetCategory> Categories { get; }
    IRepository<AssetAssignment> Assignments { get; }
    IRepository<AssetRequest> Requests { get; }
}

public interface IExpenseRepository : IRepository<Expense>
{
    IRepository<ExpenseCategory> Categories { get; }
}

public interface IRecruitmentRepository : IRepository<JobPosting>
{
    IRepository<JobRequisition> Requisitions { get; }
    IRepository<Candidate> Candidates { get; }
    IRepository<JobApplication> Applications { get; }
    IRepository<Interview> Interviews { get; }
    IRepository<InterviewFeedback> InterviewFeedbacks { get; }
    IRepository<Offer> Offers { get; }

    Task<JobPosting?> GetPublicPostingAsync(string tenantSlug, Guid jobId, CancellationToken cancellationToken = default);
}

public interface IProjectRepository : IRepository<Project>
{
    IRepository<ProjectTypeOption> TypeOptions { get; }
    IRepository<ProjectMember> Members { get; }
    IRepository<TaskItem> Tasks { get; }
    IRepository<ProjectBudgetAdjustment> BudgetAdjustments { get; }
    IRepository<TimeLog> TimeLogs { get; }
    IRepository<ProjectMilestone> Milestones { get; }
    IRepository<ProjectUpdate> Updates { get; }
    IRepository<ClientRequirement> Requirements { get; }
    IRepository<ClientFeedback> Feedback { get; }
    IRepository<ProjectDocumentLink> Documents { get; }
    IRepository<ProjectActivity> Activities { get; }
    IRepository<CustomerContact> CustomerContacts { get; }
    IRepository<CustomerPortalUser> CustomerPortalUsers { get; }
}

public interface ICommunicationRepository : IRepository<Announcement>
{
    IRepository<Notification> Notifications { get; }
    IRepository<Customer> Customers { get; }
}

/// <summary>Read-side repository used by dashboard and report services.</summary>
public interface IAnalyticsRepository
{
    IQueryable<Employee> Employees { get; }
    IQueryable<Department> Departments { get; }
    IQueryable<AttendanceRecord> Attendance { get; }
    IQueryable<LeaveRequest> Leaves { get; }
    IQueryable<Expense> Expenses { get; }
    IQueryable<Asset> Assets { get; }
    IQueryable<JobApplication> Applications { get; }
    IQueryable<JobPosting> JobPostings { get; }
    IQueryable<Payslip> Payslips { get; }
    IQueryable<PayrollRun> PayrollRuns { get; }
    IQueryable<TaskItem> Tasks { get; }
    IQueryable<Project> Projects { get; }
}
