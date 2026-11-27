using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocietyManager.Data;

namespace SocietyManager.ViewComponents;

public sealed class OrganizationBrandingViewComponent(ApplicationDbContext db) : ViewComponent
{
    public async Task<IViewComponentResult> InvokeAsync()
    {
        var organizationIdValue = HttpContext.User.FindFirst("organization_id")?.Value;
        if (!Guid.TryParse(organizationIdValue, out var organizationId))
            return View(new OrganizationBrandingModel(null, null));

        var organization = await db.Organizations
            .AsNoTracking()
            .Where(item => item.Id == organizationId)
            .Select(item => new OrganizationBrandingModel(item.Name, item.LogoPath))
            .SingleOrDefaultAsync();

        return View(organization ?? new OrganizationBrandingModel(null, null));
    }
}

public sealed record OrganizationBrandingModel(string? OrganizationName, string? LogoPath);
