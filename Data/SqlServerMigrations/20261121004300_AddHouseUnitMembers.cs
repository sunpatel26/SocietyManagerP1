using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SocietyManager.Data;

#nullable disable

namespace SocietyManager.Data.SqlServerMigrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20261121004300_AddHouseUnitMembers")]
    public partial class AddHouseUnitMembers : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HouseUnitMembers",
                schema: ApplicationDbContext.SchemaName,
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrganizationId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HouseUnitId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    IsPrimary = table.Column<bool>(type: "bit", nullable: false),
                    CreatedOn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ModifiedOn = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HouseUnitMembers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HouseUnitMembers_HouseUnits_HouseUnitId",
                        column: x => x.HouseUnitId,
                        principalSchema: ApplicationDbContext.SchemaName,
                        principalTable: "HouseUnits",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HouseUnitMembers_OrganizationId_HouseUnitId_UserId",
                schema: ApplicationDbContext.SchemaName,
                table: "HouseUnitMembers",
                columns: new[] { "OrganizationId", "HouseUnitId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_HouseUnitMembers_OrganizationId_UserId",
                schema: ApplicationDbContext.SchemaName,
                table: "HouseUnitMembers",
                columns: new[] { "OrganizationId", "UserId" });

            migrationBuilder.Sql("""
                INSERT INTO [stihydra_bal].[HouseUnitMembers]
                    ([Id], [OrganizationId], [HouseUnitId], [UserId], [IsPrimary], [CreatedOn], [CreatedBy], [ModifiedOn])
                SELECT NEWID(), [OrganizationId], [Id], [ResidentUserId], CONVERT(bit, 1),
                       [CreatedOn], [CreatedBy], NULL
                FROM [stihydra_bal].[HouseUnits]
                WHERE [ResidentUserId] IS NOT NULL;
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HouseUnitMembers",
                schema: ApplicationDbContext.SchemaName);
        }
    }
}
