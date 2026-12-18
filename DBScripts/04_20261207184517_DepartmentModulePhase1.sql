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

