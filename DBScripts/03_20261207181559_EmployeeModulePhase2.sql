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

