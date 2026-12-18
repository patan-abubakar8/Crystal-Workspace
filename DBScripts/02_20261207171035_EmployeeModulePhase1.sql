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

