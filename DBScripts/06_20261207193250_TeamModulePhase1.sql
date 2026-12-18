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

