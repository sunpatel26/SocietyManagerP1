using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace SocietyManager.Areas.Identity.Pages.Account.Manage;

[Authorize]
public sealed class PersonalDataModel : PageModel
{
    public IActionResult OnGet() => NotFound();

    public IActionResult OnGetDownloadPersonalData() => NotFound();

    public IActionResult OnPost() => NotFound();

    public IActionResult OnPostDeletePersonalData() => NotFound();
}
