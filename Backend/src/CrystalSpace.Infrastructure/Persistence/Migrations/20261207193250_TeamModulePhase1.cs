using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CrystalSpace.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class TeamModulePhase1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ArchiveReason",
                table: "OrganizationalUnits",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ArchivedAt",
                table: "OrganizationalUnits",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AssistantHeadEmployeeId",
                table: "OrganizationalUnits",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Category",
                table: "OrganizationalUnits",
                type: "character varying(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "DepartmentId",
                table: "OrganizationalUnits",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Location",
                table: "OrganizationalUnits",
                type: "character varying(160)",
                maxLength: 160,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Status",
                table: "OrganizationalUnits",
                type: "character varying(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "WorkMode",
                table: "OrganizationalUnits",
                type: "character varying(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationalUnits_DepartmentId",
                table: "OrganizationalUnits",
                column: "DepartmentId");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationalUnits_TenantId_DepartmentId_Status",
                table: "OrganizationalUnits",
                columns: new[] { "TenantId", "DepartmentId", "Status" });

            migrationBuilder.AddForeignKey(
                name: "FK_OrganizationalUnits_Departments_DepartmentId",
                table: "OrganizationalUnits",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            // The status column arrives with an empty default; existing units are live teams.
            migrationBuilder.Sql("""
                UPDATE "OrganizationalUnits"
                SET "Status" = 'Active'
                WHERE "Type" = 'Team' AND ("Status" IS NULL OR "Status" = '' OR "Status" = 'Draft');

                -- Attach teams that pre-date the department link to the department of their head.
                UPDATE "OrganizationalUnits" AS u
                SET "DepartmentId" = e."DepartmentId"
                FROM "Employees" AS e
                WHERE u."Type" = 'Team' AND u."DepartmentId" IS NULL AND u."HeadEmployeeId" = e."Id";
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrganizationalUnits_Departments_DepartmentId",
                table: "OrganizationalUnits");

            migrationBuilder.DropIndex(
                name: "IX_OrganizationalUnits_DepartmentId",
                table: "OrganizationalUnits");

            migrationBuilder.DropIndex(
                name: "IX_OrganizationalUnits_TenantId_DepartmentId_Status",
                table: "OrganizationalUnits");

            migrationBuilder.DropColumn(
                name: "ArchiveReason",
                table: "OrganizationalUnits");

            migrationBuilder.DropColumn(
                name: "ArchivedAt",
                table: "OrganizationalUnits");

            migrationBuilder.DropColumn(
                name: "AssistantHeadEmployeeId",
                table: "OrganizationalUnits");

            migrationBuilder.DropColumn(
                name: "Category",
                table: "OrganizationalUnits");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "OrganizationalUnits");

            migrationBuilder.DropColumn(
                name: "Location",
                table: "OrganizationalUnits");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "OrganizationalUnits");

            migrationBuilder.DropColumn(
                name: "WorkMode",
                table: "OrganizationalUnits");
        }
    }
}
