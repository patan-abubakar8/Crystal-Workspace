using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CrystalSpace.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class DepartmentStatusBackfill : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Departments added before the Status column existed were inserted with the
            // enum default (Draft). Derive the real status from the legacy IsActive flag so
            // existing departments keep behaving as active/inactive rather than drafts.
            migrationBuilder.Sql("""
                UPDATE "Departments"
                SET "Status" = CASE WHEN "IsActive" THEN 'Active' ELSE 'Inactive' END
                WHERE "Status" IS NULL OR "Status" = '' OR "Status" = 'Draft';
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // No data rollback: the previous status values were not recorded anywhere.
        }
    }
}
