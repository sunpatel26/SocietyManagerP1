using System.ComponentModel.DataAnnotations;
using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocietyManager.Data;
using SocietyManager.Models;

namespace SocietyManager.Controllers;

[Authorize]
public class SetupController(
    ApplicationDbContext db,
    UserManager<ApplicationUser> users,
    RoleManager<IdentityRole> roles,
    SignInManager<ApplicationUser> signIn) : Controller
{
    [AllowAnonymous, HttpGet]
    public async Task<IActionResult> Index()
    {
        if (!await users.Users.AnyAsync())
            return View(new PlatformBootstrapModel());

        var currentUser = await users.GetUserAsync(User);
        if (currentUser is not null && await users.IsInRoleAsync(currentUser, PlatformRoleCodes.SuperDeveloper))
            return RedirectToAction("Organizations", "Platform");
        if (currentUser is not null && await IsEarliestOrganizationAdminAsync(currentUser.Id))
            return RedirectToAction(nameof(BootstrapPlatform));
        if (User.IsInRole(PlatformRoleCodes.Builder))
            return RedirectToAction("Organizations", "Platform");

        return User.Identity?.IsAuthenticated == true
            ? RedirectToAction("Index", "Home")
            : RedirectToPage("/Account/Login", new { area = "Identity" });
    }

    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(PlatformBootstrapModel model)
    {
        if (await users.Users.AnyAsync())
            return RedirectToPage("/Account/Login", new { area = "Identity" });
        if (!ModelState.IsValid)
            return View(model);

        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        if (await users.Users.AnyAsync())
        {
            await transaction.RollbackAsync();
            return RedirectToPage("/Account/Login", new { area = "Identity" });
        }

        if (!await EnsurePlatformRolesAsync())
        {
            await transaction.RollbackAsync();
            return View(model);
        }

        var email = model.Email.Trim();
        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FirstName = model.FirstName.Trim(),
            LastName = model.LastName.Trim(),
            Mobile = model.Mobile.Trim(),
            PhoneNumber = model.Mobile.Trim()
        };
        var createResult = await users.CreateAsync(user, model.Password);
        if (!createResult.Succeeded)
        {
            await transaction.RollbackAsync();
            AddIdentityErrors(createResult);
            return View(model);
        }

        var roleResult = await users.AddToRoleAsync(user, PlatformRoleCodes.SuperDeveloper);
        if (!roleResult.Succeeded)
        {
            await transaction.RollbackAsync();
            AddIdentityErrors(roleResult);
            return View(model);
        }

        await transaction.CommitAsync();
        await signIn.SignInAsync(user, isPersistent: false);
        return RedirectToAction("Organizations", "Platform");
    }

    [HttpGet]
    public async Task<IActionResult> BootstrapPlatform()
    {
        if (await PlatformSuperDeveloperExistsAsync())
            return RedirectToAction("Index", "Home");
        var currentUser = await users.GetUserAsync(User);
        if (currentUser is null || !await IsEarliestOrganizationAdminAsync(currentUser.Id))
            return Forbid();

        return View(new ExistingPlatformBootstrapModel
        {
            Email = currentUser.Email ?? "",
            FirstName = currentUser.FirstName,
            LastName = currentUser.LastName
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> BootstrapPlatform(ExistingPlatformBootstrapModel model)
    {
        if (await PlatformSuperDeveloperExistsAsync())
            return RedirectToAction("Index", "Home");
        var currentUser = await users.GetUserAsync(User);
        if (currentUser is null || !await IsEarliestOrganizationAdminAsync(currentUser.Id))
            return Forbid();
        if (!ModelState.IsValid)
            return View(model);

        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        if (await PlatformSuperDeveloperExistsAsync())
        {
            await transaction.RollbackAsync();
            return RedirectToAction("Index", "Home");
        }

        if (!await EnsurePlatformRolesAsync())
        {
            await transaction.RollbackAsync();
            return View(model);
        }

        var roleResult = await users.AddToRoleAsync(currentUser, PlatformRoleCodes.SuperDeveloper);
        if (!roleResult.Succeeded)
        {
            await transaction.RollbackAsync();
            AddIdentityErrors(roleResult);
            return View(model);
        }

        await transaction.CommitAsync();
        await signIn.RefreshSignInAsync(currentUser);
        return RedirectToAction("Organizations", "Platform");
    }

    [HttpGet]
    public IActionResult CreateAdmin() =>
        User.IsInRole(PlatformRoleCodes.SuperDeveloper)
            ? RedirectToAction("CreateOrganization", "Platform")
            : Forbid();

    private async Task<bool> EnsurePlatformRolesAsync()
    {
        foreach (var roleName in new[] { PlatformRoleCodes.SuperDeveloper, PlatformRoleCodes.Builder })
        {
            if (await roles.RoleExistsAsync(roleName))
                continue;
            var result = await roles.CreateAsync(new IdentityRole(roleName));
            if (result.Succeeded)
                continue;
            AddIdentityErrors(result);
            return false;
        }
        return true;
    }

    private async Task<bool> PlatformSuperDeveloperExistsAsync() =>
        (await users.GetUsersInRoleAsync(PlatformRoleCodes.SuperDeveloper)).Count > 0;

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

    private void AddIdentityErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
            ModelState.AddModelError(string.Empty, error.Description);
    }
}

public sealed class PlatformBootstrapModel
{
    [Required, StringLength(100)]
    public string FirstName { get; set; } = "";

    [Required, StringLength(100)]
    public string LastName { get; set; } = "";

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = "";

    [Required, Phone, StringLength(30)]
    public string Mobile { get; set; } = "";

    [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = "";

    [Required, DataType(DataType.Password), Compare(nameof(Password))]
    public string ConfirmPassword { get; set; } = "";
}

public sealed class ExistingPlatformBootstrapModel
{
    public string Email { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
}
