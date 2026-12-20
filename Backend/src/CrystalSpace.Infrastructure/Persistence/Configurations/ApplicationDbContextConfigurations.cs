using CrystalSpace.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CrystalSpace.Infrastructure.Persistence;

/// <summary>
/// Explicit relational mappings: key/index strategy, column constraints and the
/// self-referencing relationships that EF conventions cannot infer safely.
/// </summary>
internal static class ApplicationDbContextConfigurations
{
    public static void Apply(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(u => u.Email).HasMaxLength(256).IsRequired();
            entity.Property(u => u.FirstName).HasMaxLength(120).IsRequired();
            entity.Property(u => u.LastName).HasMaxLength(120).IsRequired();
            entity.Property(u => u.PasswordHash).HasMaxLength(512).IsRequired();
            entity.HasIndex(u => new { u.TenantId, u.Email }).IsUnique();
            entity.HasOne(u => u.Role)
                .WithMany()
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.Property(r => r.Name).HasMaxLength(120).IsRequired();
            entity.HasIndex(r => new { r.TenantId, r.Name }).IsUnique();
            entity.HasMany(r => r.Permissions)
                .WithOne(rp => rp.Role!)
                .HasForeignKey(rp => rp.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Permission>(entity =>
        {
            entity.Property(p => p.Key).HasMaxLength(120).IsRequired();
            entity.HasIndex(p => p.Key).IsUnique();
        });

        modelBuilder.Entity<RolePermission>(entity =>
        {
            entity.HasIndex(rp => new { rp.RoleId, rp.PermissionId }).IsUnique();
            entity.HasOne(rp => rp.Permission)
                .WithMany()
                .HasForeignKey(rp => rp.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<RefreshToken>(entity =>
        {
            entity.Property(t => t.Token).HasMaxLength(256).IsRequired();
            entity.HasIndex(t => t.Token).IsUnique();
        });

        modelBuilder.Entity<PasswordResetToken>(entity =>
        {
            entity.Property(t => t.Token).HasMaxLength(256).IsRequired();
            entity.HasIndex(t => t.Token).IsUnique();
        });

        modelBuilder.Entity<LoginAudit>(entity =>
        {
            entity.Property(a => a.Email).HasMaxLength(256);
            entity.HasIndex(a => a.OccurredAt);
        });

        modelBuilder.Entity<Plan>(entity =>
        {
            entity.Property(p => p.Name).HasMaxLength(120).IsRequired();
            entity.Property(p => p.Slug).HasMaxLength(120).IsRequired();
            entity.Property(p => p.PriceMonthly).HasPrecision(18, 2);
            entity.Property(p => p.PriceYearly).HasPrecision(18, 2);
            entity.HasIndex(p => p.Slug).IsUnique();
        });

        modelBuilder.Entity<Tenant>(entity =>
        {
            entity.Property(t => t.CompanyName).HasMaxLength(200).IsRequired();
            entity.Property(t => t.Slug).HasMaxLength(120).IsRequired();
            entity.Property(t => t.OwnerEmail).HasMaxLength(256);
            entity.HasIndex(t => t.Slug).IsUnique();
            entity.HasOne(t => t.Plan)
                .WithMany()
                .HasForeignKey(t => t.PlanId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Subscription>(entity =>
        {
            entity.Property(s => s.Amount).HasPrecision(18, 2);
            entity.HasOne(s => s.Plan)
                .WithMany()
                .HasForeignKey(s => s.PlanId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Payment>(entity =>
        {
            entity.Property(p => p.Amount).HasPrecision(18, 2);
            entity.Property(p => p.InvoiceNumber).HasMaxLength(64).IsRequired();
            entity.HasIndex(p => p.InvoiceNumber).IsUnique();
        });

        modelBuilder.Entity<SupportTicket>(entity =>
        {
            entity.Property(t => t.Subject).HasMaxLength(240).IsRequired();
            entity.HasMany(t => t.Messages)
                .WithOne(m => m.Ticket!)
                .HasForeignKey(m => m.TicketId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.Property(d => d.Name).HasMaxLength(160).IsRequired();
            entity.Property(d => d.Code).HasMaxLength(40).IsRequired();
            entity.Property(d => d.Category).HasMaxLength(80);
            entity.Property(d => d.LogoUrl).HasMaxLength(1024);
            entity.Property(d => d.Location).HasMaxLength(160);
            entity.Property(d => d.OfficeLocation).HasMaxLength(160);
            entity.Property(d => d.CostCenterCode).HasMaxLength(60);
            entity.Property(d => d.Email).HasMaxLength(256);
            entity.Property(d => d.ContactNumber).HasMaxLength(40);
            entity.Property(d => d.ArchiveReason).HasMaxLength(500);
            entity.HasIndex(d => new { d.TenantId, d.Code }).IsUnique();
            entity.HasIndex(d => new { d.TenantId, d.Name });
            entity.HasIndex(d => new { d.TenantId, d.Status });
            entity.HasIndex(d => new { d.TenantId, d.ParentDepartmentId });
            entity.HasIndex(d => new { d.TenantId, d.ManagerEmployeeId });
            entity.HasOne(d => d.Parent)
                .WithMany()
                .HasForeignKey(d => d.ParentDepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DepartmentHistory>(entity =>
        {
            entity.Property(h => h.Action).HasMaxLength(80).IsRequired();
            entity.Property(h => h.Entity).HasMaxLength(60);
            entity.Property(h => h.Details).HasMaxLength(1000);
            entity.Property(h => h.PerformedBy).HasMaxLength(256);
            entity.HasIndex(h => new { h.TenantId, h.DepartmentId, h.OccurredAt });
            entity.HasOne(h => h.Department)
                .WithMany()
                .HasForeignKey(h => h.DepartmentId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<DepartmentTransfer>(entity =>
        {
            entity.Property(t => t.Reason).HasMaxLength(500);
            entity.Property(t => t.PerformedBy).HasMaxLength(256);
            entity.HasIndex(t => new { t.TenantId, t.ToDepartmentId, t.CreatedAt });
            entity.HasIndex(t => new { t.TenantId, t.EmployeeId });
            entity.HasOne(t => t.Employee)
                .WithMany()
                .HasForeignKey(t => t.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(t => t.ToDepartment)
                .WithMany()
                .HasForeignKey(t => t.ToDepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Designation>(entity =>
        {
            entity.Property(d => d.Title).HasMaxLength(160).IsRequired();
            entity.HasIndex(d => new { d.TenantId, d.Title }).IsUnique();
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.Property(e => e.EmployeeCode).HasMaxLength(40).IsRequired();
            entity.Property(e => e.FirstName).HasMaxLength(120).IsRequired();
            entity.Property(e => e.MiddleName).HasMaxLength(120);
            entity.Property(e => e.LastName).HasMaxLength(120).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(256).IsRequired();
            entity.Property(e => e.PersonalEmail).HasMaxLength(256);
            entity.Property(e => e.PhoneNumber).HasMaxLength(30);
            entity.Property(e => e.AlternatePhone).HasMaxLength(30);
            entity.Property(e => e.JobTitle).HasMaxLength(160);
            entity.Property(e => e.PhotoUrl).HasMaxLength(512);
            entity.Property(e => e.WorkLocation).HasMaxLength(160);
            entity.Property(e => e.OfficeLocation).HasMaxLength(160);
            entity.Property(e => e.ArchiveReason).HasMaxLength(500);
            entity.HasIndex(e => new { e.TenantId, e.EmployeeCode }).IsUnique();
            entity.HasIndex(e => new { e.TenantId, e.Email }).IsUnique();
            entity.HasIndex(e => new { e.TenantId, e.Status });
            entity.HasIndex(e => new { e.TenantId, e.DepartmentId });
            entity.HasIndex(e => new { e.TenantId, e.ManagerId });
            entity.HasIndex(e => new { e.TenantId, e.DateOfJoining });
            entity.HasIndex(e => new { e.TenantId, e.ArchivedAt });

            entity.HasOne(e => e.Department)
                .WithMany()
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Designation)
                .WithMany()
                .HasForeignKey(e => e.DesignationId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Manager)
                .WithMany()
                .HasForeignKey(e => e.ManagerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<EmployeeDocument>(entity =>
        {
            entity.Property(d => d.Title).HasMaxLength(200).IsRequired();
            entity.Property(d => d.FileName).HasMaxLength(260);
            entity.Property(d => d.FileUrl).HasMaxLength(1024).IsRequired();
            entity.Property(d => d.UploadedBy).HasMaxLength(256);
            entity.Property(d => d.VerifiedBy).HasMaxLength(256);
            entity.Property(d => d.StorageKey).HasMaxLength(400);
            entity.Property(d => d.ContentType).HasMaxLength(120);
            entity.Property(d => d.ChecksumSha256).HasMaxLength(64);
            entity.HasIndex(d => new { d.TenantId, d.EmployeeId });
            entity.HasOne(d => d.Employee)
                .WithMany()
                .HasForeignKey(d => d.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<EmergencyContact>(entity =>
        {
            entity.HasIndex(c => c.EmployeeId).IsUnique();
            entity.HasOne(c => c.Employee)
                .WithMany()
                .HasForeignKey(c => c.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrganizationalUnit>(entity =>
        {
            entity.Property(u => u.Name).HasMaxLength(160).IsRequired();
            entity.Property(u => u.Code).HasMaxLength(40).IsRequired();
            entity.Property(u => u.Status).HasMaxLength(20);
            entity.Property(u => u.Category).HasMaxLength(80);
            entity.Property(u => u.Location).HasMaxLength(160);
            entity.Property(u => u.WorkMode).HasMaxLength(40);
            entity.Property(u => u.ArchiveReason).HasMaxLength(500);
            entity.HasIndex(u => new { u.TenantId, u.Code }).IsUnique();
            entity.HasIndex(u => new { u.TenantId, u.DepartmentId, u.Status });
            entity.HasOne(u => u.Department)
                .WithMany()
                .HasForeignKey(u => u.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<EmployeeAssignment>(entity =>
        {
            entity.HasOne(a => a.OrganizationalUnit)
                .WithMany()
                .HasForeignKey(a => a.OrganizationalUnitId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(a => new { a.EmployeeId, a.OrganizationalUnitId });
        });

        modelBuilder.Entity<EmployeeHistory>(entity =>
        {
            entity.HasIndex(h => new { h.EmployeeId, h.OccurredAt });
        });

        modelBuilder.Entity<AttendancePolicy>(entity =>
        {
            entity.Property(p => p.Name).HasMaxLength(160).IsRequired();
            entity.Property(p => p.WeekendDays).HasMaxLength(120);
        });

        modelBuilder.Entity<AttendanceRecord>(entity =>
        {
            entity.HasIndex(a => new { a.EmployeeId, a.Date }).IsUnique();
            entity.HasIndex(a => new { a.TenantId, a.Date });
            entity.HasOne(a => a.Employee)
                .WithMany()
                .HasForeignKey(a => a.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<LeaveType>(entity =>
        {
            entity.Property(t => t.Name).HasMaxLength(120).IsRequired();
            entity.Property(t => t.Code).HasMaxLength(40).IsRequired();
            entity.Property(t => t.Color).HasMaxLength(16);
            entity.HasIndex(t => new { t.TenantId, t.Code }).IsUnique();
        });

        modelBuilder.Entity<ProjectTypeOption>(entity =>
        {
            entity.Property(t => t.Name).HasMaxLength(100).IsRequired();
            entity.Property(t => t.NormalizedName).HasMaxLength(100).IsRequired();
            entity.HasIndex(t => new { t.TenantId, t.NormalizedName }).IsUnique();
        });

        modelBuilder.Entity<LeavePolicy>(entity =>
        {
            entity.Property(p => p.Name).HasMaxLength(160).IsRequired();
            entity.HasOne(p => p.LeaveType)
                .WithMany()
                .HasForeignKey(p => p.LeaveTypeId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<LeaveBalance>(entity =>
        {
            entity.HasIndex(b => new { b.EmployeeId, b.LeaveTypeId, b.Year }).IsUnique();
            entity.HasOne(b => b.Employee)
                .WithMany()
                .HasForeignKey(b => b.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(b => b.LeaveType)
                .WithMany()
                .HasForeignKey(b => b.LeaveTypeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LeaveRequest>(entity =>
        {
            entity.Property(r => r.Reason).HasMaxLength(1024).IsRequired();
            entity.HasIndex(r => new { r.TenantId, r.EmployeeId, r.StartDate });
        });

        modelBuilder.Entity<SalaryStructure>(entity =>
        {
            entity.Property(s => s.Basic).HasPrecision(18, 2);
            entity.Property(s => s.Hra).HasPrecision(18, 2);
            entity.Property(s => s.Conveyance).HasPrecision(18, 2);
            entity.Property(s => s.MedicalAllowance).HasPrecision(18, 2);
            entity.Property(s => s.SpecialAllowance).HasPrecision(18, 2);
            entity.Property(s => s.ProvidentFund).HasPrecision(18, 2);
            entity.Property(s => s.ProfessionalTax).HasPrecision(18, 2);
            entity.Property(s => s.Tds).HasPrecision(18, 2);
            entity.Property(s => s.Gross).HasPrecision(18, 2);
            entity.Property(s => s.Net).HasPrecision(18, 2);
            entity.HasIndex(s => new { s.EmployeeId, s.EffectiveFrom });
        });

        modelBuilder.Entity<PayrollRun>(entity =>
        {
            entity.Property(r => r.TotalGross).HasPrecision(18, 2);
            entity.Property(r => r.TotalDeductions).HasPrecision(18, 2);
            entity.Property(r => r.TotalNet).HasPrecision(18, 2);
            entity.HasIndex(r => new { r.TenantId, r.Year, r.Month }).IsUnique();
            entity.HasMany(r => r.Payslips)
                .WithOne(p => p.PayrollRun!)
                .HasForeignKey(p => p.PayrollRunId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Payslip>(entity =>
        {
            entity.Property(p => p.Basic).HasPrecision(18, 2);
            entity.Property(p => p.Hra).HasPrecision(18, 2);
            entity.Property(p => p.Allowances).HasPrecision(18, 2);
            entity.Property(p => p.Gross).HasPrecision(18, 2);
            entity.Property(p => p.ProvidentFund).HasPrecision(18, 2);
            entity.Property(p => p.ProfessionalTax).HasPrecision(18, 2);
            entity.Property(p => p.Tds).HasPrecision(18, 2);
            entity.Property(p => p.OtherDeductions).HasPrecision(18, 2);
            entity.Property(p => p.Net).HasPrecision(18, 2);
            entity.HasIndex(p => new { p.PayrollRunId, p.EmployeeId }).IsUnique();
        });

        modelBuilder.Entity<AssetCategory>(entity =>
        {
            entity.Property(c => c.Name).HasMaxLength(160).IsRequired();
            entity.Property(c => c.DepreciationRate).HasPrecision(5, 2);
            entity.HasIndex(c => new { c.TenantId, c.Name }).IsUnique();
        });

        modelBuilder.Entity<Asset>(entity =>
        {
            entity.Property(a => a.AssetTag).HasMaxLength(64).IsRequired();
            entity.Property(a => a.Name).HasMaxLength(200).IsRequired();
            entity.Property(a => a.PurchaseCost).HasPrecision(18, 2);
            entity.HasIndex(a => new { a.TenantId, a.AssetTag }).IsUnique();
            entity.HasOne(a => a.Category)
                .WithMany()
                .HasForeignKey(a => a.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AssetAssignment>(entity =>
        {
            entity.HasOne(a => a.Asset)
                .WithMany()
                .HasForeignKey(a => a.AssetId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(a => a.Employee)
                .WithMany()
                .HasForeignKey(a => a.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<AssetRequest>(entity =>
        {
            entity.HasOne(r => r.Employee)
                .WithMany()
                .HasForeignKey(r => r.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(r => r.AssetCategory)
                .WithMany()
                .HasForeignKey(r => r.AssetCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ExpenseCategory>(entity =>
        {
            entity.Property(c => c.Name).HasMaxLength(160).IsRequired();
            entity.Property(c => c.Code).HasMaxLength(40).IsRequired();
            entity.Property(c => c.MaxAmountPerClaim).HasPrecision(18, 2);
            entity.HasIndex(c => new { c.TenantId, c.Code }).IsUnique();
        });

        modelBuilder.Entity<Expense>(entity =>
        {
            entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Amount).HasPrecision(18, 2);
            entity.HasIndex(e => new { e.TenantId, e.EmployeeId, e.ExpenseDate });
            entity.HasOne(e => e.Employee)
                .WithMany()
                .HasForeignKey(e => e.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(e => e.Category)
                .WithMany()
                .HasForeignKey(e => e.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<JobRequisition>(entity =>
        {
            entity.Property(r => r.Title).HasMaxLength(200).IsRequired();
            entity.HasIndex(r => new { r.TenantId, r.Status });
        });

        modelBuilder.Entity<JobPosting>(entity =>
        {
            entity.Property(j => j.Title).HasMaxLength(200).IsRequired();
            entity.Property(j => j.Slug).HasMaxLength(220).IsRequired();
            entity.Property(j => j.SalaryMin).HasPrecision(18, 2);
            entity.Property(j => j.SalaryMax).HasPrecision(18, 2);
            entity.HasIndex(j => new { j.TenantId, j.Slug }).IsUnique();
            entity.HasOne(j => j.Requisition)
                .WithMany()
                .HasForeignKey(j => j.RequisitionId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Candidate>(entity =>
        {
            entity.Property(c => c.FirstName).HasMaxLength(120).IsRequired();
            entity.Property(c => c.LastName).HasMaxLength(120).IsRequired();
            entity.Property(c => c.Email).HasMaxLength(256).IsRequired();
            entity.Property(c => c.CurrentCtc).HasPrecision(18, 2);
            entity.Property(c => c.ExpectedCtc).HasPrecision(18, 2);
            entity.HasIndex(c => new { c.TenantId, c.Email });
        });

        modelBuilder.Entity<JobApplication>(entity =>
        {
            entity.HasIndex(a => new { a.JobPostingId, a.CandidateId }).IsUnique();
            entity.HasOne(a => a.JobPosting)
                .WithMany()
                .HasForeignKey(a => a.JobPostingId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(a => a.Candidate)
                .WithMany()
                .HasForeignKey(a => a.CandidateId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Interview>(entity =>
        {
            entity.HasOne(i => i.Application)
                .WithMany()
                .HasForeignKey(i => i.ApplicationId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<InterviewFeedback>(entity =>
        {
            entity.HasOne(f => f.Interview)
                .WithMany()
                .HasForeignKey(f => f.InterviewId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Offer>(entity =>
        {
            entity.Property(o => o.Position).HasMaxLength(200).IsRequired();
            entity.Property(o => o.Salary).HasPrecision(18, 2);
            entity.Property(o => o.Token).HasMaxLength(64).IsRequired();
            entity.HasIndex(o => o.Token).IsUnique();
            entity.HasOne(o => o.Candidate)
                .WithMany()
                .HasForeignKey(o => o.CandidateId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(o => o.Application)
                .WithMany()
                .HasForeignKey(o => o.ApplicationId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.Property(p => p.Name).HasMaxLength(200).IsRequired();
            entity.Property(p => p.Code).HasMaxLength(40).IsRequired();
            entity.Property(p => p.BudgetAmount).HasPrecision(18, 2);
            entity.Property(p => p.HourlyRate).HasPrecision(18, 2);
            entity.HasIndex(p => new { p.TenantId, p.Code }).IsUnique();
        });

        modelBuilder.Entity<ProjectMember>(entity =>
        {
            entity.HasIndex(m => new { m.ProjectId, m.EmployeeId }).IsUnique();
            entity.HasOne(m => m.Project)
                .WithMany()
                .HasForeignKey(m => m.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(m => m.Employee)
                .WithMany()
                .HasForeignKey(m => m.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.Property(t => t.Title).HasMaxLength(240).IsRequired();
            entity.HasIndex(t => new { t.ProjectId, t.Status });
            entity.HasOne(t => t.Project)
                .WithMany()
                .HasForeignKey(t => t.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ProjectBudgetAdjustment>(entity =>
        {
            entity.Property(b => b.Title).HasMaxLength(200).IsRequired();
            entity.Property(b => b.AmountDelta).HasPrecision(18, 2);
            entity.HasOne(b => b.Project)
                .WithMany()
                .HasForeignKey(b => b.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<TimeLog>(entity =>
        {
            entity.HasIndex(l => new { l.ProjectId, l.Date });
            entity.HasOne(l => l.Project)
                .WithMany()
                .HasForeignKey(l => l.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasOne(l => l.Task)
                .WithMany()
                .HasForeignKey(l => l.TaskId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.Property(c => c.Name).HasMaxLength(200).IsRequired();
            entity.Property(c => c.Email).HasMaxLength(256).IsRequired();
            entity.HasIndex(c => new { c.TenantId, c.Email }).IsUnique();
        });

        modelBuilder.Entity<Announcement>(entity =>
        {
            entity.Property(a => a.Title).HasMaxLength(240).IsRequired();
            entity.HasIndex(a => new { a.TenantId, a.IsPublished });
        });

        modelBuilder.Entity<Notification>(entity =>
        {
            entity.Property(n => n.Title).HasMaxLength(240).IsRequired();
            entity.HasIndex(n => new { n.TenantId, n.UserId, n.IsRead });
        });

        modelBuilder.Entity<OnboardingRequest>(entity =>
        {
            entity.Property(o => o.CompanyName).HasMaxLength(200).IsRequired();
            entity.Property(o => o.OwnerEmail).HasMaxLength(256).IsRequired();
        });

        modelBuilder.Entity<IpAllowlistEntry>(entity =>
        {
            entity.Property(e => e.IpAddress).HasMaxLength(64).IsRequired();
            entity.HasIndex(e => new { e.TenantId, e.IpAddress }).IsUnique();
        });

        modelBuilder.Entity<RegularizationRequest>(entity =>
        {
            entity.Property(r => r.Reason).HasMaxLength(1024).IsRequired();
            entity.HasIndex(r => new { r.TenantId, r.EmployeeId, r.Date });
        });

        modelBuilder.Entity<ReportingRelationship>(entity =>
        {
            entity.HasIndex(r => new { r.EmployeeId, r.ManagerId, r.RelationshipType }).IsUnique();
        });

        modelBuilder.Entity<LeavePolicyAssignment>(entity =>
        {
            entity.HasIndex(a => new { a.LeavePolicyId, a.EmployeeId });
        });

        modelBuilder.Entity<EmployeeDraft>(entity =>
        {
            entity.HasIndex(d => new { d.TenantId, d.OwnerUserId, d.Status });
        });

        modelBuilder.Entity<EmployeeChecklist>(entity =>
        {
            entity.Property(c => c.TemplateName).HasMaxLength(160);
            entity.Property(c => c.Notes).HasMaxLength(1000);
            entity.HasIndex(c => new { c.TenantId, c.EmployeeId, c.Kind });
            entity.HasOne(c => c.Employee)
                .WithMany()
                .HasForeignKey(c => c.EmployeeId)
                .OnDelete(DeleteBehavior.Cascade);
            entity.HasMany(c => c.Tasks)
                .WithOne(t => t.Checklist!)
                .HasForeignKey(t => t.ChecklistId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<EmployeeChecklistTask>(entity =>
        {
            entity.Property(t => t.Title).HasMaxLength(200).IsRequired();
            entity.Property(t => t.Description).HasMaxLength(1000);
            entity.Property(t => t.Category).HasMaxLength(80);
            entity.Property(t => t.CompletedBy).HasMaxLength(256);
            entity.Property(t => t.Notes).HasMaxLength(1000);
            entity.HasIndex(t => new { t.ChecklistId, t.SortOrder });
        });
    }
}
