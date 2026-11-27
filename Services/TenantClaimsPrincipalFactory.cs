using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SocietyManager.Data;
using SocietyManager.Models;

namespace SocietyManager.Services;

public sealed class TenantClaimsPrincipalFactory(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager,
    IOptions<IdentityOptions> options,
    ApplicationDbContext db) : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>(userManager, roleManager, options)
{
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);
        var organizationId = await db.OrganizationMemberships
            .IgnoreQueryFilters()
            .Where(membership => membership.UserId == user.Id
                && membership.IsActive
                && membership.RoleMaster.IsActive
                && db.Organizations.Any(organization => organization.Id == membership.OrganizationId && organization.IsActive))
            .OrderBy(membership => membership.CreatedOn)
            .Select(membership => (Guid?)membership.OrganizationId)
            .FirstOrDefaultAsync();
        if (organizationId is Guid activeOrganizationId)
            await AddOrganizationClaimsAsync(identity, user.Id, activeOrganizationId);
        return identity;
    }

    public async Task<ClaimsPrincipal?> CreateForOrganizationAsync(ApplicationUser user, Guid organizationId)
    {
        var hasMembership = await db.OrganizationMemberships.IgnoreQueryFilters().AnyAsync(membership =>
            membership.UserId == user.Id
            && membership.OrganizationId == organizationId
            && membership.IsActive
            && membership.RoleMaster.IsActive
            && db.Organizations.Any(organization => organization.Id == organizationId && organization.IsActive));
        if (!hasMembership)
            return null;

        var identity = await base.GenerateClaimsAsync(user);
        await AddOrganizationClaimsAsync(identity, user.Id, organizationId);
        return new ClaimsPrincipal(identity);
    }

    private async Task AddOrganizationClaimsAsync(ClaimsIdentity identity, string userId, Guid organizationId)
    {
        identity.AddClaim(new Claim("organization_id", organizationId.ToString()));
        var roles = await db.OrganizationMemberships
            .IgnoreQueryFilters()
            .Where(membership => membership.UserId == userId
                && membership.OrganizationId == organizationId
                && membership.IsActive
                && membership.RoleMaster.IsActive)
            .Select(membership => new { membership.RoleMasterId, membership.RoleMaster.Code })
            .Distinct()
            .ToListAsync();
        foreach (var role in roles)
            identity.AddClaim(new Claim("organization_role", role.Code));

        var roleIds = roles.Select(role => role.RoleMasterId).ToArray();
        var assignments = await db.OrganizationRolePermissions
            .IgnoreQueryFilters()
            .Where(assignment => assignment.OrganizationId == organizationId && roleIds.Contains(assignment.RoleMasterId))
            .Select(assignment => new { assignment.RoleMasterId, assignment.PermissionCode, assignment.IsGranted })
            .ToListAsync();

        var grantedPermissions = new HashSet<string>(StringComparer.Ordinal);
        foreach (var role in roles)
        {
            var roleAssignments = assignments.Where(assignment => assignment.RoleMasterId == role.RoleMasterId).ToList();
            if (roleAssignments.Count == 0)
            {
                foreach (var permission in PermissionMasterDefaults.Permissions)
                {
                    if (PermissionDefaults.Grants(role.Code, permission.Code))
                        grantedPermissions.Add(permission.Code);
                }
                continue;
            }

            foreach (var assignment in roleAssignments.Where(assignment => assignment.IsGranted))
                grantedPermissions.Add(assignment.PermissionCode);
        }

        foreach (var permission in grantedPermissions)
            identity.AddClaim(new Claim("organization_permission", permission));
    }
}
