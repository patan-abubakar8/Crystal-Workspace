using CrystalSpace.Domain.Common;
using CrystalSpace.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CrystalSpace.Infrastructure.Persistence;

/// <summary>
/// Single EF Core context for the workspace database. Every entity is reached
/// through the unit of work; services never see this type directly.
/// </summary>
public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<PasswordResetToken> PasswordResetTokens => Set<PasswordResetToken>();
    public DbSet<IpAllowlistEntry> IpAllowlist => Set<IpAllowlistEntry>();
    public DbSet<LoginAudit> LoginAudits => Set<LoginAudit>();

    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<Tenant> Tenants => Set<Tenant>();
    public DbSet<Subscription> Subscriptions => Set<Subscription>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<OnboardingRequest> OnboardingRequests => Set<OnboardingRequest>();
    public DbSet<SupportTicket> SupportTickets => Set<SupportTicket>();
    public DbSet<TicketMessage> TicketMessages => Set<TicketMessage>();

    public DbSet<Department> Departments => Set<Department>();
    public DbSet<DepartmentHistory> DepartmentHistory => Set<DepartmentHistory>();
    public DbSet<DepartmentTransfer> DepartmentTransfers => Set<DepartmentTransfer>();
    public DbSet<Designation> Designations => Set<Designation>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<EmployeeDocument> EmployeeDocuments => Set<EmployeeDocument>();
    public DbSet<EmergencyContact> EmergencyContacts => Set<EmergencyContact>();
    public DbSet<OrganizationalUnit> OrganizationalUnits => Set<OrganizationalUnit>();
    public DbSet<EmployeeAssignment> EmployeeAssignments => Set<EmployeeAssignment>();
    public DbSet<ReportingRelationship> ReportingRelationships => Set<ReportingRelationship>();
    public DbSet<EmployeeHistory> EmployeeHistory => Set<EmployeeHistory>();
    public DbSet<EmployeeDraft> EmployeeDrafts => Set<EmployeeDraft>();
    public DbSet<EmployeeChecklist> EmployeeChecklists => Set<EmployeeChecklist>();
    public DbSet<EmployeeChecklistTask> EmployeeChecklistTasks => Set<EmployeeChecklistTask>();

    public DbSet<AttendancePolicy> AttendancePolicies => Set<AttendancePolicy>();
    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();
    public DbSet<RegularizationRequest> RegularizationRequests => Set<RegularizationRequest>();

    public DbSet<LeaveType> LeaveTypes => Set<LeaveType>();
    public DbSet<LeavePolicy> LeavePolicies => Set<LeavePolicy>();
    public DbSet<LeavePolicyAssignment> LeavePolicyAssignments => Set<LeavePolicyAssignment>();
    public DbSet<LeaveBalance> LeaveBalances => Set<LeaveBalance>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();

    public DbSet<SalaryStructure> SalaryStructures => Set<SalaryStructure>();
    public DbSet<PayrollRun> PayrollRuns => Set<PayrollRun>();
    public DbSet<Payslip> Payslips => Set<Payslip>();

    public DbSet<AssetCategory> AssetCategories => Set<AssetCategory>();
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<AssetAssignment> AssetAssignments => Set<AssetAssignment>();
    public DbSet<AssetRequest> AssetRequests => Set<AssetRequest>();

    public DbSet<ExpenseCategory> ExpenseCategories => Set<ExpenseCategory>();
    public DbSet<Expense> Expenses => Set<Expense>();

    public DbSet<JobRequisition> JobRequisitions => Set<JobRequisition>();
    public DbSet<JobPosting> JobPostings => Set<JobPosting>();
    public DbSet<Candidate> Candidates => Set<Candidate>();
    public DbSet<JobApplication> JobApplications => Set<JobApplication>();
    public DbSet<Interview> Interviews => Set<Interview>();
    public DbSet<InterviewFeedback> InterviewFeedbacks => Set<InterviewFeedback>();
    public DbSet<Offer> Offers => Set<Offer>();

    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectTypeOption> ProjectTypeOptions => Set<ProjectTypeOption>();
    public DbSet<ProjectMember> ProjectMembers => Set<ProjectMember>();
    public DbSet<TaskItem> TaskItems => Set<TaskItem>();
    public DbSet<ProjectBudgetAdjustment> ProjectBudgetAdjustments => Set<ProjectBudgetAdjustment>();
    public DbSet<TimeLog> TimeLogs => Set<TimeLog>();
    public DbSet<ProjectMilestone> ProjectMilestones => Set<ProjectMilestone>();
    public DbSet<ProjectUpdate> ProjectUpdates => Set<ProjectUpdate>();
    public DbSet<ClientRequirement> ClientRequirements => Set<ClientRequirement>();
    public DbSet<ClientFeedback> ClientFeedbacks => Set<ClientFeedback>();
    public DbSet<ProjectDocumentLink> ProjectDocumentLinks => Set<ProjectDocumentLink>();
    public DbSet<ProjectActivity> ProjectActivities => Set<ProjectActivity>();
    public DbSet<CustomerContact> CustomerContacts => Set<CustomerContact>();
    public DbSet<CustomerPortalUser> CustomerPortalUsers => Set<CustomerPortalUser>();

    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Announcement> Announcements => Set<Announcement>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);

        ApplicationDbContextConfigurations.Apply(modelBuilder);
        ConfigureEnumsAsStrings(modelBuilder);
        ApplySoftDeleteFilters(modelBuilder);

        base.OnModelCreating(modelBuilder);
    }

    private static void ConfigureEnumsAsStrings(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            foreach (var property in entityType.GetProperties())
            {
                var clrType = property.ClrType;
                var enumType = Nullable.GetUnderlyingType(clrType) ?? clrType;

                if (!enumType.IsEnum)
                    continue;

                property.SetProviderClrType(typeof(string));
            }
        }
    }

    private static void ApplySoftDeleteFilters(ModelBuilder modelBuilder)
    {
        foreach (var entityType in modelBuilder.Model.GetEntityTypes())
        {
            if (!typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
                continue;

            var parameter = System.Linq.Expressions.Expression.Parameter(entityType.ClrType, "entity");
            var body = System.Linq.Expressions.Expression.Not(
                System.Linq.Expressions.Expression.Property(
                    parameter, nameof(BaseEntity.IsDeleted)));

            modelBuilder.Entity(entityType.ClrType)
                .HasQueryFilter(System.Linq.Expressions.Expression.Lambda(body, parameter));
        }
    }
}
