using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace SocietyManager.Models;

public sealed class ApplicationUser : IdentityUser
{
    [Required, StringLength(100)]
    public string FirstName { get; set; } = "";

    [Required, StringLength(100)]
    public string LastName { get; set; } = "";

    [Required, StringLength(30)]
    public string Mobile { get; set; } = "";
}
