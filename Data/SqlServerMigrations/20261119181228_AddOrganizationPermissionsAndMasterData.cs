using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SocietyManager.Data.SqlServerMigrations
{
    /// <inheritdoc />
    public partial class AddOrganizationPermissionsAndMasterData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_RoleMasters_Code",
                table: "RoleMasters");

            migrationBuilder.AddColumn<Guid>(
                name: "OrganizationId",
                table: "RoleMasters",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "UnitType",
                table: "HouseUnits",
                type: "nvarchar(60)",
                maxLength: 60,
                nullable: false,
                defaultValue: "Flat");

            migrationBuilder.CreateTable(
                name: "OrganizationMasterValues",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    TypeCode = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Code = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    SortOrder = table.Column<int>(type: "int", nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganizationMasterValues", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PermissionMasters",
                columns: table => new
                {
                    Code = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PermissionMasters", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "OrganizationRolePermissions",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RoleMasterId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PermissionCode = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    IsGranted = table.Column<bool>(type: "bit", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrganizationRolePermissions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_OrganizationRolePermissions_PermissionMasters_PermissionCode",
                        column: x => x.PermissionCode,
                        principalTable: "PermissionMasters",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrganizationRolePermissions_RoleMasters_RoleMasterId",
                        column: x => x.RoleMasterId,
                        principalTable: "RoleMasters",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "PermissionMasters",
                columns: new[] { "Code", "Description", "Name" },
                values: new object[,]
                {
                    { "complaints.view-all", "View complaints submitted by any member.", "View all complaints" },
                    { "departments.manage", "Create and manage organization departments.", "Manage departments" },
                    { "ledger.manage", "Post and review petty cash entries.", "Manage petty cash" },
                    { "maintenance.bills.create", "Create billing periods and maintenance bills.", "Create maintenance bills" },
                    { "maintenance.manage", "Create maintenance bills and review payments.", "Manage maintenance" },
                    { "maintenance.payments.review", "Confirm or reject maintenance payments.", "Review maintenance payments" },
                    { "master-data.manage", "Configure organization-specific categories, statuses, and unit types.", "Manage master data" },
                    { "meetings.manage", "Create, edit, and publish meetings.", "Manage meetings" },
                    { "members.manage", "Create, assign, and deactivate organization members.", "Manage members" },
                    { "organization.settings.manage", "Edit organization profile and billing settings.", "Manage organization profile" },
                    { "requests.review", "Approve or reject organization requests.", "Review requests" },
                    { "requests.view-all", "View requests submitted by any member.", "View all requests" },
                    { "roles.permissions.manage", "Create organization roles and configure their permissions.", "Manage roles and permissions" },
                    { "suggestions.view-all", "View suggestions submitted by any member.", "View all suggestions" },
                    { "units.manage", "Create and manage organization units.", "Manage homes and units" },
                    { "work.manage", "Create and manage organization work items.", "Manage work" }
                });

            migrationBuilder.UpdateData(
                table: "RoleMasters",
                keyColumn: "Id",
                keyValue: new Guid("201e5e6f-f11c-4095-8ac3-ae906c70e99c"),
                column: "OrganizationId",
                value: null);

            migrationBuilder.UpdateData(
                table: "RoleMasters",
                keyColumn: "Id",
                keyValue: new Guid("5cbf41e5-eeba-4a2d-bbfd-5fb6a3b8c81d"),
                column: "OrganizationId",
                value: null);

            migrationBuilder.UpdateData(
                table: "RoleMasters",
                keyColumn: "Id",
                keyValue: new Guid("70253f86-5fb7-43ce-b176-50c5d12d53a4"),
                column: "OrganizationId",
                value: null);

            migrationBuilder.UpdateData(
                table: "RoleMasters",
                keyColumn: "Id",
                keyValue: new Guid("b2d26df0-05cb-4da9-b7f2-4aa3b492d4a0"),
                column: "OrganizationId",
                value: null);

            migrationBuilder.UpdateData(
                table: "RoleMasters",
                keyColumn: "Id",
                keyValue: new Guid("b811b5fd-df5b-4d18-8800-cc4ea162cb5c"),
                column: "OrganizationId",
                value: null);

            migrationBuilder.UpdateData(
                table: "RoleMasters",
                keyColumn: "Id",
                keyValue: new Guid("c34d1c9a-5747-46e6-9d6d-19b0f5741901"),
                column: "OrganizationId",
                value: null);

            migrationBuilder.UpdateData(
                table: "RoleMasters",
                keyColumn: "Id",
                keyValue: new Guid("da88bbf0-4777-4e81-9a65-1c8634bb4071"),
                column: "OrganizationId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_RoleMasters_OrganizationId_Code",
                table: "RoleMasters",
                columns: new[] { "OrganizationId", "Code" },
                unique: true,
                filter: "[OrganizationId] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationMasterValues_OrganizationId_TypeCode_Code",
                table: "OrganizationMasterValues",
                columns: new[] { "OrganizationId", "TypeCode", "Code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationRolePermissions_OrganizationId_RoleMasterId_PermissionCode",
                table: "OrganizationRolePermissions",
                columns: new[] { "OrganizationId", "RoleMasterId", "PermissionCode" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationRolePermissions_PermissionCode",
                table: "OrganizationRolePermissions",
                column: "PermissionCode");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationRolePermissions_RoleMasterId",
                table: "OrganizationRolePermissions",
                column: "RoleMasterId");

            migrationBuilder.AddForeignKey(
                name: "FK_RoleMasters_Organizations_OrganizationId",
                table: "RoleMasters",
                column: "OrganizationId",
                principalTable: "Organizations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_RoleMasters_Organizations_OrganizationId",
                table: "RoleMasters");

            migrationBuilder.DropTable(
                name: "OrganizationMasterValues");

            migrationBuilder.DropTable(
                name: "OrganizationRolePermissions");

            migrationBuilder.DropTable(
                name: "PermissionMasters");

            migrationBuilder.DropIndex(
                name: "IX_RoleMasters_OrganizationId_Code",
                table: "RoleMasters");

            migrationBuilder.DropColumn(
                name: "OrganizationId",
                table: "RoleMasters");

            migrationBuilder.DropColumn(
                name: "UnitType",
                table: "HouseUnits");

            migrationBuilder.CreateIndex(
                name: "IX_RoleMasters_Code",
                table: "RoleMasters",
                column: "Code",
                unique: true);
        }
    }
}
