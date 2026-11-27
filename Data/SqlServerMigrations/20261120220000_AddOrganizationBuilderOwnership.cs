using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;
using SocietyManager.Data;

#nullable disable

namespace SocietyManager.Data.SqlServerMigrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20261120220000_AddOrganizationBuilderOwnership")]
    public partial class AddOrganizationBuilderOwnership : Migration
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema(ApplicationDbContext.SchemaName);
        }

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "BuilderUserId",
                table: "Organizations",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Organizations_BuilderUserId",
                table: "Organizations",
                column: "BuilderUserId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Organizations_BuilderUserId",
                table: "Organizations");

            migrationBuilder.DropColumn(
                name: "BuilderUserId",
                table: "Organizations");
        }
    }
}
