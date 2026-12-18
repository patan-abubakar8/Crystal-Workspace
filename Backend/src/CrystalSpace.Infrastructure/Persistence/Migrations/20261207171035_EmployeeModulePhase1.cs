using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CrystalSpace.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class EmployeeModulePhase1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "WorkLocation",
                table: "Employees",
                type: "character varying(160)",
                maxLength: 160,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PhotoUrl",
                table: "Employees",
                type: "character varying(512)",
                maxLength: 512,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "Employees",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "PersonalEmail",
                table: "Employees",
                type: "character varying(256)",
                maxLength: 256,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "OfficeLocation",
                table: "Employees",
                type: "character varying(160)",
                maxLength: 160,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MiddleName",
                table: "Employees",
                type: "character varying(120)",
                maxLength: 120,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AlternatePhone",
                table: "Employees",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "text",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ArchiveReason",
                table: "Employees",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ArchivedAt",
                table: "Employees",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "ArchivedByUserId",
                table: "Employees",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "AttendancePolicyId",
                table: "Employees",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ConfirmationDate",
                table: "Employees",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "JobTitle",
                table: "Employees",
                type: "character varying(160)",
                maxLength: 160,
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "LastWorkingDay",
                table: "Employees",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "LeavePolicyId",
                table: "Employees",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "NoticePeriodDays",
                table: "Employees",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PermanentAddress",
                table: "Employees",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProbationPeriodMonths",
                table: "Employees",
                type: "integer",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "ResignationDate",
                table: "Employees",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "TeamId",
                table: "Employees",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "WeeklyWorkingDays",
                table: "Employees",
                type: "integer",
                nullable: false,
                defaultValue: 5);

            migrationBuilder.AddColumn<string>(
                name: "WorkMode",
                table: "Employees",
                type: "text",
                nullable: false,
                defaultValue: "Office");

            migrationBuilder.AddColumn<string>(
                name: "Entity",
                table: "EmployeeHistory",
                type: "text",
                nullable: false,
                defaultValue: "Employee");

            migrationBuilder.AddColumn<Guid>(
                name: "EntityId",
                table: "EmployeeHistory",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "NewValue",
                table: "EmployeeHistory",
                type: "text",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PerformedByUserId",
                table: "EmployeeHistory",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PreviousValue",
                table: "EmployeeHistory",
                type: "text",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FileName",
                table: "EmployeeDocuments",
                type: "character varying(260)",
                maxLength: 260,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddColumn<string>(
                name: "UploadedBy",
                table: "EmployeeDocuments",
                type: "character varying(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UploadedByUserId",
                table: "EmployeeDocuments",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddColumn<DateTime>(
                name: "VerifiedAt",
                table: "EmployeeDocuments",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "VerifiedBy",
                table: "EmployeeDocuments",
                type: "character varying(256)",
                maxLength: 256,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Employees_TenantId_ArchivedAt",
                table: "Employees",
                columns: new[] { "TenantId", "ArchivedAt" });

            migrationBuilder.CreateIndex(
                name: "IX_Employees_TenantId_DateOfJoining",
                table: "Employees",
                columns: new[] { "TenantId", "DateOfJoining" });

            migrationBuilder.CreateIndex(
                name: "IX_Employees_TenantId_DepartmentId",
                table: "Employees",
                columns: new[] { "TenantId", "DepartmentId" });

            migrationBuilder.CreateIndex(
                name: "IX_Employees_TenantId_ManagerId",
                table: "Employees",
                columns: new[] { "TenantId", "ManagerId" });

            migrationBuilder.CreateIndex(
                name: "IX_Employees_TenantId_Status",
                table: "Employees",
                columns: new[] { "TenantId", "Status" });

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeDocuments_TenantId_EmployeeId",
                table: "EmployeeDocuments",
                columns: new[] { "TenantId", "EmployeeId" });

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeHistory_Employees_EmployeeId",
                table: "EmployeeHistory",
                column: "EmployeeId",
                principalTable: "Employees",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeHistory_Employees_EmployeeId",
                table: "EmployeeHistory");

            migrationBuilder.DropIndex(
                name: "IX_Employees_TenantId_ArchivedAt",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Employees_TenantId_DateOfJoining",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Employees_TenantId_DepartmentId",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Employees_TenantId_ManagerId",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_Employees_TenantId_Status",
                table: "Employees");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeDocuments_TenantId_EmployeeId",
                table: "EmployeeDocuments");

            migrationBuilder.DropColumn(
                name: "ArchiveReason",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "ArchivedAt",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "ArchivedByUserId",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "AttendancePolicyId",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "ConfirmationDate",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "JobTitle",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "LastWorkingDay",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "LeavePolicyId",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "NoticePeriodDays",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "PermanentAddress",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "ProbationPeriodMonths",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "ResignationDate",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "TeamId",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "WeeklyWorkingDays",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "WorkMode",
                table: "Employees");

            migrationBuilder.DropColumn(
                name: "Entity",
                table: "EmployeeHistory");

            migrationBuilder.DropColumn(
                name: "EntityId",
                table: "EmployeeHistory");

            migrationBuilder.DropColumn(
                name: "NewValue",
                table: "EmployeeHistory");

            migrationBuilder.DropColumn(
                name: "PerformedByUserId",
                table: "EmployeeHistory");

            migrationBuilder.DropColumn(
                name: "PreviousValue",
                table: "EmployeeHistory");

            migrationBuilder.DropColumn(
                name: "UploadedBy",
                table: "EmployeeDocuments");

            migrationBuilder.DropColumn(
                name: "UploadedByUserId",
                table: "EmployeeDocuments");

            migrationBuilder.DropColumn(
                name: "VerifiedAt",
                table: "EmployeeDocuments");

            migrationBuilder.DropColumn(
                name: "VerifiedBy",
                table: "EmployeeDocuments");

            migrationBuilder.AlterColumn<string>(
                name: "WorkLocation",
                table: "Employees",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(160)",
                oldMaxLength: 160,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PhotoUrl",
                table: "Employees",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(512)",
                oldMaxLength: 512,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "PhoneNumber",
                table: "Employees",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30);

            migrationBuilder.AlterColumn<string>(
                name: "PersonalEmail",
                table: "Employees",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(256)",
                oldMaxLength: 256,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "OfficeLocation",
                table: "Employees",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(160)",
                oldMaxLength: 160,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "MiddleName",
                table: "Employees",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(120)",
                oldMaxLength: 120,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "AlternatePhone",
                table: "Employees",
                type: "text",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "character varying(30)",
                oldMaxLength: 30,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "FileName",
                table: "EmployeeDocuments",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(260)",
                oldMaxLength: 260);
        }
    }
}
