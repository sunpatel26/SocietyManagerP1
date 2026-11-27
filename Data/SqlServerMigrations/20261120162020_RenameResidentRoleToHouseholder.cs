using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SocietyManager.Data.SqlServerMigrations
{
    /// <inheritdoc />
    public partial class RenameResidentRoleToHouseholder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RoleMasters",
                keyColumn: "Id",
                keyValue: new Guid("201e5e6f-f11c-4095-8ac3-ae906c70e99c"),
                column: "Name",
                value: "Householder");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "RoleMasters",
                keyColumn: "Id",
                keyValue: new Guid("201e5e6f-f11c-4095-8ac3-ae906c70e99c"),
                column: "Name",
                value: "Resident");
        }
    }
}
