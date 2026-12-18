CREATE TABLE IF NOT EXISTS "__EFMigrationsHistory" (
    "MigrationId" character varying(150) NOT NULL,
    "ProductVersion" character varying(32) NOT NULL,
    CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY ("MigrationId")
);

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "Announcements" (
        "Id" uuid NOT NULL,
        "Title" character varying(240) NOT NULL,
        "Body" text NOT NULL,
        "Audience" text NOT NULL,
        "IsPublished" boolean NOT NULL,
        "PublishedAt" timestamp with time zone,
        "ExpiresAt" timestamp with time zone,
        "AuthorUserId" uuid,
        "IsPinned" boolean NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_Announcements" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "AssetCategories" (
        "Id" uuid NOT NULL,
        "Name" character varying(160) NOT NULL,
        "Description" text,
        "DepreciationRate" numeric(5,2) NOT NULL,
        "IsActive" boolean NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_AssetCategories" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "AttendancePolicies" (
        "Id" uuid NOT NULL,
        "Name" character varying(160) NOT NULL,
        "DepartmentId" uuid,
        "WorkStartTime" time without time zone NOT NULL,
        "WorkEndTime" time without time zone NOT NULL,
        "GraceMinutes" integer NOT NULL,
        "MinimumHours" double precision NOT NULL,
        "HalfDayHours" double precision NOT NULL,
        "WeekendDays" character varying(120) NOT NULL,
        "AllowRemote" boolean NOT NULL,
        "IpRestricted" boolean NOT NULL,
        "IsDefault" boolean NOT NULL,
        "IsActive" boolean NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_AttendancePolicies" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "Candidates" (
        "Id" uuid NOT NULL,
        "FirstName" character varying(120) NOT NULL,
        "LastName" character varying(120) NOT NULL,
        "Email" character varying(256) NOT NULL,
        "Phone" text NOT NULL,
        "ResumeUrl" text,
        "LinkedInUrl" text,
        "Source" text NOT NULL,
        "CurrentCompany" text,
        "ExperienceYears" double precision NOT NULL,
        "CurrentCtc" numeric(18,2),
        "ExpectedCtc" numeric(18,2),
        "Notes" text,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_Candidates" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "Customers" (
        "Id" uuid NOT NULL,
        "Name" character varying(200) NOT NULL,
        "ContactName" text,
        "Email" character varying(256) NOT NULL,
        "Phone" text,
        "Company" text,
        "Address" text,
        "TaxId" text,
        "Notes" text,
        "IsActive" boolean NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_Customers" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "Departments" (
        "Id" uuid NOT NULL,
        "Name" character varying(160) NOT NULL,
        "Code" character varying(40) NOT NULL,
        "Description" text,
        "ParentDepartmentId" uuid,
        "ManagerEmployeeId" uuid,
        "IsActive" boolean NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_Departments" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "Designations" (
        "Id" uuid NOT NULL,
        "Title" character varying(160) NOT NULL,
        "Level" integer NOT NULL,
        "Description" text,
        "IsActive" boolean NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_Designations" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "EmployeeDrafts" (
        "Id" uuid NOT NULL,
        "OwnerUserId" uuid NOT NULL,
        "CurrentStep" integer NOT NULL,
        "DataJson" text NOT NULL,
        "Status" text NOT NULL,
        "SubmittedEmployeeId" uuid,
        "ReviewNotes" text,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_EmployeeDrafts" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "EmployeeHistory" (
        "Id" uuid NOT NULL,
        "EmployeeId" uuid NOT NULL,
        "Action" text NOT NULL,
        "Details" text,
        "PerformedBy" text NOT NULL,
        "OccurredAt" timestamp with time zone NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_EmployeeHistory" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "ExpenseCategories" (
        "Id" uuid NOT NULL,
        "Name" character varying(160) NOT NULL,
        "Code" character varying(40) NOT NULL,
        "RequiresReceipt" boolean NOT NULL,
        "MaxAmountPerClaim" numeric(18,2),
        "IsActive" boolean NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_ExpenseCategories" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "IpAllowlist" (
        "Id" uuid NOT NULL,
        "IpAddress" character varying(64) NOT NULL,
        "Label" text,
        "IsActive" boolean NOT NULL,
        "ExpiresAt" timestamp with time zone,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_IpAllowlist" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "JobRequisitions" (
        "Id" uuid NOT NULL,
        "Title" character varying(200) NOT NULL,
        "DepartmentId" uuid NOT NULL,
        "DesignationId" uuid,
        "Headcount" integer NOT NULL,
        "EmploymentType" text NOT NULL,
        "Priority" text NOT NULL,
        "Status" text NOT NULL,
        "Justification" text,
        "RequestedByUserId" uuid NOT NULL,
        "ApprovedByUserId" uuid,
        "ApprovedAt" timestamp with time zone,
        "TargetDate" date,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_JobRequisitions" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "LeavePolicyAssignments" (
        "Id" uuid NOT NULL,
        "LeavePolicyId" uuid NOT NULL,
        "DepartmentId" uuid,
        "EmployeeId" uuid,
        "AssignedAt" timestamp with time zone NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_LeavePolicyAssignments" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "LeaveTypes" (
        "Id" uuid NOT NULL,
        "Name" character varying(120) NOT NULL,
        "Code" character varying(40) NOT NULL,
        "IsPaid" boolean NOT NULL,
        "RequiresApproval" boolean NOT NULL,
        "MaxDaysPerRequest" integer,
        "CarryForward" boolean NOT NULL,
        "Color" character varying(16) NOT NULL,
        "IsActive" boolean NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_LeaveTypes" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "LoginAudits" (
        "Id" uuid NOT NULL,
        "TenantId" uuid,
        "UserId" uuid,
        "Email" character varying(256) NOT NULL,
        "IpAddress" text,
        "UserAgent" text,
        "Success" boolean NOT NULL,
        "OccurredAt" timestamp with time zone NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        CONSTRAINT "PK_LoginAudits" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "Notifications" (
        "Id" uuid NOT NULL,
        "UserId" uuid,
        "Title" character varying(240) NOT NULL,
        "Message" text NOT NULL,
        "Type" text NOT NULL,
        "IsRead" boolean NOT NULL,
        "Link" text,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_Notifications" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "OnboardingRequests" (
        "Id" uuid NOT NULL,
        "CompanyName" character varying(200) NOT NULL,
        "Slug" text,
        "OwnerName" text NOT NULL,
        "OwnerEmail" character varying(256) NOT NULL,
        "Phone" text,
        "EmployeeCount" integer NOT NULL,
        "PlanId" uuid,
        "Message" text,
        "Status" text NOT NULL,
        "Notes" text,
        "TenantId" uuid,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        CONSTRAINT "PK_OnboardingRequests" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "OrganizationalUnits" (
        "Id" uuid NOT NULL,
        "Name" character varying(160) NOT NULL,
        "Code" character varying(40) NOT NULL,
        "Type" text NOT NULL,
        "ParentId" uuid,
        "HeadEmployeeId" uuid,
        "Description" text,
        "IsArchived" boolean NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_OrganizationalUnits" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "Payments" (
        "Id" uuid NOT NULL,
        "TenantId" uuid NOT NULL,
        "SubscriptionId" uuid,
        "InvoiceNumber" character varying(64) NOT NULL,
        "Amount" numeric(18,2) NOT NULL,
        "Currency" text NOT NULL,
        "Status" text NOT NULL,
        "Method" text NOT NULL,
        "DueAt" timestamp with time zone NOT NULL,
        "PaidAt" timestamp with time zone,
        "Reference" text,
        "Notes" text,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        CONSTRAINT "PK_Payments" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "PayrollRuns" (
        "Id" uuid NOT NULL,
        "Month" integer NOT NULL,
        "Year" integer NOT NULL,
        "Status" text NOT NULL,
        "TotalGross" numeric(18,2) NOT NULL,
        "TotalDeductions" numeric(18,2) NOT NULL,
        "TotalNet" numeric(18,2) NOT NULL,
        "EmployeeCount" integer NOT NULL,
        "ProcessedAt" timestamp with time zone,
        "ProcessedByUserId" uuid,
        "Notes" text,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_PayrollRuns" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "Permissions" (
        "Id" uuid NOT NULL,
        "Key" character varying(120) NOT NULL,
        "Module" text NOT NULL,
        "Action" text NOT NULL,
        "Description" text,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        CONSTRAINT "PK_Permissions" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "Plans" (
        "Id" uuid NOT NULL,
        "Name" character varying(120) NOT NULL,
        "Slug" character varying(120) NOT NULL,
        "Description" text,
        "PriceMonthly" numeric(18,2) NOT NULL,
        "PriceYearly" numeric(18,2) NOT NULL,
        "MaxUsers" integer,
        "MaxStorageGb" integer NOT NULL,
        "Features" text[] NOT NULL,
        "IsActive" boolean NOT NULL,
        "IsPopular" boolean NOT NULL,
        "DisplayOrder" integer NOT NULL,
        "CtaText" text NOT NULL,
        "AccentColor" text NOT NULL,
        "TrialDays" integer NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        CONSTRAINT "PK_Plans" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "Projects" (
        "Id" uuid NOT NULL,
        "Name" character varying(200) NOT NULL,
        "Code" character varying(40) NOT NULL,
        "ClientName" text,
        "CustomerId" uuid,
        "Description" text,
        "Priority" text NOT NULL,
        "ProjectType" text NOT NULL,
        "StartDate" date NOT NULL,
        "EndDate" date,
        "Status" text NOT NULL,
        "BudgetedHours" double precision NOT NULL,
        "BillableHoursBudget" double precision NOT NULL,
        "BudgetAmount" numeric(18,2),
        "HourlyRate" numeric(18,2),
        "ManagerEmployeeId" uuid,
        "DepartmentId" uuid,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_Projects" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "RegularizationRequests" (
        "Id" uuid NOT NULL,
        "EmployeeId" uuid NOT NULL,
        "AttendanceRecordId" uuid,
        "Date" date NOT NULL,
        "RequestedClockIn" timestamp with time zone,
        "RequestedClockOut" timestamp with time zone,
        "Reason" character varying(1024) NOT NULL,
        "Status" text NOT NULL,
        "ReviewedByUserId" uuid,
        "ReviewedAt" timestamp with time zone,
        "ReviewComment" text,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_RegularizationRequests" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "ReportingRelationships" (
        "Id" uuid NOT NULL,
        "EmployeeId" uuid NOT NULL,
        "ManagerId" uuid NOT NULL,
        "RelationshipType" text NOT NULL,
        "IsPrimary" boolean NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_ReportingRelationships" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "Roles" (
        "Id" uuid NOT NULL,
        "TenantId" uuid NOT NULL,
        "Name" character varying(120) NOT NULL,
        "Description" text,
        "IsSystem" boolean NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        CONSTRAINT "PK_Roles" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "SupportTickets" (
        "Id" uuid NOT NULL,
        "TenantId" uuid,
        "Subject" character varying(240) NOT NULL,
        "Description" text NOT NULL,
        "Priority" text NOT NULL,
        "Status" text NOT NULL,
        "CreatedByEmail" text NOT NULL,
        "AssignedTo" text,
        "ResolvedAt" timestamp with time zone,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        CONSTRAINT "PK_SupportTickets" PRIMARY KEY ("Id")
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "Assets" (
        "Id" uuid NOT NULL,
        "AssetTag" character varying(64) NOT NULL,
        "Name" character varying(200) NOT NULL,
        "CategoryId" uuid NOT NULL,
        "Manufacturer" text,
        "Model" text,
        "SerialNumber" text,
        "PurchaseDate" date,
        "PurchaseCost" numeric(18,2) NOT NULL,
        "Condition" text NOT NULL,
        "Status" text NOT NULL,
        "AssignedToEmployeeId" uuid,
        "AssignedAt" timestamp with time zone,
        "Location" text,
        "Notes" text,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_Assets" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Assets_AssetCategories_CategoryId" FOREIGN KEY ("CategoryId") REFERENCES "AssetCategories" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "Employees" (
        "Id" uuid NOT NULL,
        "UserId" uuid,
        "EmployeeCode" character varying(40) NOT NULL,
        "FirstName" character varying(120) NOT NULL,
        "MiddleName" text,
        "LastName" character varying(120) NOT NULL,
        "Email" character varying(256) NOT NULL,
        "PersonalEmail" text,
        "PhoneNumber" text NOT NULL,
        "AlternatePhone" text,
        "DateOfBirth" timestamp with time zone,
        "Gender" text,
        "MaritalStatus" text,
        "DateOfJoining" timestamp with time zone NOT NULL,
        "EmploymentType" text NOT NULL,
        "Status" text NOT NULL,
        "DepartmentId" uuid NOT NULL,
        "DesignationId" uuid NOT NULL,
        "ManagerId" uuid,
        "WorkLocation" text,
        "OfficeLocation" text,
        "Address" text,
        "City" text,
        "Country" text,
        "BankName" text,
        "BankAccountNumber" text,
        "TaxId" text,
        "ProbationEndsAt" timestamp with time zone,
        "ExitDate" timestamp with time zone,
        "PhotoUrl" text,
        "OnboardingStatus" text NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_Employees" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Employees_Departments_DepartmentId" FOREIGN KEY ("DepartmentId") REFERENCES "Departments" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_Employees_Designations_DesignationId" FOREIGN KEY ("DesignationId") REFERENCES "Designations" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_Employees_Employees_ManagerId" FOREIGN KEY ("ManagerId") REFERENCES "Employees" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "JobPostings" (
        "Id" uuid NOT NULL,
        "RequisitionId" uuid NOT NULL,
        "Title" character varying(200) NOT NULL,
        "Slug" character varying(220) NOT NULL,
        "Description" text NOT NULL,
        "Requirements" text NOT NULL,
        "Location" text NOT NULL,
        "EmploymentType" text NOT NULL,
        "SalaryMin" numeric(18,2),
        "SalaryMax" numeric(18,2),
        "Currency" text NOT NULL,
        "Status" text NOT NULL,
        "PublishedAt" timestamp with time zone,
        "ClosedAt" timestamp with time zone,
        "Openings" integer NOT NULL,
        "HiringManagerEmployeeId" uuid,
        "DepartmentId" uuid,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_JobPostings" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_JobPostings_JobRequisitions_RequisitionId" FOREIGN KEY ("RequisitionId") REFERENCES "JobRequisitions" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "LeavePolicies" (
        "Id" uuid NOT NULL,
        "Name" character varying(160) NOT NULL,
        "LeaveTypeId" uuid NOT NULL,
        "AnnualEntitlement" double precision NOT NULL,
        "AccrualFrequency" text NOT NULL,
        "MaxCarryForwardDays" double precision NOT NULL,
        "DepartmentId" uuid,
        "IsDefault" boolean NOT NULL,
        "IsActive" boolean NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_LeavePolicies" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_LeavePolicies_LeaveTypes_LeaveTypeId" FOREIGN KEY ("LeaveTypeId") REFERENCES "LeaveTypes" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "EmployeeAssignments" (
        "Id" uuid NOT NULL,
        "EmployeeId" uuid NOT NULL,
        "OrganizationalUnitId" uuid NOT NULL,
        "Role" text NOT NULL,
        "IsPrimary" boolean NOT NULL,
        "StartDate" timestamp with time zone NOT NULL,
        "EndDate" timestamp with time zone,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_EmployeeAssignments" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_EmployeeAssignments_OrganizationalUnits_OrganizationalUnitId" FOREIGN KEY ("OrganizationalUnitId") REFERENCES "OrganizationalUnits" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "Subscriptions" (
        "Id" uuid NOT NULL,
        "TenantId" uuid NOT NULL,
        "PlanId" uuid NOT NULL,
        "BillingCycle" text NOT NULL,
        "Status" text NOT NULL,
        "StartsAt" timestamp with time zone NOT NULL,
        "EndsAt" timestamp with time zone,
        "Amount" numeric(18,2) NOT NULL,
        "Currency" text NOT NULL,
        "CancelledAt" timestamp with time zone,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        CONSTRAINT "PK_Subscriptions" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Subscriptions_Plans_PlanId" FOREIGN KEY ("PlanId") REFERENCES "Plans" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "Tenants" (
        "Id" uuid NOT NULL,
        "CompanyName" character varying(200) NOT NULL,
        "Slug" character varying(120) NOT NULL,
        "CustomDomain" text,
        "Status" text NOT NULL,
        "PlanId" uuid,
        "OwnerName" text NOT NULL,
        "OwnerEmail" character varying(256) NOT NULL,
        "Phone" text,
        "Website" text,
        "Country" text,
        "Timezone" text NOT NULL,
        "Currency" text NOT NULL,
        "LogoUrl" text,
        "TrialEndsAt" timestamp with time zone,
        "MaxUsers" integer,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        CONSTRAINT "PK_Tenants" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Tenants_Plans_PlanId" FOREIGN KEY ("PlanId") REFERENCES "Plans" ("Id") ON DELETE SET NULL
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "ProjectBudgetAdjustments" (
        "Id" uuid NOT NULL,
        "ProjectId" uuid NOT NULL,
        "Title" character varying(200) NOT NULL,
        "Description" text,
        "RequestedByEmployeeId" uuid NOT NULL,
        "HoursDelta" double precision NOT NULL,
        "AmountDelta" numeric(18,2) NOT NULL,
        "Status" text NOT NULL,
        "ApprovedByEmployeeId" uuid,
        "ApprovedAt" timestamp with time zone,
        "Comments" text,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_ProjectBudgetAdjustments" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_ProjectBudgetAdjustments_Projects_ProjectId" FOREIGN KEY ("ProjectId") REFERENCES "Projects" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "TaskItems" (
        "Id" uuid NOT NULL,
        "ProjectId" uuid NOT NULL,
        "ParentTaskId" uuid,
        "Title" character varying(240) NOT NULL,
        "Description" text,
        "Status" text NOT NULL,
        "Priority" text NOT NULL,
        "EstimatedHours" double precision NOT NULL,
        "ActualHours" double precision NOT NULL,
        "AssignedToEmployeeId" uuid,
        "DueDate" date,
        "CompletedAt" timestamp with time zone,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_TaskItems" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_TaskItems_Projects_ProjectId" FOREIGN KEY ("ProjectId") REFERENCES "Projects" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "RolePermissions" (
        "Id" uuid NOT NULL,
        "RoleId" uuid NOT NULL,
        "PermissionId" uuid NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        CONSTRAINT "PK_RolePermissions" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_RolePermissions_Permissions_PermissionId" FOREIGN KEY ("PermissionId") REFERENCES "Permissions" ("Id") ON DELETE CASCADE,
        CONSTRAINT "FK_RolePermissions_Roles_RoleId" FOREIGN KEY ("RoleId") REFERENCES "Roles" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "Users" (
        "Id" uuid NOT NULL,
        "TenantId" uuid,
        "Email" character varying(256) NOT NULL,
        "PasswordHash" character varying(512) NOT NULL,
        "FirstName" character varying(120) NOT NULL,
        "LastName" character varying(120) NOT NULL,
        "PhoneNumber" text,
        "RoleId" uuid,
        "IsPlatformAdmin" boolean NOT NULL,
        "IsActive" boolean NOT NULL,
        "EmailVerified" boolean NOT NULL,
        "OtpCode" text,
        "OtpExpiresAt" timestamp with time zone,
        "LastLoginIp" text,
        "LastLoginAt" timestamp with time zone,
        "FailedLoginAttempts" integer NOT NULL,
        "LockoutEndsAt" timestamp with time zone,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        CONSTRAINT "PK_Users" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Users_Roles_RoleId" FOREIGN KEY ("RoleId") REFERENCES "Roles" ("Id") ON DELETE SET NULL
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "TicketMessages" (
        "Id" uuid NOT NULL,
        "TicketId" uuid NOT NULL,
        "AuthorEmail" text NOT NULL,
        "Body" text NOT NULL,
        "IsInternal" boolean NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        CONSTRAINT "PK_TicketMessages" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_TicketMessages_SupportTickets_TicketId" FOREIGN KEY ("TicketId") REFERENCES "SupportTickets" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "AssetAssignments" (
        "Id" uuid NOT NULL,
        "AssetId" uuid NOT NULL,
        "EmployeeId" uuid NOT NULL,
        "AssignedAt" timestamp with time zone NOT NULL,
        "ReturnedAt" timestamp with time zone,
        "ConditionOnAssign" text NOT NULL,
        "ConditionOnReturn" text,
        "Notes" text,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_AssetAssignments" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_AssetAssignments_Assets_AssetId" FOREIGN KEY ("AssetId") REFERENCES "Assets" ("Id") ON DELETE CASCADE,
        CONSTRAINT "FK_AssetAssignments_Employees_EmployeeId" FOREIGN KEY ("EmployeeId") REFERENCES "Employees" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "AssetRequests" (
        "Id" uuid NOT NULL,
        "EmployeeId" uuid NOT NULL,
        "AssetCategoryId" uuid NOT NULL,
        "AssetId" uuid,
        "Justification" text NOT NULL,
        "Status" text NOT NULL,
        "ReviewedByUserId" uuid,
        "ReviewedAt" timestamp with time zone,
        "ReviewComment" text,
        "FulfilledAssetId" uuid,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_AssetRequests" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_AssetRequests_AssetCategories_AssetCategoryId" FOREIGN KEY ("AssetCategoryId") REFERENCES "AssetCategories" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_AssetRequests_Employees_EmployeeId" FOREIGN KEY ("EmployeeId") REFERENCES "Employees" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "AttendanceRecords" (
        "Id" uuid NOT NULL,
        "EmployeeId" uuid NOT NULL,
        "Date" date NOT NULL,
        "ClockIn" timestamp with time zone,
        "ClockOut" timestamp with time zone,
        "TotalMinutes" integer NOT NULL,
        "Status" text NOT NULL,
        "WorkMode" text NOT NULL,
        "IpAddress" text,
        "PolicyId" uuid,
        "Notes" text,
        "IsRegularized" boolean NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_AttendanceRecords" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_AttendanceRecords_Employees_EmployeeId" FOREIGN KEY ("EmployeeId") REFERENCES "Employees" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "EmergencyContacts" (
        "Id" uuid NOT NULL,
        "EmployeeId" uuid NOT NULL,
        "Name" text NOT NULL,
        "Relationship" text NOT NULL,
        "PhoneNumber" text NOT NULL,
        "Email" text,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_EmergencyContacts" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_EmergencyContacts_Employees_EmployeeId" FOREIGN KEY ("EmployeeId") REFERENCES "Employees" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "EmployeeDocuments" (
        "Id" uuid NOT NULL,
        "EmployeeId" uuid NOT NULL,
        "Type" text NOT NULL,
        "Title" character varying(200) NOT NULL,
        "FileName" text NOT NULL,
        "FileUrl" character varying(1024) NOT NULL,
        "IssuedAt" timestamp with time zone,
        "ExpiresAt" timestamp with time zone,
        "IsVerified" boolean NOT NULL,
        "Notes" text,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_EmployeeDocuments" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_EmployeeDocuments_Employees_EmployeeId" FOREIGN KEY ("EmployeeId") REFERENCES "Employees" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "Expenses" (
        "Id" uuid NOT NULL,
        "EmployeeId" uuid NOT NULL,
        "CategoryId" uuid NOT NULL,
        "Title" character varying(200) NOT NULL,
        "Description" text,
        "Amount" numeric(18,2) NOT NULL,
        "Currency" text NOT NULL,
        "ExpenseDate" date NOT NULL,
        "Status" text NOT NULL,
        "ReceiptUrl" text,
        "SubmittedAt" timestamp with time zone,
        "ReviewedByUserId" uuid,
        "ReviewedAt" timestamp with time zone,
        "ReviewComment" text,
        "ReimbursedAt" timestamp with time zone,
        "PaymentReference" text,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_Expenses" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Expenses_Employees_EmployeeId" FOREIGN KEY ("EmployeeId") REFERENCES "Employees" ("Id") ON DELETE CASCADE,
        CONSTRAINT "FK_Expenses_ExpenseCategories_CategoryId" FOREIGN KEY ("CategoryId") REFERENCES "ExpenseCategories" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "LeaveBalances" (
        "Id" uuid NOT NULL,
        "EmployeeId" uuid NOT NULL,
        "LeaveTypeId" uuid NOT NULL,
        "Year" integer NOT NULL,
        "EntitledDays" double precision NOT NULL,
        "UsedDays" double precision NOT NULL,
        "CarriedForwardDays" double precision NOT NULL,
        "AdjustedDays" double precision NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_LeaveBalances" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_LeaveBalances_Employees_EmployeeId" FOREIGN KEY ("EmployeeId") REFERENCES "Employees" ("Id") ON DELETE CASCADE,
        CONSTRAINT "FK_LeaveBalances_LeaveTypes_LeaveTypeId" FOREIGN KEY ("LeaveTypeId") REFERENCES "LeaveTypes" ("Id") ON DELETE RESTRICT
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "LeaveRequests" (
        "Id" uuid NOT NULL,
        "EmployeeId" uuid NOT NULL,
        "LeaveTypeId" uuid NOT NULL,
        "StartDate" date NOT NULL,
        "EndDate" date NOT NULL,
        "TotalDays" double precision NOT NULL,
        "Reason" character varying(1024) NOT NULL,
        "ContactNumber" text,
        "HandoverToEmployeeId" uuid,
        "Status" text NOT NULL,
        "AppliedAt" timestamp with time zone NOT NULL,
        "ReviewedByUserId" uuid,
        "ReviewedAt" timestamp with time zone,
        "RejectionReason" text,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_LeaveRequests" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_LeaveRequests_Employees_EmployeeId" FOREIGN KEY ("EmployeeId") REFERENCES "Employees" ("Id") ON DELETE CASCADE,
        CONSTRAINT "FK_LeaveRequests_LeaveTypes_LeaveTypeId" FOREIGN KEY ("LeaveTypeId") REFERENCES "LeaveTypes" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "Payslips" (
        "Id" uuid NOT NULL,
        "PayrollRunId" uuid NOT NULL,
        "EmployeeId" uuid NOT NULL,
        "Basic" numeric(18,2) NOT NULL,
        "Hra" numeric(18,2) NOT NULL,
        "Allowances" numeric(18,2) NOT NULL,
        "Gross" numeric(18,2) NOT NULL,
        "ProvidentFund" numeric(18,2) NOT NULL,
        "ProfessionalTax" numeric(18,2) NOT NULL,
        "Tds" numeric(18,2) NOT NULL,
        "OtherDeductions" numeric(18,2) NOT NULL,
        "Net" numeric(18,2) NOT NULL,
        "DaysWorked" integer NOT NULL,
        "Currency" text NOT NULL,
        "PaidAt" timestamp with time zone,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_Payslips" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Payslips_Employees_EmployeeId" FOREIGN KEY ("EmployeeId") REFERENCES "Employees" ("Id") ON DELETE CASCADE,
        CONSTRAINT "FK_Payslips_PayrollRuns_PayrollRunId" FOREIGN KEY ("PayrollRunId") REFERENCES "PayrollRuns" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "ProjectMembers" (
        "Id" uuid NOT NULL,
        "ProjectId" uuid NOT NULL,
        "EmployeeId" uuid NOT NULL,
        "Role" text NOT NULL,
        "AllocatedHours" double precision NOT NULL,
        "StartDate" date NOT NULL,
        "EndDate" date,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_ProjectMembers" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_ProjectMembers_Employees_EmployeeId" FOREIGN KEY ("EmployeeId") REFERENCES "Employees" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_ProjectMembers_Projects_ProjectId" FOREIGN KEY ("ProjectId") REFERENCES "Projects" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "SalaryStructures" (
        "Id" uuid NOT NULL,
        "EmployeeId" uuid NOT NULL,
        "Basic" numeric(18,2) NOT NULL,
        "Hra" numeric(18,2) NOT NULL,
        "Conveyance" numeric(18,2) NOT NULL,
        "MedicalAllowance" numeric(18,2) NOT NULL,
        "SpecialAllowance" numeric(18,2) NOT NULL,
        "ProvidentFund" numeric(18,2) NOT NULL,
        "ProfessionalTax" numeric(18,2) NOT NULL,
        "Tds" numeric(18,2) NOT NULL,
        "Gross" numeric(18,2) NOT NULL,
        "Net" numeric(18,2) NOT NULL,
        "Currency" text NOT NULL,
        "EffectiveFrom" date NOT NULL,
        "EffectiveTo" date,
        "RevisionReason" text,
        "IsActive" boolean NOT NULL,
        "CreatedByUserId" uuid,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_SalaryStructures" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_SalaryStructures_Employees_EmployeeId" FOREIGN KEY ("EmployeeId") REFERENCES "Employees" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "JobApplications" (
        "Id" uuid NOT NULL,
        "JobPostingId" uuid NOT NULL,
        "CandidateId" uuid NOT NULL,
        "Stage" text NOT NULL,
        "AppliedAt" timestamp with time zone NOT NULL,
        "CoverLetter" text,
        "Score" double precision,
        "RejectionReason" text,
        "OwnerEmployeeId" uuid,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_JobApplications" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_JobApplications_Candidates_CandidateId" FOREIGN KEY ("CandidateId") REFERENCES "Candidates" ("Id") ON DELETE CASCADE,
        CONSTRAINT "FK_JobApplications_JobPostings_JobPostingId" FOREIGN KEY ("JobPostingId") REFERENCES "JobPostings" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "TimeLogs" (
        "Id" uuid NOT NULL,
        "ProjectId" uuid NOT NULL,
        "TaskId" uuid,
        "EmployeeId" uuid NOT NULL,
        "Date" date NOT NULL,
        "Hours" double precision NOT NULL,
        "Billable" boolean NOT NULL,
        "Description" text,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_TimeLogs" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_TimeLogs_Employees_EmployeeId" FOREIGN KEY ("EmployeeId") REFERENCES "Employees" ("Id") ON DELETE CASCADE,
        CONSTRAINT "FK_TimeLogs_Projects_ProjectId" FOREIGN KEY ("ProjectId") REFERENCES "Projects" ("Id") ON DELETE CASCADE,
        CONSTRAINT "FK_TimeLogs_TaskItems_TaskId" FOREIGN KEY ("TaskId") REFERENCES "TaskItems" ("Id") ON DELETE SET NULL
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "PasswordResetTokens" (
        "Id" uuid NOT NULL,
        "UserId" uuid NOT NULL,
        "Token" character varying(256) NOT NULL,
        "ExpiresAt" timestamp with time zone NOT NULL,
        "UsedAt" timestamp with time zone,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        CONSTRAINT "PK_PasswordResetTokens" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_PasswordResetTokens_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "RefreshTokens" (
        "Id" uuid NOT NULL,
        "UserId" uuid NOT NULL,
        "Token" character varying(256) NOT NULL,
        "ExpiresAt" timestamp with time zone NOT NULL,
        "RevokedAt" timestamp with time zone,
        "CreatedByIp" text,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        CONSTRAINT "PK_RefreshTokens" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_RefreshTokens_Users_UserId" FOREIGN KEY ("UserId") REFERENCES "Users" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "Interviews" (
        "Id" uuid NOT NULL,
        "ApplicationId" uuid NOT NULL,
        "Round" integer NOT NULL,
        "Type" text NOT NULL,
        "ScheduledAt" timestamp with time zone NOT NULL,
        "DurationMinutes" integer NOT NULL,
        "InterviewerEmployeeId" uuid NOT NULL,
        "Mode" text NOT NULL,
        "MeetingLink" text,
        "Status" text NOT NULL,
        "Notes" text,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_Interviews" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Interviews_JobApplications_ApplicationId" FOREIGN KEY ("ApplicationId") REFERENCES "JobApplications" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "Offers" (
        "Id" uuid NOT NULL,
        "ApplicationId" uuid NOT NULL,
        "CandidateId" uuid NOT NULL,
        "Position" character varying(200) NOT NULL,
        "Salary" numeric(18,2) NOT NULL,
        "Currency" text NOT NULL,
        "JoiningDate" date NOT NULL,
        "Status" text NOT NULL,
        "Token" character varying(64) NOT NULL,
        "SentAt" timestamp with time zone,
        "RespondedAt" timestamp with time zone,
        "ExpiresAt" timestamp with time zone,
        "Benefits" text,
        "Notes" text,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_Offers" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_Offers_Candidates_CandidateId" FOREIGN KEY ("CandidateId") REFERENCES "Candidates" ("Id") ON DELETE CASCADE,
        CONSTRAINT "FK_Offers_JobApplications_ApplicationId" FOREIGN KEY ("ApplicationId") REFERENCES "JobApplications" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE TABLE "InterviewFeedbacks" (
        "Id" uuid NOT NULL,
        "InterviewId" uuid NOT NULL,
        "InterviewerEmployeeId" uuid NOT NULL,
        "Rating" integer NOT NULL,
        "Strengths" text,
        "Weaknesses" text,
        "Recommendation" text NOT NULL,
        "SubmittedAt" timestamp with time zone NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_InterviewFeedbacks" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_InterviewFeedbacks_Interviews_InterviewId" FOREIGN KEY ("InterviewId") REFERENCES "Interviews" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_Announcements_TenantId_IsPublished" ON "Announcements" ("TenantId", "IsPublished");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_AssetAssignments_AssetId" ON "AssetAssignments" ("AssetId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_AssetAssignments_EmployeeId" ON "AssetAssignments" ("EmployeeId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_AssetCategories_TenantId_Name" ON "AssetCategories" ("TenantId", "Name");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_AssetRequests_AssetCategoryId" ON "AssetRequests" ("AssetCategoryId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_AssetRequests_EmployeeId" ON "AssetRequests" ("EmployeeId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_Assets_CategoryId" ON "Assets" ("CategoryId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_Assets_TenantId_AssetTag" ON "Assets" ("TenantId", "AssetTag");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_AttendanceRecords_EmployeeId_Date" ON "AttendanceRecords" ("EmployeeId", "Date");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_AttendanceRecords_TenantId_Date" ON "AttendanceRecords" ("TenantId", "Date");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_Candidates_TenantId_Email" ON "Candidates" ("TenantId", "Email");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_Customers_TenantId_Email" ON "Customers" ("TenantId", "Email");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_Departments_TenantId_Code" ON "Departments" ("TenantId", "Code");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_Departments_TenantId_Name" ON "Departments" ("TenantId", "Name");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_Designations_TenantId_Title" ON "Designations" ("TenantId", "Title");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_EmergencyContacts_EmployeeId" ON "EmergencyContacts" ("EmployeeId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_EmployeeAssignments_EmployeeId_OrganizationalUnitId" ON "EmployeeAssignments" ("EmployeeId", "OrganizationalUnitId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_EmployeeAssignments_OrganizationalUnitId" ON "EmployeeAssignments" ("OrganizationalUnitId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_EmployeeDocuments_EmployeeId" ON "EmployeeDocuments" ("EmployeeId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_EmployeeDrafts_TenantId_OwnerUserId_Status" ON "EmployeeDrafts" ("TenantId", "OwnerUserId", "Status");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_EmployeeHistory_EmployeeId_OccurredAt" ON "EmployeeHistory" ("EmployeeId", "OccurredAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_Employees_DepartmentId" ON "Employees" ("DepartmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_Employees_DesignationId" ON "Employees" ("DesignationId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_Employees_ManagerId" ON "Employees" ("ManagerId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_Employees_TenantId_Email" ON "Employees" ("TenantId", "Email");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_Employees_TenantId_EmployeeCode" ON "Employees" ("TenantId", "EmployeeCode");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_ExpenseCategories_TenantId_Code" ON "ExpenseCategories" ("TenantId", "Code");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_Expenses_CategoryId" ON "Expenses" ("CategoryId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_Expenses_EmployeeId" ON "Expenses" ("EmployeeId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_Expenses_TenantId_EmployeeId_ExpenseDate" ON "Expenses" ("TenantId", "EmployeeId", "ExpenseDate");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_InterviewFeedbacks_InterviewId" ON "InterviewFeedbacks" ("InterviewId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_Interviews_ApplicationId" ON "Interviews" ("ApplicationId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_IpAllowlist_TenantId_IpAddress" ON "IpAllowlist" ("TenantId", "IpAddress");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_JobApplications_CandidateId" ON "JobApplications" ("CandidateId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_JobApplications_JobPostingId_CandidateId" ON "JobApplications" ("JobPostingId", "CandidateId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_JobPostings_RequisitionId" ON "JobPostings" ("RequisitionId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_JobPostings_TenantId_Slug" ON "JobPostings" ("TenantId", "Slug");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_JobRequisitions_TenantId_Status" ON "JobRequisitions" ("TenantId", "Status");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_LeaveBalances_EmployeeId_LeaveTypeId_Year" ON "LeaveBalances" ("EmployeeId", "LeaveTypeId", "Year");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_LeaveBalances_LeaveTypeId" ON "LeaveBalances" ("LeaveTypeId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_LeavePolicies_LeaveTypeId" ON "LeavePolicies" ("LeaveTypeId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_LeavePolicyAssignments_LeavePolicyId_EmployeeId" ON "LeavePolicyAssignments" ("LeavePolicyId", "EmployeeId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_LeaveRequests_EmployeeId" ON "LeaveRequests" ("EmployeeId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_LeaveRequests_LeaveTypeId" ON "LeaveRequests" ("LeaveTypeId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_LeaveRequests_TenantId_EmployeeId_StartDate" ON "LeaveRequests" ("TenantId", "EmployeeId", "StartDate");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_LeaveTypes_TenantId_Code" ON "LeaveTypes" ("TenantId", "Code");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_LoginAudits_OccurredAt" ON "LoginAudits" ("OccurredAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_Notifications_TenantId_UserId_IsRead" ON "Notifications" ("TenantId", "UserId", "IsRead");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_Offers_ApplicationId" ON "Offers" ("ApplicationId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_Offers_CandidateId" ON "Offers" ("CandidateId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_Offers_Token" ON "Offers" ("Token");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_OrganizationalUnits_TenantId_Code" ON "OrganizationalUnits" ("TenantId", "Code");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_PasswordResetTokens_Token" ON "PasswordResetTokens" ("Token");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_PasswordResetTokens_UserId" ON "PasswordResetTokens" ("UserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_Payments_InvoiceNumber" ON "Payments" ("InvoiceNumber");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_PayrollRuns_TenantId_Year_Month" ON "PayrollRuns" ("TenantId", "Year", "Month");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_Payslips_EmployeeId" ON "Payslips" ("EmployeeId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_Payslips_PayrollRunId_EmployeeId" ON "Payslips" ("PayrollRunId", "EmployeeId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_Permissions_Key" ON "Permissions" ("Key");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_Plans_Slug" ON "Plans" ("Slug");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_ProjectBudgetAdjustments_ProjectId" ON "ProjectBudgetAdjustments" ("ProjectId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_ProjectMembers_EmployeeId" ON "ProjectMembers" ("EmployeeId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_ProjectMembers_ProjectId_EmployeeId" ON "ProjectMembers" ("ProjectId", "EmployeeId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_Projects_TenantId_Code" ON "Projects" ("TenantId", "Code");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_RefreshTokens_Token" ON "RefreshTokens" ("Token");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_RefreshTokens_UserId" ON "RefreshTokens" ("UserId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_RegularizationRequests_TenantId_EmployeeId_Date" ON "RegularizationRequests" ("TenantId", "EmployeeId", "Date");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_ReportingRelationships_EmployeeId_ManagerId_RelationshipType" ON "ReportingRelationships" ("EmployeeId", "ManagerId", "RelationshipType");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_RolePermissions_PermissionId" ON "RolePermissions" ("PermissionId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_RolePermissions_RoleId_PermissionId" ON "RolePermissions" ("RoleId", "PermissionId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_Roles_TenantId_Name" ON "Roles" ("TenantId", "Name");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_SalaryStructures_EmployeeId_EffectiveFrom" ON "SalaryStructures" ("EmployeeId", "EffectiveFrom");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_Subscriptions_PlanId" ON "Subscriptions" ("PlanId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_TaskItems_ProjectId_Status" ON "TaskItems" ("ProjectId", "Status");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_Tenants_PlanId" ON "Tenants" ("PlanId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_Tenants_Slug" ON "Tenants" ("Slug");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_TicketMessages_TicketId" ON "TicketMessages" ("TicketId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_TimeLogs_EmployeeId" ON "TimeLogs" ("EmployeeId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_TimeLogs_ProjectId_Date" ON "TimeLogs" ("ProjectId", "Date");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_TimeLogs_TaskId" ON "TimeLogs" ("TaskId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE INDEX "IX_Users_RoleId" ON "Users" ("RoleId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    CREATE UNIQUE INDEX "IX_Users_TenantId_Email" ON "Users" ("TenantId", "Email");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261126192827_InitialCreate') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261126192827_InitialCreate', '10.0.0');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "Employees" ALTER COLUMN "WorkLocation" TYPE character varying(160);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "Employees" ALTER COLUMN "PhotoUrl" TYPE character varying(512);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "Employees" ALTER COLUMN "PhoneNumber" TYPE character varying(30);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "Employees" ALTER COLUMN "PersonalEmail" TYPE character varying(256);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "Employees" ALTER COLUMN "OfficeLocation" TYPE character varying(160);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "Employees" ALTER COLUMN "MiddleName" TYPE character varying(120);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "Employees" ALTER COLUMN "AlternatePhone" TYPE character varying(30);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "Employees" ADD "ArchiveReason" character varying(500);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "Employees" ADD "ArchivedAt" timestamp with time zone;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "Employees" ADD "ArchivedByUserId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "Employees" ADD "AttendancePolicyId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "Employees" ADD "ConfirmationDate" timestamp with time zone;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "Employees" ADD "JobTitle" character varying(160);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "Employees" ADD "LastWorkingDay" timestamp with time zone;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "Employees" ADD "LeavePolicyId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "Employees" ADD "NoticePeriodDays" integer;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "Employees" ADD "PermanentAddress" text;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "Employees" ADD "ProbationPeriodMonths" integer;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "Employees" ADD "ResignationDate" timestamp with time zone;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "Employees" ADD "TeamId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "Employees" ADD "WeeklyWorkingDays" integer NOT NULL DEFAULT 5;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "Employees" ADD "WorkMode" text NOT NULL DEFAULT 'Office';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "EmployeeHistory" ADD "Entity" text NOT NULL DEFAULT 'Employee';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "EmployeeHistory" ADD "EntityId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "EmployeeHistory" ADD "NewValue" text;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "EmployeeHistory" ADD "PerformedByUserId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "EmployeeHistory" ADD "PreviousValue" text;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "EmployeeDocuments" ALTER COLUMN "FileName" TYPE character varying(260);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "EmployeeDocuments" ADD "UploadedBy" character varying(256);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "EmployeeDocuments" ADD "UploadedByUserId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "EmployeeDocuments" ADD "VerifiedAt" timestamp with time zone;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "EmployeeDocuments" ADD "VerifiedBy" character varying(256);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    CREATE INDEX "IX_Employees_TenantId_ArchivedAt" ON "Employees" ("TenantId", "ArchivedAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    CREATE INDEX "IX_Employees_TenantId_DateOfJoining" ON "Employees" ("TenantId", "DateOfJoining");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    CREATE INDEX "IX_Employees_TenantId_DepartmentId" ON "Employees" ("TenantId", "DepartmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    CREATE INDEX "IX_Employees_TenantId_ManagerId" ON "Employees" ("TenantId", "ManagerId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    CREATE INDEX "IX_Employees_TenantId_Status" ON "Employees" ("TenantId", "Status");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    CREATE INDEX "IX_EmployeeDocuments_TenantId_EmployeeId" ON "EmployeeDocuments" ("TenantId", "EmployeeId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    ALTER TABLE "EmployeeHistory" ADD CONSTRAINT "FK_EmployeeHistory_Employees_EmployeeId" FOREIGN KEY ("EmployeeId") REFERENCES "Employees" ("Id") ON DELETE CASCADE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207171035_EmployeeModulePhase1') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261207171035_EmployeeModulePhase1', '10.0.0');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207181559_EmployeeModulePhase2') THEN
    ALTER TABLE "EmployeeDocuments" ADD "ChecksumSha256" character varying(64);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207181559_EmployeeModulePhase2') THEN
    ALTER TABLE "EmployeeDocuments" ADD "ContentType" character varying(120);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207181559_EmployeeModulePhase2') THEN
    ALTER TABLE "EmployeeDocuments" ADD "SizeBytes" bigint;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207181559_EmployeeModulePhase2') THEN
    ALTER TABLE "EmployeeDocuments" ADD "StorageKey" character varying(400);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207181559_EmployeeModulePhase2') THEN
    CREATE TABLE "EmployeeChecklists" (
        "Id" uuid NOT NULL,
        "EmployeeId" uuid NOT NULL,
        "Kind" text NOT NULL,
        "Status" text NOT NULL,
        "TemplateName" character varying(160),
        "StartDate" date NOT NULL,
        "DueDate" date,
        "CompletedAt" timestamp with time zone,
        "StartedByUserId" uuid,
        "Notes" character varying(1000),
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_EmployeeChecklists" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_EmployeeChecklists_Employees_EmployeeId" FOREIGN KEY ("EmployeeId") REFERENCES "Employees" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207181559_EmployeeModulePhase2') THEN
    CREATE TABLE "EmployeeChecklistTasks" (
        "Id" uuid NOT NULL,
        "ChecklistId" uuid NOT NULL,
        "Title" character varying(200) NOT NULL,
        "Description" character varying(1000),
        "Category" character varying(80) NOT NULL,
        "Owner" text NOT NULL,
        "Status" text NOT NULL,
        "SortOrder" integer NOT NULL,
        "DueDate" date,
        "IsRequired" boolean NOT NULL,
        "CompletedAt" timestamp with time zone,
        "CompletedByUserId" uuid,
        "CompletedBy" character varying(256),
        "Notes" character varying(1000),
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_EmployeeChecklistTasks" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_EmployeeChecklistTasks_EmployeeChecklists_ChecklistId" FOREIGN KEY ("ChecklistId") REFERENCES "EmployeeChecklists" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207181559_EmployeeModulePhase2') THEN
    CREATE INDEX "IX_EmployeeChecklists_EmployeeId" ON "EmployeeChecklists" ("EmployeeId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207181559_EmployeeModulePhase2') THEN
    CREATE INDEX "IX_EmployeeChecklists_TenantId_EmployeeId_Kind" ON "EmployeeChecklists" ("TenantId", "EmployeeId", "Kind");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207181559_EmployeeModulePhase2') THEN
    CREATE INDEX "IX_EmployeeChecklistTasks_ChecklistId_SortOrder" ON "EmployeeChecklistTasks" ("ChecklistId", "SortOrder");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207181559_EmployeeModulePhase2') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261207181559_EmployeeModulePhase2', '10.0.0');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    ALTER TABLE "Departments" ADD "AdministratorEmployeeId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    ALTER TABLE "Departments" ADD "ArchiveReason" character varying(500);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    ALTER TABLE "Departments" ADD "ArchivedAt" timestamp with time zone;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    ALTER TABLE "Departments" ADD "ArchivedByUserId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    ALTER TABLE "Departments" ADD "AssistantManagerEmployeeId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    ALTER TABLE "Departments" ADD "Category" character varying(80);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    ALTER TABLE "Departments" ADD "ContactNumber" character varying(40);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    ALTER TABLE "Departments" ADD "CostCenterCode" character varying(60);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    ALTER TABLE "Departments" ADD "EffectiveFrom" date;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    ALTER TABLE "Departments" ADD "Email" character varying(256);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    ALTER TABLE "Departments" ADD "Location" character varying(160);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    ALTER TABLE "Departments" ADD "LogoUrl" character varying(1024);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    ALTER TABLE "Departments" ADD "OfficeLocation" character varying(160);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    ALTER TABLE "Departments" ADD "ReportingManagerEmployeeId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    ALTER TABLE "Departments" ADD "Status" text NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    CREATE TABLE "DepartmentHistory" (
        "Id" uuid NOT NULL,
        "DepartmentId" uuid NOT NULL,
        "Action" character varying(80) NOT NULL,
        "Entity" character varying(60) NOT NULL,
        "EntityId" uuid,
        "Details" character varying(1000),
        "PreviousValue" text,
        "NewValue" text,
        "PerformedBy" character varying(256) NOT NULL,
        "PerformedByUserId" uuid,
        "OccurredAt" timestamp with time zone NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_DepartmentHistory" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_DepartmentHistory_Departments_DepartmentId" FOREIGN KEY ("DepartmentId") REFERENCES "Departments" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    CREATE TABLE "DepartmentTransfers" (
        "Id" uuid NOT NULL,
        "EmployeeId" uuid NOT NULL,
        "FromDepartmentId" uuid,
        "ToDepartmentId" uuid NOT NULL,
        "ManagerEmployeeId" uuid,
        "EffectiveDate" date NOT NULL,
        "Reason" character varying(500),
        "PerformedBy" character varying(256) NOT NULL,
        "PerformedByUserId" uuid,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_DepartmentTransfers" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_DepartmentTransfers_Departments_ToDepartmentId" FOREIGN KEY ("ToDepartmentId") REFERENCES "Departments" ("Id") ON DELETE RESTRICT,
        CONSTRAINT "FK_DepartmentTransfers_Employees_EmployeeId" FOREIGN KEY ("EmployeeId") REFERENCES "Employees" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    CREATE INDEX "IX_Departments_ParentDepartmentId" ON "Departments" ("ParentDepartmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    CREATE INDEX "IX_Departments_TenantId_ManagerEmployeeId" ON "Departments" ("TenantId", "ManagerEmployeeId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    CREATE INDEX "IX_Departments_TenantId_ParentDepartmentId" ON "Departments" ("TenantId", "ParentDepartmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    CREATE INDEX "IX_Departments_TenantId_Status" ON "Departments" ("TenantId", "Status");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    CREATE INDEX "IX_DepartmentHistory_DepartmentId" ON "DepartmentHistory" ("DepartmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    CREATE INDEX "IX_DepartmentHistory_TenantId_DepartmentId_OccurredAt" ON "DepartmentHistory" ("TenantId", "DepartmentId", "OccurredAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    CREATE INDEX "IX_DepartmentTransfers_EmployeeId" ON "DepartmentTransfers" ("EmployeeId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    CREATE INDEX "IX_DepartmentTransfers_TenantId_EmployeeId" ON "DepartmentTransfers" ("TenantId", "EmployeeId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    CREATE INDEX "IX_DepartmentTransfers_TenantId_ToDepartmentId_CreatedAt" ON "DepartmentTransfers" ("TenantId", "ToDepartmentId", "CreatedAt");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    CREATE INDEX "IX_DepartmentTransfers_ToDepartmentId" ON "DepartmentTransfers" ("ToDepartmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    ALTER TABLE "Departments" ADD CONSTRAINT "FK_Departments_Departments_ParentDepartmentId" FOREIGN KEY ("ParentDepartmentId") REFERENCES "Departments" ("Id") ON DELETE RESTRICT;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207184517_DepartmentModulePhase1') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261207184517_DepartmentModulePhase1', '10.0.0');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207190803_DepartmentStatusBackfill') THEN
    UPDATE "Departments"
    SET "Status" = CASE WHEN "IsActive" THEN 'Active' ELSE 'Inactive' END
    WHERE "Status" IS NULL OR "Status" = '' OR "Status" = 'Draft';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207190803_DepartmentStatusBackfill') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261207190803_DepartmentStatusBackfill', '10.0.0');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207193250_TeamModulePhase1') THEN
    ALTER TABLE "OrganizationalUnits" ADD "ArchiveReason" character varying(500);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207193250_TeamModulePhase1') THEN
    ALTER TABLE "OrganizationalUnits" ADD "ArchivedAt" timestamp with time zone;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207193250_TeamModulePhase1') THEN
    ALTER TABLE "OrganizationalUnits" ADD "AssistantHeadEmployeeId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207193250_TeamModulePhase1') THEN
    ALTER TABLE "OrganizationalUnits" ADD "Category" character varying(80);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207193250_TeamModulePhase1') THEN
    ALTER TABLE "OrganizationalUnits" ADD "DepartmentId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207193250_TeamModulePhase1') THEN
    ALTER TABLE "OrganizationalUnits" ADD "Location" character varying(160);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207193250_TeamModulePhase1') THEN
    ALTER TABLE "OrganizationalUnits" ADD "Status" character varying(20) NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207193250_TeamModulePhase1') THEN
    ALTER TABLE "OrganizationalUnits" ADD "WorkMode" character varying(40);
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207193250_TeamModulePhase1') THEN
    CREATE INDEX "IX_OrganizationalUnits_DepartmentId" ON "OrganizationalUnits" ("DepartmentId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207193250_TeamModulePhase1') THEN
    CREATE INDEX "IX_OrganizationalUnits_TenantId_DepartmentId_Status" ON "OrganizationalUnits" ("TenantId", "DepartmentId", "Status");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207193250_TeamModulePhase1') THEN
    ALTER TABLE "OrganizationalUnits" ADD CONSTRAINT "FK_OrganizationalUnits_Departments_DepartmentId" FOREIGN KEY ("DepartmentId") REFERENCES "Departments" ("Id") ON DELETE RESTRICT;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207193250_TeamModulePhase1') THEN
    UPDATE "OrganizationalUnits"
    SET "Status" = 'Active'
    WHERE "Type" = 'Team' AND ("Status" IS NULL OR "Status" = '' OR "Status" = 'Draft');

    -- Attach teams that pre-date the department link to the department of their head.
    UPDATE "OrganizationalUnits" AS u
    SET "DepartmentId" = e."DepartmentId"
    FROM "Employees" AS e
    WHERE u."Type" = 'Team' AND u."DepartmentId" IS NULL AND u."HeadEmployeeId" = e."Id";
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261207193250_TeamModulePhase1') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261207193250_TeamModulePhase1', '10.0.0');
    END IF;
END $EF$;
COMMIT;

START TRANSACTION;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    ALTER TABLE "TimeLogs" ADD "ApprovalReason" text;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    ALTER TABLE "TimeLogs" ADD "ClientApprovalStatus" text NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    ALTER TABLE "TimeLogs" ADD "ClientApprovedAt" timestamp with time zone;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    ALTER TABLE "TimeLogs" ADD "ClientApproverUserId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    ALTER TABLE "TimeLogs" ADD "InternalApprovalStatus" text NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    ALTER TABLE "TimeLogs" ADD "InternalApprovedAt" timestamp with time zone;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    ALTER TABLE "TimeLogs" ADD "InternalApproverUserId" uuid;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    ALTER TABLE "TimeLogs" ADD "RevisionVersion" integer NOT NULL DEFAULT 0;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    ALTER TABLE "TimeLogs" ADD "SubmittedAt" timestamp with time zone;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    ALTER TABLE "Projects" ADD "ClientApprovalRequired" boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    ALTER TABLE "Projects" ADD "ClientPortalEnabled" boolean NOT NULL DEFAULT FALSE;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    ALTER TABLE "Projects" ADD "Currency" text NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    ALTER TABLE "Projects" ADD "ProgressMethod" text NOT NULL DEFAULT '';
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    ALTER TABLE "Projects" ADD "ProgressPercent" double precision NOT NULL DEFAULT 0.0;
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    CREATE TABLE "ClientFeedbacks" (
        "Id" uuid NOT NULL,
        "ProjectId" uuid NOT NULL,
        "CustomerId" uuid NOT NULL,
        "Rating" integer,
        "Comment" text NOT NULL,
        "RelatedItem" text,
        "Status" text NOT NULL,
        "InternalResponse" text,
        "ClientVisibleResponse" text,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_ClientFeedbacks" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_ClientFeedbacks_Customers_CustomerId" FOREIGN KEY ("CustomerId") REFERENCES "Customers" ("Id") ON DELETE CASCADE,
        CONSTRAINT "FK_ClientFeedbacks_Projects_ProjectId" FOREIGN KEY ("ProjectId") REFERENCES "Projects" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    CREATE TABLE "ClientRequirements" (
        "Id" uuid NOT NULL,
        "ProjectId" uuid NOT NULL,
        "CustomerId" uuid NOT NULL,
        "Title" text NOT NULL,
        "Description" text NOT NULL,
        "RequestType" text NOT NULL,
        "Priority" text NOT NULL,
        "DesiredDate" date,
        "Status" text NOT NULL,
        "EstimatedHours" double precision NOT NULL,
        "EstimatedValue" numeric NOT NULL,
        "InternalDecision" text,
        "ClientReason" text,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_ClientRequirements" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_ClientRequirements_Customers_CustomerId" FOREIGN KEY ("CustomerId") REFERENCES "Customers" ("Id") ON DELETE CASCADE,
        CONSTRAINT "FK_ClientRequirements_Projects_ProjectId" FOREIGN KEY ("ProjectId") REFERENCES "Projects" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    CREATE TABLE "CustomerContacts" (
        "Id" uuid NOT NULL,
        "CustomerId" uuid NOT NULL,
        "FullName" text NOT NULL,
        "Email" text NOT NULL,
        "Phone" text,
        "Role" text,
        "PortalEligible" boolean NOT NULL,
        "IsActive" boolean NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_CustomerContacts" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_CustomerContacts_Customers_CustomerId" FOREIGN KEY ("CustomerId") REFERENCES "Customers" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    CREATE TABLE "ProjectActivities" (
        "Id" uuid NOT NULL,
        "ProjectId" uuid NOT NULL,
        "Actor" text NOT NULL,
        "Action" text NOT NULL,
        "Entity" text NOT NULL,
        "EntityId" uuid,
        "Details" text,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_ProjectActivities" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_ProjectActivities_Projects_ProjectId" FOREIGN KEY ("ProjectId") REFERENCES "Projects" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    CREATE TABLE "ProjectDocumentLinks" (
        "Id" uuid NOT NULL,
        "ProjectId" uuid NOT NULL,
        "Title" text NOT NULL,
        "FileUrl" text,
        "StorageKey" text,
        "ClientVisible" boolean NOT NULL,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_ProjectDocumentLinks" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_ProjectDocumentLinks_Projects_ProjectId" FOREIGN KEY ("ProjectId") REFERENCES "Projects" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    CREATE TABLE "ProjectMilestones" (
        "Id" uuid NOT NULL,
        "ProjectId" uuid NOT NULL,
        "Name" text NOT NULL,
        "Description" text,
        "DueDate" date NOT NULL,
        "IsCompleted" boolean NOT NULL,
        "CompletedAt" timestamp with time zone,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_ProjectMilestones" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_ProjectMilestones_Projects_ProjectId" FOREIGN KEY ("ProjectId") REFERENCES "Projects" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    CREATE TABLE "ProjectUpdates" (
        "Id" uuid NOT NULL,
        "ProjectId" uuid NOT NULL,
        "Title" text NOT NULL,
        "Body" text NOT NULL,
        "Category" text,
        "CompletedWork" text,
        "WorkInProgress" text,
        "UpcomingWork" text,
        "Risks" text,
        "AuthorUserId" uuid NOT NULL,
        "Visibility" text NOT NULL,
        "PublishedAt" timestamp with time zone,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_ProjectUpdates" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_ProjectUpdates_Projects_ProjectId" FOREIGN KEY ("ProjectId") REFERENCES "Projects" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    CREATE TABLE "CustomerPortalUsers" (
        "Id" uuid NOT NULL,
        "CustomerId" uuid NOT NULL,
        "UserId" uuid,
        "ContactId" uuid,
        "IsActive" boolean NOT NULL,
        "InvitedAt" timestamp with time zone,
        "ActivatedAt" timestamp with time zone,
        "CreatedAt" timestamp with time zone NOT NULL,
        "UpdatedAt" timestamp with time zone,
        "IsDeleted" boolean NOT NULL,
        "TenantId" uuid NOT NULL,
        CONSTRAINT "PK_CustomerPortalUsers" PRIMARY KEY ("Id"),
        CONSTRAINT "FK_CustomerPortalUsers_CustomerContacts_ContactId" FOREIGN KEY ("ContactId") REFERENCES "CustomerContacts" ("Id"),
        CONSTRAINT "FK_CustomerPortalUsers_Customers_CustomerId" FOREIGN KEY ("CustomerId") REFERENCES "Customers" ("Id") ON DELETE CASCADE
    );
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    CREATE INDEX "IX_ClientFeedbacks_CustomerId" ON "ClientFeedbacks" ("CustomerId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    CREATE INDEX "IX_ClientFeedbacks_ProjectId" ON "ClientFeedbacks" ("ProjectId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    CREATE INDEX "IX_ClientRequirements_CustomerId" ON "ClientRequirements" ("CustomerId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    CREATE INDEX "IX_ClientRequirements_ProjectId" ON "ClientRequirements" ("ProjectId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    CREATE INDEX "IX_CustomerContacts_CustomerId" ON "CustomerContacts" ("CustomerId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    CREATE INDEX "IX_CustomerPortalUsers_ContactId" ON "CustomerPortalUsers" ("ContactId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    CREATE INDEX "IX_CustomerPortalUsers_CustomerId" ON "CustomerPortalUsers" ("CustomerId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    CREATE INDEX "IX_ProjectActivities_ProjectId" ON "ProjectActivities" ("ProjectId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    CREATE INDEX "IX_ProjectDocumentLinks_ProjectId" ON "ProjectDocumentLinks" ("ProjectId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    CREATE INDEX "IX_ProjectMilestones_ProjectId" ON "ProjectMilestones" ("ProjectId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    CREATE INDEX "IX_ProjectUpdates_ProjectId" ON "ProjectUpdates" ("ProjectId");
    END IF;
END $EF$;

DO $EF$
BEGIN
    IF NOT EXISTS(SELECT 1 FROM "__EFMigrationsHistory" WHERE "MigrationId" = '20261217165605_ProjectModuleComplete') THEN
    INSERT INTO "__EFMigrationsHistory" ("MigrationId", "ProductVersion")
    VALUES ('20261217165605_ProjectModuleComplete', '10.0.0');
    END IF;
END $EF$;
COMMIT;

