using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocietyManager.Data;

namespace SocietyManager.ViewComponents;

public sealed class OrganizationSwitcherViewComponent(ApplicationDbContext db) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var userId = HttpContext.User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return Content("");

        var organizationRows = await (
            from membership in db.OrganizationMemberships.IgnoreQueryFilters()
            join organization in db.Organizations on membership.OrganizationId equals organization.Id
            where membership.UserId == userId && membership.IsActive && organization.IsActive
            select new { organization.Id, organization.Name })
            .Distinct()
            .OrderBy(organization => organization.Name)
            .ToListAsync();

        if (organizationRows.Count < 2)
            return Content("");

        var currentOrganizationId = Guid.TryParse(HttpContext.User.FindFirstValue("organization_id"), out var id)
            ? id
            : Guid.Empty;
        var returnUrl = $"{HttpContext.Request.Path}{HttpContext.Request.QueryString}";
        return View(new OrganizationSwitcherModel(
            organizationRows.Select(organization => new OrganizationSwitchOption(organization.Id, organization.Name)).ToList(),
            currentOrganizationId,
            returnUrl));
    }
}

public sealed record OrganizationSwitchOption(Guid Id, string Name);
public sealed record OrganizationSwitcherModel(
    IReadOnlyList<OrganizationSwitchOption> Organizations,
    Guid CurrentOrganizationId,
    string ReturnUrl);
