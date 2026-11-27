using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SocietyManager.Data.SqlServerMigrations
{
    /// <inheritdoc />
    public partial class AddOrganizationLogo : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "LogoPath",
                schema: "stihydra_bal",
                table: "Organizations",
                type: "nvarchar(300)",
                maxLength: 300,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_HouseUnitMembers_HouseUnitId",
                schema: "stihydra_bal",
                table: "HouseUnitMembers",
                column: "HouseUnitId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_HouseUnitMembers_HouseUnitId",
                schema: "stihydra_bal",
                table: "HouseUnitMembers");

            migrationBuilder.DropColumn(
                name: "LogoPath",
                schema: "stihydra_bal",
                table: "Organizations");
        }
    }
}
