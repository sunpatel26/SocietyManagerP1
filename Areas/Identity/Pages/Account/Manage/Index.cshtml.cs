using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using SocietyManager.Data;
using SocietyManager.Models;
using SocietyManager.Services;

namespace SocietyManager.Areas.Identity.Pages.Account.Manage;

[Authorize]
public sealed class IndexModel(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager,
    ApplicationDbContext db,
    TenantContext tenantContext) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string Username { get; private set; } = "";
    public string Email { get; private set; } = "";
    public string RoleDisplay { get; private set; } = "Not assigned";

    [TempData]
    public string? StatusMessage { get; set; }

    public async Task<IActionResult> OnGetAsync()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null)
            return NotFound("Unable to load your account.");

        await LoadAccountDetailsAsync(user);
        Input = new InputModel
        {
            FirstName = user.FirstName,
            LastName = user.LastName,
            Mobile = string.IsNullOrWhiteSpace(user.Mobile) ? user.PhoneNumber ?? "" : user.Mobile
        };
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null)
            return NotFound("Unable to load your account.");

        if (!ModelState.IsValid)
        {
            await LoadAccountDetailsAsync(user);
            return Page();
        }

        var mobile = Input.Mobile.Trim();
        user.FirstName = Input.FirstName.Trim();
        user.LastName = Input.LastName.Trim();
        if (!string.Equals(user.PhoneNumber, mobile, StringComparison.Ordinal))
            user.PhoneNumberConfirmed = false;
        user.Mobile = mobile;
        user.PhoneNumber = mobile;

        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);

            await LoadAccountDetailsAsync(user);
            return Page();
        }

        await signInManager.RefreshSignInAsync(user);
        StatusMessage = "Your profile has been updated.";
        return RedirectToPage();
    }

    private async Task LoadAccountDetailsAsync(ApplicationUser user)
    {
        Username = user.UserName ?? "";
        Email = user.Email ?? "";

        if (tenantContext.OrganizationId is not Guid organizationId)
        {
            RoleDisplay = "Not assigned";
            return;
        }

        var roles = await db.OrganizationMemberships
            .AsNoTracking()
            .Where(membership => membership.OrganizationId == organizationId
                && membership.UserId == user.Id
                && membership.IsActive)
            .Select(membership => membership.RoleMaster.Name)
            .Distinct()
            .OrderBy(name => name)
            .ToListAsync();

        RoleDisplay = roles.Count == 0 ? "Not assigned" : string.Join(", ", roles);
    }

    public sealed class InputModel
    {
        [Required, StringLength(100)]
        [Display(Name = "First name")]
        public string FirstName { get; set; } = "";

        [Required, StringLength(100)]
        [Display(Name = "Last name")]
        public string LastName { get; set; } = "";

        [Required, Phone, StringLength(30)]
        [Display(Name = "Mobile number")]
        public string Mobile { get; set; } = "";
    }
}
