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

