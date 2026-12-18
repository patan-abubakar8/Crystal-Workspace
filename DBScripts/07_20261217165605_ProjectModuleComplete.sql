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

