using System.Diagnostics;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SocietyManager.Data;
using SocietyManager.Services;
using Microsoft.AspNetCore.Mvc;
using SocietyManager.Models;

namespace SocietyManager.Controllers;

public class HomeController(
    ApplicationDbContext db,
    TenantContext tenant,
    UserManager<ApplicationUser> users,
    TenantClaimsPrincipalFactory tenantClaims,
    ErrorTicketService errorTickets,
    ILogger<HomeController> logger) : Controller
{
    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        if (!await db.Users.AnyAsync())
            return RedirectToAction("Index", "Setup");
        if (User.Identity?.IsAuthenticated != true)
            return RedirectToPage("/Account/Login", new { area = "Identity" });

        if (!User.IsInRole(PlatformRoleCodes.SuperDeveloper)
            && !User.IsInRole(PlatformRoleCodes.Builder)
            && (await users.GetUsersInRoleAsync(PlatformRoleCodes.SuperDeveloper)).Count == 0
            && await IsEarliestOrganizationAdminAsync(tenant.UserId))
            return RedirectToAction("BootstrapPlatform", "Setup");

        if (tenant.OrganizationId is null)
        {
            if (User.IsInRole(PlatformRoleCodes.SuperDeveloper) || User.IsInRole(PlatformRoleCodes.Builder))
                return RedirectToAction("Organizations", "Platform");
            return await db.Organizations.AnyAsync() ? View("NoAccess") : RedirectToAction("Index", "Setup");
        }
        var orgId = tenant.OrganizationId.Value;
        var organizationBranding = await db.Organizations
            .Where(x => x.Id == orgId)
            .Select(x => new { x.Name, x.LogoPath })
            .FirstOrDefaultAsync();
        ViewBag.Organization = organizationBranding?.Name;
        ViewBag.OrganizationLogoPath = organizationBranding?.LogoPath;
        var canViewAllRequests = tenant.HasPermission(PermissionCodes.ViewAllRequests);
        var canReviewRequests = tenant.HasPermission(PermissionCodes.ReviewRequests);
        var canViewAllComplaints = tenant.HasPermission(PermissionCodes.ViewAllComplaints);
        var canManageMaintenance = tenant.HasPermission(PermissionCodes.ManageMaintenance);
        var canReviewPayments = tenant.HasPermission(PermissionCodes.ReviewMaintenancePayments);
        var canManageWork = tenant.HasPermission(PermissionCodes.ManageWork);
        ViewBag.OpenRequests = await db.Requests.CountAsync(x => x.Status != "Closed" && x.Status != "Rejected"
            && (canViewAllRequests || canReviewRequests || x.SubmitterId == tenant.UserId));
        ViewBag.OpenComplaints = await db.Complaints.CountAsync(x => x.Status != "Closed" && x.Status != "Resolved"
            && (canViewAllComplaints || x.SubmitterId == tenant.UserId));
        ViewBag.PendingPayments = await db.MaintenancePayments.CountAsync(x => x.Status == "Submitted"
            && (canManageMaintenance || canReviewPayments || db.MaintenanceBills.Any(b => b.Id == x.MaintenanceBillId
                && db.HouseUnitMembers.Any(m => m.HouseUnitId == b.HouseUnitId && m.UserId == tenant.UserId))));
        ViewBag.OpenWork = await db.WorkItems.CountAsync(x => x.Status != "Completed"
            && (canManageWork || x.AssignedTo == tenant.UserId));
        ViewBag.Role = tenant.Role;
        ViewBag.UpNext = await db.Meetings.Where(x => x.OrganizationId == orgId && x.StartsOn >= DateTime.Today && x.IsPublished).OrderBy(x => x.StartsOn).Take(3).ToListAsync();
        return View();
    }

    private async Task<bool> IsEarliestOrganizationAdminAsync(string userId)
    {
        var firstAdminUserId = await db.OrganizationMemberships
            .IgnoreQueryFilters()
            .Where(membership => membership.IsActive && membership.RoleMaster.Code == OrganizationRoleCodes.OrgAdmin)
            .OrderBy(membership => membership.CreatedOn)
            .Select(membership => membership.UserId)
            .FirstOrDefaultAsync();
        return firstAdminUserId == userId;
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> SwitchOrganization(Guid organizationId, string? returnUrl)
    {
        var user = await users.GetUserAsync(User);
        if (user is null)
            return Challenge();

        var principal = await tenantClaims.CreateForOrganizationAsync(user, organizationId);
        if (principal is null)
            return Forbid();

        var ticket = await HttpContext.AuthenticateAsync(IdentityConstants.ApplicationScheme);
        if (!ticket.Succeeded)
            return Challenge();

        await HttpContext.SignInAsync(IdentityConstants.ApplicationScheme, principal, ticket.Properties);
        return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl) : RedirectToAction(nameof(Index));
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public async Task<IActionResult> Error()
    {
        Response.StatusCode = StatusCodes.Status500InternalServerError;
        var exceptionFeature = HttpContext.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
        if (exceptionFeature is not null)
            logger.LogError(exceptionFeature.Error, "Unhandled application exception at {RequestPath}.", exceptionFeature.Path);
        var ticket = exceptionFeature is null
            ? null
            : await errorTickets.CreateAsync(HttpContext, exceptionFeature);
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier,
            TicketNumber = ticket?.TicketNumber
        });
    }
}
