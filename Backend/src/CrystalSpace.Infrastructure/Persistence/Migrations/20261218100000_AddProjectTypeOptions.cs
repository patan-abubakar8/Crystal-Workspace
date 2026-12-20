using CrystalSpace.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CrystalSpace.Infrastructure.Persistence.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261218100000_AddProjectTypeOptions")]
public partial class AddProjectTypeOptions : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "ProjectTypeOptions",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                TenantId = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                NormalizedName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false)
            },
            constraints: table => table.PrimaryKey("PK_ProjectTypeOptions", x => x.Id));

        migrationBuilder.CreateIndex(
            name: "IX_ProjectTypeOptions_TenantId_NormalizedName",
            table: "ProjectTypeOptions",
            columns: new[] { "TenantId", "NormalizedName" },
            unique: true);

        migrationBuilder.Sql("""
            INSERT INTO "ProjectTypeOptions"
                ("Id", "TenantId", "Name", "NormalizedName", "IsActive", "CreatedAt", "UpdatedAt", "IsDeleted")
            SELECT gen_random_uuid(), "TenantId", MIN(BTRIM("ProjectType")),
                   UPPER(BTRIM("ProjectType")), TRUE, NOW(), NULL, FALSE
            FROM "Projects"
            WHERE BTRIM("ProjectType") <> ''
            GROUP BY "TenantId", UPPER(BTRIM("ProjectType"))
            ON CONFLICT ("TenantId", "NormalizedName") DO NOTHING;

            INSERT INTO "ProjectTypeOptions"
                ("Id", "TenantId", "Name", "NormalizedName", "IsActive", "CreatedAt", "UpdatedAt", "IsDeleted")
            SELECT gen_random_uuid(), tenant."Id", defaults."Name",
                   UPPER(defaults."Name"), TRUE, NOW(), NULL, FALSE
            FROM "Tenants" AS tenant
            CROSS JOIN (VALUES ('Fixed'), ('Retainer'), ('Internal')) AS defaults("Name")
            ON CONFLICT ("TenantId", "NormalizedName") DO NOTHING;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder) =>
        migrationBuilder.DropTable(name: "ProjectTypeOptions");
}
