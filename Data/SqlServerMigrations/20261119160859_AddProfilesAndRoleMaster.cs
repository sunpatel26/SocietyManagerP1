using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SocietyManager.Data.SqlServerMigrations
{
    /// <inheritdoc />
    public partial class AddProfilesAndRoleMaster : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "RoleMasters",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(40)", maxLength: 40, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoleMasters", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "RoleMasters",
                columns: new[] { "Id", "Code", "IsActive", "Name" },
                values: new object[,]
                {
                    { new Guid("201e5e6f-f11c-4095-8ac3-ae906c70e99c"), "Resident", true, "Resident" },
                    { new Guid("5cbf41e5-eeba-4a2d-bbfd-5fb6a3b8c81d"), "CommitteeMember", true, "Committee Member" },
                    { new Guid("70253f86-5fb7-43ce-b176-50c5d12d53a4"), "Treasurer", true, "Treasurer" },
                    { new Guid("b2d26df0-05cb-4da9-b7f2-4aa3b492d4a0"), "President", true, "President" },
                    { new Guid("b811b5fd-df5b-4d18-8800-cc4ea162cb5c"), "Secretary", true, "Secretary" },
                    { new Guid("c34d1c9a-5747-46e6-9d6d-19b0f5741901"), "VicePresident", true, "Vice President" },
                    { new Guid("da88bbf0-4777-4e81-9a65-1c8634bb4071"), "OrgAdmin", true, "Organization Admin" }
                });

            migrationBuilder.AddColumn<Guid>(
                name: "RoleMasterId",
                table: "OrganizationMemberships",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.Sql(
                """
                IF COL_LENGTH(N'dbo.OrganizationMemberships', N'RoleCode') IS NOT NULL
                BEGIN
                    EXEC(N'
                        UPDATE [m]
                        SET [RoleMasterId] = [r].[Id]
                        FROM [dbo].[OrganizationMemberships] AS [m]
                        INNER JOIN [dbo].[RoleMasters] AS [r] ON [r].[Code] = [m].[RoleCode];');
                END;

                UPDATE [dbo].[OrganizationMemberships]
                SET [RoleMasterId] = (SELECT [Id] FROM [dbo].[RoleMasters] WHERE [Code] = N'Resident')
                WHERE [RoleMasterId] IS NULL;
                """);

            migrationBuilder.AlterColumn<Guid>(
                name: "RoleMasterId",
                table: "OrganizationMemberships",
                type: "uniqueidentifier",
                nullable: false,
                oldClrType: typeof(Guid),
                oldType: "uniqueidentifier",
                oldNullable: true);

            migrationBuilder.Sql(
                """
                IF EXISTS (
                    SELECT 1
                    FROM [sys].[indexes]
                    WHERE [name] = N'IX_OrganizationMemberships_OrganizationId_UserId_RoleCode'
                        AND [object_id] = OBJECT_ID(N'[dbo].[OrganizationMemberships]'))
                BEGIN
                    DROP INDEX [IX_OrganizationMemberships_OrganizationId_UserId_RoleCode]
                        ON [dbo].[OrganizationMemberships];
                END;

                IF COL_LENGTH(N'dbo.OrganizationMemberships', N'RoleCode') IS NOT NULL
                BEGIN
                    EXEC(N'ALTER TABLE [dbo].[OrganizationMemberships] DROP COLUMN [RoleCode];');
                END;
                """);

            migrationBuilder.AddColumn<string>(
                name: "FirstName",
                table: "AspNetUsers",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "LastName",
                table: "AspNetUsers",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Mobile",
                table: "AspNetUsers",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationMemberships_OrganizationId_UserId_RoleMasterId",
                table: "OrganizationMemberships",
                columns: new[] { "OrganizationId", "UserId", "RoleMasterId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationMemberships_RoleMasterId",
                table: "OrganizationMemberships",
                column: "RoleMasterId");

            migrationBuilder.CreateIndex(
                name: "IX_RoleMasters_Code",
                table: "RoleMasters",
                column: "Code",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_OrganizationMemberships_RoleMasters_RoleMasterId",
                table: "OrganizationMemberships",
                column: "RoleMasterId",
                principalTable: "RoleMasters",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_OrganizationMemberships_RoleMasters_RoleMasterId",
                table: "OrganizationMemberships");

            migrationBuilder.DropIndex(
                name: "IX_OrganizationMemberships_OrganizationId_UserId_RoleMasterId",
                table: "OrganizationMemberships");

            migrationBuilder.DropIndex(
                name: "IX_OrganizationMemberships_RoleMasterId",
                table: "OrganizationMemberships");

            migrationBuilder.AddColumn<string>(
                name: "RoleCode",
                table: "OrganizationMemberships",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: true);

            migrationBuilder.Sql(
                """
                UPDATE [m]
                SET [RoleCode] = [r].[Code]
                FROM [OrganizationMemberships] AS [m]
                INNER JOIN [RoleMasters] AS [r] ON [r].[Id] = [m].[RoleMasterId];
                """);

            migrationBuilder.AlterColumn<string>(
                name: "RoleCode",
                table: "OrganizationMemberships",
                type: "nvarchar(40)",
                maxLength: 40,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(40)",
                oldMaxLength: 40,
                oldNullable: true);

            migrationBuilder.DropColumn(
                name: "RoleMasterId",
                table: "OrganizationMemberships");

            migrationBuilder.DropTable(
                name: "RoleMasters");

            migrationBuilder.DropColumn(
                name: "FirstName",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "LastName",
                table: "AspNetUsers");

            migrationBuilder.DropColumn(
                name: "Mobile",
                table: "AspNetUsers");

            migrationBuilder.CreateIndex(
                name: "IX_OrganizationMemberships_OrganizationId_UserId_RoleCode",
                table: "OrganizationMemberships",
                columns: new[] { "OrganizationId", "UserId", "RoleCode" },
                unique: true);
        }
    }
}
