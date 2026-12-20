using CrystalSpace.Application.Common;
using CrystalSpace.Application.Interfaces;
using CrystalSpace.Domain.Entities;
using CrystalSpace.Domain.Enums;
using CrystalSpace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CrystalSpace.Infrastructure.Persistence;

/// <summary>
/// Seeds the permission catalogue, plans and a complete demo workspace so every
/// endpoint can be exercised in Postman straight after the database is created.
/// </summary>
public sealed class DatabaseSeeder(
    ApplicationDbContext context,
    IPasswordHasher passwordHasher,
    ILogger<DatabaseSeeder> logger)
{
    private const string DemoTenantSlug = "acme";
    private const string DemoPassword = "Admin@123";

    /// <summary>Demo workspace users, spread across the default and demo roles.</summary>
    private static readonly (string Email, string FirstName, string LastName, string Role)[] DemoUsers =
    [
        ("admin@acme.test", "Avery", "Stone", "TenantAdmin"),
        ("ops@acme.test", "Nadia", "Okafor", "TenantAdmin"),
        ("hr@acme.test", "Priya", "Nair", "HR"),
        ("maya.iyer@acme.test", "Maya", "Iyer", "HR"),
        ("tom.becker@acme.test", "Tom", "Becker", "HR"),
        ("manager@acme.test", "Marcus", "Reed", "Manager"),
        ("daniel.kim@acme.test", "Daniel", "Kim", "Manager"),
        ("sara.mendez@acme.test", "Sara", "Mendez", "Manager"),
        ("employee@acme.test", "Liam", "Chen", "Employee"),
        ("oliver.park@acme.test", "Oliver", "Park", "Employee"),
        ("zara.hussain@acme.test", "Zara", "Hussain", "Employee"),
        ("noah.williams@acme.test", "Noah", "Williams", "Employee"),
        ("emma.dubois@acme.test", "Emma", "Dubois", "Employee"),
        ("rahul.verma@acme.test", "Rahul", "Verma", "Employee"),
        ("lucas.moreau@acme.test", "Lucas", "Moreau", "Finance"),
        ("ines.costa@acme.test", "Ines", "Costa", "Finance"),
        ("hannah.schmidt@acme.test", "Hannah", "Schmidt", "Recruiter"),
        ("arjun.rao@acme.test", "Arjun", "Rao", "Recruiter"),
        ("grace.li@acme.test", "Grace", "Li", "Auditor"),
        ("victor.hughes@acme.test", "Victor", "Hughes", "Auditor")
    ];

    /// <summary>Extra demo roles (beyond the four defaults) with their permission sets.</summary>
    private static readonly IReadOnlyDictionary<string, string[]> DemoRoles =
        new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["Finance"] =
            [
                PermissionCatalog.DashboardView, PermissionCatalog.EmployeesView, PermissionCatalog.PayrollView,
                PermissionCatalog.PayrollManage, PermissionCatalog.PayrollApprove, PermissionCatalog.ExpensesView,
                PermissionCatalog.ExpensesApprove, PermissionCatalog.BillingView, PermissionCatalog.ReportsView,
                PermissionCatalog.AnnouncementsView
            ],
            ["Recruiter"] =
            [
                PermissionCatalog.DashboardView, PermissionCatalog.EmployeesView, PermissionCatalog.RecruitmentView,
                PermissionCatalog.RecruitmentManage, PermissionCatalog.RecruitmentHire, PermissionCatalog.ReportsView,
                PermissionCatalog.AnnouncementsView
            ],
            ["Auditor"] =
            [
                PermissionCatalog.DashboardView, PermissionCatalog.EmployeesView, PermissionCatalog.DepartmentsView,
                PermissionCatalog.DesignationsView, PermissionCatalog.OrganizationView, PermissionCatalog.AttendanceView,
                PermissionCatalog.LeaveView, PermissionCatalog.PayrollView, PermissionCatalog.AssetsView,
                PermissionCatalog.ExpensesView, PermissionCatalog.ProjectsView, PermissionCatalog.CustomersView,
                PermissionCatalog.ReportsView, PermissionCatalog.UsersView, PermissionCatalog.RolesView,
                PermissionCatalog.SettingsView, PermissionCatalog.BillingView, PermissionCatalog.SupportView
            ]
        };

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await SeedPermissionsAsync(cancellationToken);
        await SyncDefaultRolePermissionsAsync(cancellationToken);
        await SeedPlansAsync(cancellationToken);

        if (await context.Tenants.AnyAsync(t => t.Slug == DemoTenantSlug, cancellationToken))
        {
            logger.LogInformation("Demo workspace already present; ensuring demo users exist.");
            await SeedDemoUsersAsync(cancellationToken);
            return;
        }

        logger.LogInformation("Seeding demo workspace '{Slug}'...", DemoTenantSlug);
        await SeedDemoWorkspaceAsync(cancellationToken);
        await SeedDemoUsersAsync(cancellationToken);
        logger.LogInformation("Demo workspace seeded. Sign in with admin@acme.test / {Password}", DemoPassword);
    }

    // ------------------------------------------------------------ demo users

    /// <summary>
    /// Makes sure the demo workspace has the extra roles and all <see cref="DemoUsers"/>
    /// in place. Safe to run repeatedly: existing roles and emails are left untouched.
    /// </summary>
    private async Task SeedDemoUsersAsync(CancellationToken cancellationToken)
    {
        var tenant = await context.Tenants.FirstOrDefaultAsync(t => t.Slug == DemoTenantSlug, cancellationToken);
        if (tenant is null)
            return;

        var permissions = await context.Permissions.ToDictionaryAsync(p => p.Key, p => p.Id, cancellationToken);
        var roles = await context.Roles.Where(r => r.TenantId == tenant.Id).ToListAsync(cancellationToken);
        var rolesByName = roles.ToDictionary(r => r.Name, StringComparer.OrdinalIgnoreCase);

        foreach (var (roleName, keys) in DemoRoles)
        {
            if (rolesByName.ContainsKey(roleName))
                continue;

            var role = new Role
            {
                TenantId = tenant.Id,
                Name = roleName,
                Description = $"{roleName} demo role",
                IsSystem = false
            };
            context.Roles.Add(role);
            rolesByName[roleName] = role;

            foreach (var key in keys.Distinct())
            {
                if (permissions.TryGetValue(key, out var permissionId))
                    context.RolePermissions.Add(new RolePermission { RoleId = role.Id, PermissionId = permissionId });
            }
        }

        await context.SaveChangesAsync(cancellationToken);

        var existingEmails = await context.Users
            .Where(u => u.TenantId == tenant.Id)
            .Select(u => u.Email)
            .ToListAsync(cancellationToken);
        var existing = new HashSet<string>(existingEmails, StringComparer.OrdinalIgnoreCase);

        var added = 0;
        foreach (var demo in DemoUsers)
        {
            if (existing.Contains(demo.Email) || !rolesByName.TryGetValue(demo.Role, out var role))
                continue;

            context.Users.Add(new User
            {
                TenantId = tenant.Id,
                Email = demo.Email,
                PasswordHash = passwordHasher.Hash(DemoPassword),
                FirstName = demo.FirstName,
                LastName = demo.LastName,
                RoleId = role.Id,
                IsActive = true,
                EmailVerified = true
            });
            added++;
        }

        if (added == 0)
            return;

        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded {Count} demo users across {RoleCount} roles.", added, rolesByName.Count);
    }

    // ------------------------------------------------------------ catalogue

    private async Task SeedPermissionsAsync(CancellationToken cancellationToken)
    {
        var existing = await context.Permissions.Select(p => p.Key).ToListAsync(cancellationToken);
        var missing = PermissionCatalog.All.Where(p => !existing.Contains(p.Key)).ToList();

        if (missing.Count == 0)
            return;

        context.Permissions.AddRange(missing.Select(p => new Permission
        {
            Key = p.Key,
            Module = p.Module,
            Action = p.Action,
            Description = p.Description
        }));

        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Seeded {Count} permissions.", missing.Count);
    }

    /// <summary>
    /// Grants every permission added to <see cref="PermissionCatalog.RoleTemplates"/> to the
    /// matching seeded role, so new module permissions reach existing workspaces without
    /// requiring an administrator to edit each role by hand.
    /// </summary>
    private async Task SyncDefaultRolePermissionsAsync(CancellationToken cancellationToken)
    {
        var permissions = await context.Permissions
            .ToDictionaryAsync(permission => permission.Key, permission => permission.Id, cancellationToken);
        var tenants = await context.Tenants.Select(tenant => tenant.Id).ToListAsync(cancellationToken);
        var added = 0;

        foreach (var tenantId in tenants)
        {
            foreach (var (roleName, keys) in PermissionCatalog.RoleTemplates)
            {
                var role = await context.Roles
                    .FirstOrDefaultAsync(item => item.TenantId == tenantId && item.Name == roleName, cancellationToken);

                if (role is null)
                    continue;

                var granted = await context.RolePermissions
                    .Where(item => item.RoleId == role.Id)
                    .Select(item => item.PermissionId)
                    .ToListAsync(cancellationToken);

                foreach (var key in keys.Distinct())
                {
                    if (!permissions.TryGetValue(key, out var permissionId) || granted.Contains(permissionId))
                        continue;

                    context.RolePermissions.Add(new RolePermission { RoleId = role.Id, PermissionId = permissionId });
                    granted.Add(permissionId);
                    added++;
                }
            }
        }

        if (added == 0)
            return;

        await context.SaveChangesAsync(cancellationToken);
        logger.LogInformation("Granted {Count} new permissions to default roles.", added);
    }

    private async Task SeedPlansAsync(CancellationToken cancellationToken)
    {
        if (await context.Plans.AnyAsync(cancellationToken))
            return;

        context.Plans.AddRange(
            new Plan
            {
                Name = "Starter",
                Slug = "starter",
                Description = "For small teams getting their HR basics in order.",
                PriceMonthly = 29m,
                PriceYearly = 290m,
                MaxUsers = 25,
                MaxStorageGb = 5,
                Features = ["Employee records", "Attendance", "Leave management", "Email support"],
                DisplayOrder = 1,
                CtaText = "Start free trial",
                AccentColor = "#64748B",
                TrialDays = 14
            },
            new Plan
            {
                Name = "Pro",
                Slug = "pro",
                Description = "The complete workspace for growing companies.",
                PriceMonthly = 79m,
                PriceYearly = 790m,
                MaxUsers = 200,
                MaxStorageGb = 50,
                Features =
                [
                    "Everything in Starter", "Payroll", "Recruitment", "Projects", "Assets",
                    "Expenses", "Reports", "Priority support"
                ],
                IsPopular = true,
                DisplayOrder = 2,
                CtaText = "Start free trial",
                AccentColor = "#10B981",
                TrialDays = 14
            },
            new Plan
            {
                Name = "Enterprise",
                Slug = "enterprise",
                Description = "Advanced controls, dedicated support and unlimited scale.",
                PriceMonthly = 199m,
                PriceYearly = 1990m,
                MaxUsers = null,
                MaxStorageGb = 500,
                Features =
                [
                    "Everything in Pro", "SSO and IP allowlists", "Custom roles",
                    "Audit history", "Dedicated success manager"
                ],
                DisplayOrder = 3,
                CtaText = "Talk to sales",
                AccentColor = "#6366F1",
                TrialDays = 30
            });

        await context.SaveChangesAsync(cancellationToken);
    }

    // ------------------------------------------------------------ demo workspace

    private async Task SeedDemoWorkspaceAsync(CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        var today = DateOnly.FromDateTime(now);
        var year = today.Year;

        var proPlan = await context.Plans.FirstAsync(p => p.Slug == "pro", cancellationToken);
        var permissions = await context.Permissions.ToDictionaryAsync(p => p.Key, p => p.Id, cancellationToken);

        // ---- tenant, roles, users
        var tenant = new Tenant
        {
            CompanyName = "Acme Corporation",
            Slug = DemoTenantSlug,
            Status = TenantStatus.Active,
            PlanId = proPlan.Id,
            OwnerName = "Avery Stone",
            OwnerEmail = "admin@acme.test",
            Phone = "+1 415 555 0100",
            Website = "https://acme.test",
            Country = "United States",
            Timezone = "UTC",
            Currency = "USD",
            MaxUsers = proPlan.MaxUsers,
            TrialEndsAt = now.AddDays(-30)
        };
        context.Tenants.Add(tenant);

        foreach (var name in new[] { "Fixed", "Retainer", "Internal" })
        {
            context.ProjectTypeOptions.Add(new ProjectTypeOption
            {
                TenantId = tenant.Id,
                Name = name,
                NormalizedName = name.ToUpperInvariant()
            });
        }

        context.Subscriptions.Add(new Subscription
        {
            TenantId = tenant.Id,
            PlanId = proPlan.Id,
            BillingCycle = BillingCycle.Monthly,
            Status = SubscriptionStatus.Active,
            StartsAt = now.AddMonths(-3),
            Amount = proPlan.PriceMonthly,
            Currency = "USD"
        });

        context.Payments.Add(new Payment
        {
            TenantId = tenant.Id,
            InvoiceNumber = "INV-1001",
            Amount = proPlan.PriceMonthly,
            Currency = "USD",
            Status = PaymentStatus.Paid,
            Method = "Card",
            DueAt = now.AddDays(-30),
            PaidAt = now.AddDays(-30),
            Reference = "pay_demo_1001"
        });

        var roles = new Dictionary<string, Role>(StringComparer.OrdinalIgnoreCase);
        foreach (var roleName in PermissionCatalog.DefaultTenantRoles)
        {
            var role = new Role
            {
                TenantId = tenant.Id,
                Name = roleName,
                Description = $"{roleName} workspace role",
                IsSystem = true
            };
            roles[roleName] = role;
            context.Roles.Add(role);
        }

        foreach (var (roleName, keys) in PermissionCatalog.RoleTemplates)
        {
            if (!roles.TryGetValue(roleName, out var role))
                continue;

            foreach (var key in keys.Distinct())
            {
                if (!permissions.TryGetValue(key, out var permissionId))
                    continue;

                context.RolePermissions.Add(new RolePermission
                {
                    RoleId = role.Id,
                    PermissionId = permissionId
                });
            }
        }

        var platformAdmin = new User
        {
            TenantId = null,
            Email = "platform@crystalspace.test",
            PasswordHash = passwordHasher.Hash(DemoPassword),
            FirstName = "Crystal",
            LastName = "Admin",
            IsPlatformAdmin = true,
            IsActive = true,
            EmailVerified = true
        };
        context.Users.Add(platformAdmin);

        var users = new Dictionary<string, User>(StringComparer.OrdinalIgnoreCase);
        void AddUser(string key, string email, string first, string last, string role)
        {
            var user = new User
            {
                TenantId = tenant.Id,
                Email = email,
                PasswordHash = passwordHasher.Hash(DemoPassword),
                FirstName = first,
                LastName = last,
                RoleId = roles[role].Id,
                IsActive = true,
                EmailVerified = true
            };
            users[key] = user;
            context.Users.Add(user);
        }

        AddUser("admin", "admin@acme.test", "Avery", "Stone", "TenantAdmin");
        AddUser("hr", "hr@acme.test", "Priya", "Nair", "HR");
        AddUser("manager", "manager@acme.test", "Marcus", "Reed", "Manager");
        AddUser("employee", "employee@acme.test", "Liam", "Chen", "Employee");

        // ---- departments and designations
        var engineering = new Department { TenantId = tenant.Id, Name = "Engineering", Code = "ENG", Description = "Product engineering" };
        var humanResources = new Department { TenantId = tenant.Id, Name = "People", Code = "HR", Description = "People operations" };
        var sales = new Department { TenantId = tenant.Id, Name = "Sales", Code = "SAL", Description = "Revenue team" };
        var finance = new Department { TenantId = tenant.Id, Name = "Finance", Code = "FIN", Description = "Finance and payroll" };
        context.Departments.AddRange(engineering, humanResources, sales, finance);

        var engManager = new Designation { TenantId = tenant.Id, Title = "Engineering Manager", Level = 5, Description = "Leads engineering squads" };
        var engineer = new Designation { TenantId = tenant.Id, Title = "Software Engineer", Level = 3, Description = "Builds product features" };
        var hrExecutive = new Designation { TenantId = tenant.Id, Title = "HR Executive", Level = 3 };
        var salesExecutive = new Designation { TenantId = tenant.Id, Title = "Sales Executive", Level = 3 };
        var financeAnalyst = new Designation { TenantId = tenant.Id, Title = "Finance Analyst", Level = 3 };
        context.Designations.AddRange(engManager, engineer, hrExecutive, salesExecutive, financeAnalyst);

        // ---- employees (two phases so manager references resolve)
        var avery = CreateEmployee(tenant.Id, users["admin"], "EMP-001", "Avery", "Stone", engineering, engManager, now.AddYears(-4));
        var priya = CreateEmployee(tenant.Id, users["hr"], "EMP-002", "Priya", "Nair", humanResources, hrExecutive, now.AddYears(-2));
        var marcus = CreateEmployee(tenant.Id, users["manager"], "EMP-003", "Marcus", "Reed", engineering, engManager, now.AddYears(-3));
        var sofia = CreateEmployee(tenant.Id, null, "EMP-004", "Sofia", "Alvarez", engineering, engineer, now.AddMonths(-14));
        var liam = CreateEmployee(tenant.Id, users["employee"], "EMP-005", "Liam", "Chen", sales, salesExecutive, now.AddMonths(-8));
        var nina = CreateEmployee(tenant.Id, null, "EMP-006", "Nina", "Patel", finance, financeAnalyst, now.AddMonths(-5));
        context.Employees.AddRange(avery, priya, marcus, sofia, liam, nina);

        var employees = new[] { avery, priya, marcus, sofia, liam, nina };
        await context.SaveChangesAsync(cancellationToken);

        marcus.ManagerId = avery.Id;
        sofia.ManagerId = marcus.Id;
        liam.ManagerId = marcus.Id;
        await context.SaveChangesAsync(cancellationToken);

        // ---- organization structure
        var unit = new OrganizationalUnit
        {
            TenantId = tenant.Id,
            Name = "Platform Squad",
            Code = "PLAT",
            Type = "Team",
            DepartmentId = engineering.Id,
            HeadEmployeeId = marcus.Id,
            Description = "Owns the customer portal"
        };
        context.OrganizationalUnits.Add(unit);

        context.EmployeeAssignments.AddRange(
            new EmployeeAssignment { TenantId = tenant.Id, EmployeeId = marcus.Id, OrganizationalUnitId = unit.Id, Role = "Lead", IsPrimary = true },
            new EmployeeAssignment { TenantId = tenant.Id, EmployeeId = sofia.Id, OrganizationalUnitId = unit.Id, Role = "Member", IsPrimary = true });

        context.ReportingRelationships.Add(new ReportingRelationship
        {
            TenantId = tenant.Id,
            EmployeeId = sofia.Id,
            ManagerId = marcus.Id,
            RelationshipType = "Line",
            IsPrimary = true
        });

        context.EmployeeHistory.Add(new EmployeeHistory
        {
            TenantId = tenant.Id,
            EmployeeId = sofia.Id,
            Action = "Seeded",
            Details = "Demo employee profile created",
            PerformedBy = "system",
            OccurredAt = now
        });

        // ---- attendance
        var attendancePolicy = new AttendancePolicy
        {
            TenantId = tenant.Id,
            Name = "Standard 9-6",
            WorkStartTime = new TimeOnly(9, 0),
            WorkEndTime = new TimeOnly(18, 0),
            GraceMinutes = 15,
            MinimumHours = 8,
            HalfDayHours = 4,
            WeekendDays = "Saturday,Sunday",
            AllowRemote = true,
            IpRestricted = false,
            IsDefault = true
        };
        context.AttendancePolicies.Add(attendancePolicy);

        context.AttendanceRecords.AddRange(
            new AttendanceRecord
            {
                TenantId = tenant.Id,
                EmployeeId = sofia.Id,
                Date = today,
                ClockIn = now.Date.AddHours(9).AddMinutes(2),
                ClockOut = now.Date.AddHours(18).AddMinutes(5),
                TotalMinutes = 543,
                Status = AttendanceStatus.Present,
                WorkMode = WorkMode.Office,
                PolicyId = attendancePolicy.Id
            },
            new AttendanceRecord
            {
                TenantId = tenant.Id,
                EmployeeId = liam.Id,
                Date = today,
                ClockIn = now.Date.AddHours(9).AddMinutes(48),
                Status = AttendanceStatus.Late,
                WorkMode = WorkMode.Remote,
                PolicyId = attendancePolicy.Id
            });

        // ---- leave
        var casualLeave = new LeaveType { TenantId = tenant.Id, Name = "Casual Leave", Code = "CL", IsPaid = true, MaxDaysPerRequest = 5, Color = "#3B82F6" };
        var sickLeave = new LeaveType { TenantId = tenant.Id, Name = "Sick Leave", Code = "SL", IsPaid = true, MaxDaysPerRequest = 10, Color = "#EF4444" };
        var earnedLeave = new LeaveType { TenantId = tenant.Id, Name = "Earned Leave", Code = "EL", IsPaid = true, CarryForward = true, Color = "#10B981" };
        context.LeaveTypes.AddRange(casualLeave, sickLeave, earnedLeave);

        context.LeavePolicies.AddRange(
            new LeavePolicy { TenantId = tenant.Id, Name = "Casual Leave - default", LeaveTypeId = casualLeave.Id, AnnualEntitlement = 12, AccrualFrequency = AccrualFrequency.Yearly, MaxCarryForwardDays = 0, IsDefault = true },
            new LeavePolicy { TenantId = tenant.Id, Name = "Sick Leave - default", LeaveTypeId = sickLeave.Id, AnnualEntitlement = 10, AccrualFrequency = AccrualFrequency.Yearly, MaxCarryForwardDays = 0, IsDefault = true },
            new LeavePolicy { TenantId = tenant.Id, Name = "Earned Leave - default", LeaveTypeId = earnedLeave.Id, AnnualEntitlement = 18, AccrualFrequency = AccrualFrequency.Yearly, MaxCarryForwardDays = 5, IsDefault = true });

        foreach (var employee in employees)
        {
            context.LeaveBalances.AddRange(
                new LeaveBalance { TenantId = tenant.Id, EmployeeId = employee.Id, LeaveTypeId = casualLeave.Id, Year = year, EntitledDays = 12 },
                new LeaveBalance { TenantId = tenant.Id, EmployeeId = employee.Id, LeaveTypeId = sickLeave.Id, Year = year, EntitledDays = 10 },
                new LeaveBalance { TenantId = tenant.Id, EmployeeId = employee.Id, LeaveTypeId = earnedLeave.Id, Year = year, EntitledDays = 18, CarriedForwardDays = 2 });
        }

        context.LeaveRequests.Add(new LeaveRequest
        {
            TenantId = tenant.Id,
            EmployeeId = sofia.Id,
            LeaveTypeId = casualLeave.Id,
            StartDate = today.AddDays(10),
            EndDate = today.AddDays(12),
            TotalDays = 3,
            Reason = "Family function out of town",
            ContactNumber = "+1 415 555 0142",
            Status = LeaveRequestStatus.Pending,
            AppliedAt = now.AddDays(-1)
        });

        // ---- payroll
        foreach (var (employee, basic) in new[]
                 {
                     (avery, 9000m), (priya, 5200m), (marcus, 7800m),
                     (sofia, 6100m), (liam, 4600m), (nina, 5400m)
                 })
        {
            var hra = decimal.Round(basic * 0.4m, 2);
            var allowances = decimal.Round(basic * 0.1m, 2);
            var pf = decimal.Round(basic * 0.06m, 2);
            var tax = decimal.Round(basic * 0.05m, 2);
            var gross = basic + hra + allowances;

            context.SalaryStructures.Add(new SalaryStructure
            {
                TenantId = tenant.Id,
                EmployeeId = employee.Id,
                Basic = basic,
                Hra = hra,
                Conveyance = 200m,
                MedicalAllowance = 150m,
                SpecialAllowance = allowances,
                ProvidentFund = pf,
                ProfessionalTax = 200m,
                Tds = tax,
                Gross = gross + 350m,
                Net = gross + 350m - pf - 200m - tax,
                Currency = "USD",
                EffectiveFrom = DateOnly.FromDateTime(now.AddMonths(-3)),
                RevisionReason = "Initial structure",
                IsActive = true
            });
        }

        var previousMonth = today.AddMonths(-1);
        context.PayrollRuns.Add(new PayrollRun
        {
            TenantId = tenant.Id,
            Month = previousMonth.Month,
            Year = previousMonth.Year,
            Status = PayrollRunStatus.Draft,
            Notes = "Demo run - calculate before approving"
        });

        // ---- assets
        var laptopCategory = new AssetCategory { TenantId = tenant.Id, Name = "Laptop", Description = "Workstations", DepreciationRate = 20m };
        var monitorCategory = new AssetCategory { TenantId = tenant.Id, Name = "Monitor", Description = "External displays", DepreciationRate = 15m };
        context.AssetCategories.AddRange(laptopCategory, monitorCategory);

        var laptop = new Asset
        {
            TenantId = tenant.Id,
            AssetTag = "AST-1001",
            Name = "MacBook Pro 14",
            CategoryId = laptopCategory.Id,
            Manufacturer = "Apple",
            Model = "M3 Pro",
            SerialNumber = "C02DEMO1001",
            PurchaseDate = today.AddMonths(-10),
            PurchaseCost = 2499m,
            Condition = "Excellent",
            Status = AssetStatus.Assigned,
            AssignedToEmployeeId = sofia.Id,
            AssignedAt = now.AddMonths(-9),
            Location = "San Francisco HQ"
        };
        context.Assets.Add(laptop);

        context.Assets.Add(new Asset
        {
            TenantId = tenant.Id,
            AssetTag = "AST-1002",
            Name = "Dell UltraSharp 27",
            CategoryId = monitorCategory.Id,
            Manufacturer = "Dell",
            Model = "U2723QE",
            PurchaseDate = today.AddMonths(-6),
            PurchaseCost = 529m,
            Condition = "Good",
            Status = AssetStatus.Available,
            Location = "Store room"
        });

        context.AssetAssignments.Add(new AssetAssignment
        {
            TenantId = tenant.Id,
            AssetId = laptop.Id,
            EmployeeId = sofia.Id,
            AssignedAt = now.AddMonths(-9),
            ConditionOnAssign = "New",
            Notes = "Issued during onboarding"
        });

        context.AssetRequests.Add(new AssetRequest
        {
            TenantId = tenant.Id,
            EmployeeId = liam.Id,
            AssetCategoryId = monitorCategory.Id,
            Justification = "Second screen for demos",
            Status = AssetRequestStatus.Pending
        });

        // ---- expenses
        var travel = new ExpenseCategory { TenantId = tenant.Id, Name = "Travel", Code = "TRV", RequiresReceipt = true, MaxAmountPerClaim = 2000m };
        var meals = new ExpenseCategory { TenantId = tenant.Id, Name = "Meals", Code = "MEAL", RequiresReceipt = false, MaxAmountPerClaim = 100m };
        var software = new ExpenseCategory { TenantId = tenant.Id, Name = "Software", Code = "SW", RequiresReceipt = true, MaxAmountPerClaim = 500m };
        context.ExpenseCategories.AddRange(travel, meals, software);

        context.Expenses.AddRange(
            new Expense
            {
                TenantId = tenant.Id,
                EmployeeId = sofia.Id,
                CategoryId = travel.Id,
                Title = "Client visit - Northwind",
                Description = "Flights and hotel",
                Amount = 640m,
                Currency = "USD",
                ExpenseDate = today.AddDays(-6),
                Status = ExpenseStatus.Submitted,
                ReceiptUrl = "https://files.acme.test/receipts/trv-1001.pdf",
                SubmittedAt = now.AddDays(-5)
            },
            new Expense
            {
                TenantId = tenant.Id,
                EmployeeId = liam.Id,
                CategoryId = meals.Id,
                Title = "Team lunch",
                Amount = 86.4m,
                Currency = "USD",
                ExpenseDate = today.AddDays(-3),
                Status = ExpenseStatus.Approved,
                SubmittedAt = now.AddDays(-3),
                ReviewedAt = now.AddDays(-2),
                ReviewComment = "Approved"
            });

        // ---- recruitment
        var requisition = new JobRequisition
        {
            TenantId = tenant.Id,
            Title = "Senior Software Engineer",
            DepartmentId = engineering.Id,
            DesignationId = engineer.Id,
            Headcount = 2,
            EmploymentType = EmploymentType.FullTime,
            Priority = Priority.High,
            Status = RequisitionStatus.Approved,
            Justification = "Portal roadmap needs another senior engineer",
            RequestedByUserId = users["manager"].Id,
            ApprovedByUserId = users["admin"].Id,
            ApprovedAt = now.AddDays(-20),
            TargetDate = today.AddDays(45)
        };
        context.JobRequisitions.Add(requisition);

        var posting = new JobPosting
        {
            TenantId = tenant.Id,
            RequisitionId = requisition.Id,
            Title = "Senior Software Engineer",
            Slug = "senior-software-engineer",
            Description = "Build and scale the Crystal customer portal.",
            Requirements = "5+ years of C#/.NET, PostgreSQL and React experience.",
            Location = "Remote (US)",
            EmploymentType = EmploymentType.FullTime,
            SalaryMin = 130000m,
            SalaryMax = 165000m,
            Currency = "USD",
            Status = JobPostingStatus.Published,
            PublishedAt = now.AddDays(-18),
            Openings = 2,
            HiringManagerEmployeeId = marcus.Id,
            DepartmentId = engineering.Id
        };
        context.JobPostings.Add(posting);

        var candidate = new Candidate
        {
            TenantId = tenant.Id,
            FirstName = "Jordan",
            LastName = "Blake",
            Email = "jordan.blake@example.com",
            Phone = "+1 202 555 0175",
            ResumeUrl = "https://files.acme.test/resumes/jordan-blake.pdf",
            LinkedInUrl = "https://linkedin.com/in/jordanblake",
            Source = "LinkedIn",
            CurrentCompany = "Globex",
            ExperienceYears = 7,
            CurrentCtc = 128000m,
            ExpectedCtc = 150000m
        };
        context.Candidates.Add(candidate);

        var application = new JobApplication
        {
            TenantId = tenant.Id,
            JobPostingId = posting.Id,
            CandidateId = candidate.Id,
            Stage = ApplicationStage.Interview,
            AppliedAt = now.AddDays(-10),
            CoverLetter = "I have led platform teams for six years and would love to join.",
            Score = 4.2
        };
        context.JobApplications.Add(application);

        context.Interviews.Add(new Interview
        {
            TenantId = tenant.Id,
            ApplicationId = application.Id,
            Round = 1,
            Type = "Technical",
            ScheduledAt = now.AddDays(2),
            DurationMinutes = 60,
            InterviewerEmployeeId = marcus.Id,
            Mode = InterviewMode.Video,
            MeetingLink = "https://meet.acme.test/jordan-round-1",
            Status = InterviewStatus.Scheduled,
            Notes = "Focus on system design"
        });

        context.Offers.Add(new Offer
        {
            TenantId = tenant.Id,
            ApplicationId = application.Id,
            CandidateId = candidate.Id,
            Position = "Senior Software Engineer",
            Salary = 148000m,
            Currency = "USD",
            JoiningDate = today.AddDays(40),
            Status = OfferStatus.Draft,
            Benefits = "Health cover, 401k match, 25 days PTO"
        });

        // ---- projects
        var customer = new Customer
        {
            TenantId = tenant.Id,
            Name = "Northwind Traders",
            ContactName = "Erin Walsh",
            Email = "erin.walsh@northwind.example",
            Phone = "+1 312 555 0110",
            Company = "Northwind Traders Inc.",
            Address = "500 W Madison St, Chicago, IL",
            TaxId = "US-98-7654321",
            Notes = "Portal customer since 2025"
        };
        context.Customers.Add(customer);

        var project = new Project
        {
            TenantId = tenant.Id,
            Name = "Crystal Portal",
            Code = "PRJ-001",
            ClientName = "Northwind Traders",
            CustomerId = customer.Id,
            Description = "Customer self-service portal",
            Priority = Priority.High,
            ProjectType = "Fixed",
            StartDate = today.AddMonths(-2),
            EndDate = today.AddMonths(4),
            Status = ProjectStatus.Active,
            BudgetedHours = 480,
            BillableHoursBudget = 400,
            BudgetAmount = 60000m,
            HourlyRate = 150m,
            ManagerEmployeeId = marcus.Id,
            DepartmentId = engineering.Id
        };
        context.Projects.Add(project);

        context.ProjectMembers.AddRange(
            new ProjectMember { TenantId = tenant.Id, ProjectId = project.Id, EmployeeId = marcus.Id, Role = "Lead", AllocatedHours = 120, StartDate = project.StartDate },
            new ProjectMember { TenantId = tenant.Id, ProjectId = project.Id, EmployeeId = sofia.Id, Role = "Developer", AllocatedHours = 240, StartDate = project.StartDate });

        var taskOne = new TaskItem
        {
            TenantId = tenant.Id,
            ProjectId = project.Id,
            Title = "Design portal dashboard",
            Description = "Wireframes and component library",
            Status = TaskItemStatus.Done,
            Priority = Priority.High,
            EstimatedHours = 24,
            ActualHours = 26,
            AssignedToEmployeeId = sofia.Id,
            DueDate = today.AddDays(-20),
            CompletedAt = now.AddDays(-21)
        };
        var taskTwo = new TaskItem
        {
            TenantId = tenant.Id,
            ProjectId = project.Id,
            Title = "Implement billing integration",
            Description = "Stripe checkout and invoices",
            Status = TaskItemStatus.InProgress,
            Priority = Priority.Critical,
            EstimatedHours = 40,
            ActualHours = 12,
            AssignedToEmployeeId = sofia.Id,
            DueDate = today.AddDays(14)
        };
        var taskThree = new TaskItem
        {
            TenantId = tenant.Id,
            ProjectId = project.Id,
            Title = "Write API documentation",
            Status = TaskItemStatus.Todo,
            Priority = Priority.Medium,
            EstimatedHours = 12,
            AssignedToEmployeeId = marcus.Id,
            DueDate = today.AddDays(25)
        };
        context.TaskItems.AddRange(taskOne, taskTwo, taskThree);

        context.TimeLogs.Add(new TimeLog
        {
            TenantId = tenant.Id,
            ProjectId = project.Id,
            TaskId = taskTwo.Id,
            EmployeeId = sofia.Id,
            Date = today.AddDays(-1),
            Hours = 6,
            Billable = true,
            Description = "Checkout session wiring"
        });

        context.ProjectBudgetAdjustments.Add(new ProjectBudgetAdjustment
        {
            TenantId = tenant.Id,
            ProjectId = project.Id,
            Title = "Extra design sprint",
            Description = "Additional 40 hours for the portal redesign",
            RequestedByEmployeeId = marcus.Id,
            HoursDelta = 40,
            AmountDelta = 6000m,
            Status = RequestDecision.Pending
        });

        // ---- communication
        context.Announcements.Add(new Announcement
        {
            TenantId = tenant.Id,
            Title = "Welcome to Crystal Workspace",
            Body = "The new workspace is live. Attendance, leave, payroll and projects are all in one place.",
            Audience = AnnouncementAudience.All,
            IsPublished = true,
            PublishedAt = now.AddDays(-7),
            AuthorUserId = users["admin"].Id,
            IsPinned = true
        });

        context.Notifications.Add(new Notification
        {
            TenantId = tenant.Id,
            UserId = users["admin"].Id,
            Title = "3 leave requests waiting",
            Message = "You have leave requests awaiting your review.",
            Type = NotificationType.Approval,
            Link = "/leave"
        });

        // ---- platform extras
        context.SupportTickets.Add(new SupportTicket
        {
            TenantId = tenant.Id,
            Subject = "Import employees from CSV",
            Description = "We would like to bulk import 120 employees.",
            Priority = TicketPriority.Medium,
            Status = TicketStatus.Open,
            CreatedByEmail = "hr@acme.test"
        });

        context.OnboardingRequests.Add(new OnboardingRequest
        {
            CompanyName = "Bluewave Labs",
            Slug = "bluewave",
            OwnerName = "Dana Whitfield",
            OwnerEmail = "dana@bluewave.example",
            Phone = "+1 206 555 0132",
            EmployeeCount = 45,
            PlanId = proPlan.Id,
            Message = "Evaluating Crystal for our HR team.",
            Status = OnboardingStatus.Pending
        });

        await context.SaveChangesAsync(cancellationToken);

        var ticket = await context.SupportTickets.FirstAsync(t => t.TenantId == tenant.Id, cancellationToken);
        context.TicketMessages.Add(new TicketMessage
        {
            TicketId = ticket.Id,
            AuthorEmail = "hr@acme.test",
            Body = "Can we schedule a call to walk through the import?",
            IsInternal = false
        });

        await context.SaveChangesAsync(cancellationToken);
    }

    private static Employee CreateEmployee(
        Guid tenantId,
        User? user,
        string code,
        string first,
        string last,
        Department department,
        Designation designation,
        DateTime joined)
    {
        var email = $"{first.ToLowerInvariant()}.{last.ToLowerInvariant()}@acme.test";

        return new Employee
        {
            TenantId = tenantId,
            UserId = user?.Id,
            EmployeeCode = code,
            FirstName = first,
            LastName = last,
            Email = email,
            PhoneNumber = "+1 415 555 01" + code[^2..],
            DateOfJoining = joined,
            EmploymentType = EmploymentType.FullTime,
            Status = EmployeeStatus.Active,
            DepartmentId = department.Id,
            DesignationId = designation.Id,
            WorkLocation = "San Francisco HQ",
            OfficeLocation = "HQ - Floor 3",
            City = "San Francisco",
            Country = "United States",
            OnboardingStatus = EmploymentOnboardingStatus.Approved
        };
    }
}
