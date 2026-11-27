using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using SocietyManager.Data;

#nullable disable

namespace SocietyManager.Data.SqlServerMigrations
{
    [DbContext(typeof(ApplicationDbContext))]
    [Migration("20261120233000_AssignHouseholderRoleToOrganizationMembers")]
    public partial class AssignHouseholderRoleToOrganizationMembers : Migration
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema(ApplicationDbContext.SchemaName);
        }

        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                INSERT INTO [stihydra_bal].[OrganizationMemberships]
                    ([Id], [UserId], [RoleMasterId], [IsActive], [OrganizationId], [CreatedOn], [CreatedBy], [ModifiedOn])
                SELECT
                    NEWID(),
                    membership.[UserId],
                    householder.[Id],
                    CONVERT(bit, MAX(CONVERT(int, membership.[IsActive]))),
                    membership.[OrganizationId],
                    MIN(membership.[CreatedOn]),
                    N'SystemMigration',
                    NULL
                FROM [stihydra_bal].[OrganizationMemberships] AS membership
                CROSS JOIN [stihydra_bal].[RoleMasters] AS householder
                WHERE householder.[OrganizationId] IS NULL
                    AND householder.[Code] = N'Resident'
                    AND householder.[IsActive] = 1
                GROUP BY membership.[OrganizationId], membership.[UserId], householder.[Id]
                HAVING NOT EXISTS (
                    SELECT 1
                    FROM [stihydra_bal].[OrganizationMemberships] AS existing
                    WHERE existing.[OrganizationId] = membership.[OrganizationId]
                        AND existing.[UserId] = membership.[UserId]
                        AND existing.[RoleMasterId] = householder.[Id]
                );
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DELETE membership
                FROM [stihydra_bal].[OrganizationMemberships] AS membership
                INNER JOIN [stihydra_bal].[RoleMasters] AS householder
                    ON householder.[Id] = membership.[RoleMasterId]
                WHERE householder.[OrganizationId] IS NULL
                    AND householder.[Code] = N'Resident'
                    AND membership.[CreatedBy] = N'SystemMigration';
                """);
        }
    }
}
