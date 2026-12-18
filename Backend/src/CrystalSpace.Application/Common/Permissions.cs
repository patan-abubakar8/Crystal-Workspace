namespace CrystalSpace.Application.Common;

public sealed record PermissionDefinition(string Key, string Module, string Action, string Description);

/// <summary>
/// Single source of truth for permission keys. Seeded into the database and
/// enforced through <c>[RequirePermission]</c> on controllers.
/// </summary>
public static class PermissionCatalog
{
    public const string DashboardView = "dashboard.view";

    public const string EmployeesView = "employees.view";
    public const string EmployeesCreate = "employees.create";
    public const string EmployeesUpdate = "employees.update";
    public const string EmployeesDelete = "employees.delete";
    public const string EmployeesExport = "employees.export";
    public const string EmployeesImport = "employees.import";
    public const string EmployeesArchive = "employees.archive";

    public const string DepartmentsView = "departments.view";
    public const string DepartmentsManage = "departments.manage";
    public const string DepartmentsArchive = "departments.archive";
    public const string DepartmentsExport = "departments.export";

    public const string DesignationsView = "designations.view";
    public const string DesignationsManage = "designations.manage";

    public const string OrganizationView = "organization.view";
    public const string OrganizationManage = "organization.manage";

    public const string AttendanceView = "attendance.view";
    public const string AttendanceClock = "attendance.clock";
    public const string AttendanceManage = "attendance.manage";
    public const string AttendanceApprove = "attendance.approve";

    public const string LeaveView = "leave.view";
    public const string LeaveApply = "leave.apply";
    public const string LeaveApprove = "leave.approve";
    public const string LeaveManage = "leave.manage";

    public const string PayrollView = "payroll.view";
    public const string PayrollManage = "payroll.manage";
    public const string PayrollApprove = "payroll.approve";

    public const string AssetsView = "assets.view";
    public const string AssetsManage = "assets.manage";
    public const string AssetsApprove = "assets.approve";

    public const string ExpensesView = "expenses.view";
    public const string ExpensesCreate = "expenses.create";
    public const string ExpensesApprove = "expenses.approve";
    public const string ExpensesManage = "expenses.manage";

    public const string RecruitmentView = "recruitment.view";
    public const string RecruitmentManage = "recruitment.manage";
    public const string RecruitmentHire = "recruitment.hire";

    public const string ProjectsView = "projects.view";
    public const string ProjectsManage = "projects.manage";

    public const string CustomersView = "customers.view";
    public const string CustomersManage = "customers.manage";

    public const string AnnouncementsView = "announcements.view";
    public const string AnnouncementsManage = "announcements.manage";

    public const string UsersView = "users.view";
    public const string UsersManage = "users.manage";

    public const string RolesView = "roles.view";
    public const string RolesManage = "roles.manage";

    public const string SettingsView = "settings.view";
    public const string SettingsManage = "settings.manage";

    public const string ReportsView = "reports.view";

    public const string BillingView = "billing.view";
    public const string BillingManage = "billing.manage";

    public const string SupportView = "support.view";
    public const string SupportManage = "support.manage";

    public static IReadOnlyList<PermissionDefinition> All { get; } =
    [
        new(DashboardView, "dashboard", "view", "View the workspace dashboard"),

        new(EmployeesView, "employees", "view", "View employees"),
        new(EmployeesCreate, "employees", "create", "Create employees"),
        new(EmployeesUpdate, "employees", "update", "Update employees"),
        new(EmployeesDelete, "employees", "delete", "Delete employees"),
        new(EmployeesExport, "employees", "export", "Export employee data"),
        new(EmployeesImport, "employees", "import", "Import employee records from CSV"),
        new(EmployeesArchive, "employees", "archive", "Archive and restore employee records"),

        new(DepartmentsView, "departments", "view", "View departments"),
        new(DepartmentsManage, "departments", "manage", "Create, update and delete departments"),
        new(DepartmentsArchive, "departments", "archive", "Archive and restore departments"),
        new(DepartmentsExport, "departments", "export", "Export department data"),

        new(DesignationsView, "designations", "view", "View designations"),
        new(DesignationsManage, "designations", "manage", "Create, update and delete designations"),

        new(OrganizationView, "organization", "view", "View organizational structure"),
        new(OrganizationManage, "organization", "manage", "Manage organizational structure"),

        new(AttendanceView, "attendance", "view", "View attendance"),
        new(AttendanceClock, "attendance", "clock", "Clock in and out"),
        new(AttendanceManage, "attendance", "manage", "Manage attendance policies and records"),
        new(AttendanceApprove, "attendance", "approve", "Approve attendance regularization"),

        new(LeaveView, "leave", "view", "View leave requests and balances"),
        new(LeaveApply, "leave", "apply", "Apply for leave"),
        new(LeaveApprove, "leave", "approve", "Approve or reject leave requests"),
        new(LeaveManage, "leave", "manage", "Manage leave types, policies and balances"),

        new(PayrollView, "payroll", "view", "View salary structures and payslips"),
        new(PayrollManage, "payroll", "manage", "Manage salary structures and payroll runs"),
        new(PayrollApprove, "payroll", "approve", "Approve payroll runs"),

        new(AssetsView, "assets", "view", "View assets"),
        new(AssetsManage, "assets", "manage", "Manage assets and assignments"),
        new(AssetsApprove, "assets", "approve", "Approve asset requests"),

        new(ExpensesView, "expenses", "view", "View expenses"),
        new(ExpensesCreate, "expenses", "create", "Submit expenses"),
        new(ExpensesApprove, "expenses", "approve", "Approve or reject expenses"),
        new(ExpensesManage, "expenses", "manage", "Manage expense categories and payments"),

        new(RecruitmentView, "recruitment", "view", "View recruitment pipeline"),
        new(RecruitmentManage, "recruitment", "manage", "Manage requisitions, jobs and interviews"),
        new(RecruitmentHire, "recruitment", "hire", "Create and send offers"),

        new(ProjectsView, "projects", "view", "View projects and tasks"),
        new(ProjectsManage, "projects", "manage", "Manage projects, tasks and members"),

        new(CustomersView, "customers", "view", "View customers"),
        new(CustomersManage, "customers", "manage", "Manage customers"),

        new(AnnouncementsView, "announcements", "view", "View announcements"),
        new(AnnouncementsManage, "announcements", "manage", "Publish announcements"),

        new(UsersView, "users", "view", "View users"),
        new(UsersManage, "users", "manage", "Manage users and access"),

        new(RolesView, "roles", "view", "View roles and permissions"),
        new(RolesManage, "roles", "manage", "Manage roles and permissions"),

        new(SettingsView, "settings", "view", "View workspace settings"),
        new(SettingsManage, "settings", "manage", "Manage workspace settings"),

        new(ReportsView, "reports", "view", "View reports and analytics"),

        new(BillingView, "billing", "view", "View subscription and invoices"),
        new(BillingManage, "billing", "manage", "Manage subscription and payments"),

        new(SupportView, "support", "view", "View support tickets"),
        new(SupportManage, "support", "manage", "Manage support tickets")
    ];

    public static IReadOnlyDictionary<string, string[]> RoleTemplates { get; } = new Dictionary<string, string[]>
    {
        ["TenantAdmin"] = All.Select(p => p.Key).ToArray(),
        ["HR"] = All.Select(p => p.Key)
            .Where(k => !k.StartsWith("billing.") && !k.StartsWith("support.") || k.StartsWith("support.view"))
            .ToArray(),
        ["Manager"] =
        [
            DashboardView, EmployeesView, DepartmentsView, DesignationsView, OrganizationView,
            AttendanceView, AttendanceApprove, LeaveView, LeaveApprove,
            ExpensesView, ExpensesApprove, AssetsView, AssetsApprove,
            ProjectsView, ProjectsManage, RecruitmentView, AnnouncementsView, ReportsView, CustomersView
        ],
        ["Employee"] =
        [
            DashboardView, EmployeesView, DepartmentsView, DesignationsView, OrganizationView,
            AttendanceView, AttendanceClock, LeaveView, LeaveApply,
            ExpensesView, ExpensesCreate, AssetsView, ProjectsView, AnnouncementsView
        ]
    };

    /// <summary>Roles granted to every newly provisioned tenant.</summary>
    public static IReadOnlyList<string> DefaultTenantRoles { get; } = ["TenantAdmin", "HR", "Manager", "Employee"];
}
