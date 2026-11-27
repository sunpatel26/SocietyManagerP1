using System.ComponentModel.DataAnnotations;
using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocietyManager.Data;
using SocietyManager.Models;
using SocietyManager.Services;

namespace SocietyManager.Controllers;

[Authorize(Roles = PlatformRoleCodes.SuperDeveloper + "," + PlatformRoleCodes.Builder)]
public sealed class PlatformController(
    ApplicationDbContext db,
    UserManager<ApplicationUser> users,
    TenantContext tenant,
    OrganizationLogoStorage logoStorage) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Organizations()
    {
        var organizations = db.Organizations.AsNoTracking();
        if (User.IsInRole(PlatformRoleCodes.Builder))
            organizations = organizations.Where(x => x.BuilderUserId == tenant.UserId);

        var organizationList = await organizations.OrderBy(x => x.Name).ToListAsync();
        var organizationIds = organizationList.Select(x => x.Id).ToArray();
        var memberCounts = await db.OrganizationMemberships
            .IgnoreQueryFilters()
            .Where(x => organizationIds.Contains(x.OrganizationId))
            .GroupBy(x => x.OrganizationId)
            .Select(group => new
            {
                OrganizationId = group.Key,
                Count = group.Select(x => x.UserId).Distinct().Count()
            })
            .ToDictionaryAsync(x => x.OrganizationId, x => x.Count);
        var rows = new List<PlatformOrganizationRow>();
        foreach (var organization in organizationList)
        {
            var builderEmail = organization.BuilderUserId is null
                ? null
                : (await users.FindByIdAsync(organization.BuilderUserId))?.Email;
            rows.Add(new PlatformOrganizationRow(
                organization,
                builderEmail,
                memberCounts.GetValueOrDefault(organization.Id)));
        }
        return View(new PlatformOrganizationsPageModel(rows, User.IsInRole(PlatformRoleCodes.SuperDeveloper)));
    }

    [HttpGet]
    public async Task<IActionResult> CreateOrganization()
    {
        var model = new CreateOrganizationModel { Type = "Housing Society", Currency = "INR", MaintenanceDueDay = 10 };
        if (User.IsInRole(PlatformRoleCodes.SuperDeveloper))
            model.BuilderOptions = await LoadBuilderOptionsAsync();
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken, RequestSizeLimit(3 * 1024 * 1024)]
    public async Task<IActionResult> CreateOrganization(CreateOrganizationModel model)
    {
        var isSuperDeveloper = User.IsInRole(PlatformRoleCodes.SuperDeveloper);
        if (isSuperDeveloper)
            model.BuilderOptions = await LoadBuilderOptionsAsync();
        model.Name = model.Name?.Trim() ?? "";
        model.Type = model.Type?.Trim() ?? "";
        model.Address = model.Address?.Trim();
        model.Phone = model.Phone?.Trim();
        model.Currency = model.Currency?.Trim().ToUpperInvariant() ?? "";
        model.AdminFirstName = model.AdminFirstName?.Trim() ?? "";
        model.AdminLastName = model.AdminLastName?.Trim() ?? "";
        model.AdminEmail = model.AdminEmail?.Trim() ?? "";
        model.AdminMobile = model.AdminMobile?.Trim() ?? "";

        var logoError = await logoStorage.ValidateAsync(model.Logo, HttpContext.RequestAborted);
        if (logoError is not null)
            ModelState.AddModelError(nameof(model.Logo), logoError);

        if (!ModelState.IsValid)
            return View(model);

        if (await db.Organizations.AnyAsync(x => x.Name == model.Name))
        {
            ModelState.AddModelError(nameof(model.Name), "An organization with this name already exists.");
            return View(model);
        }

        if (await users.FindByEmailAsync(model.AdminEmail) is not null)
        {
            ModelState.AddModelError(nameof(model.AdminEmail), "An account with this email already exists.");
            return View(model);
        }

        var builderUserId = isSuperDeveloper ? model.BuilderUserId : tenant.UserId;
        if (builderUserId is not null)
        {
            var builder = await users.FindByIdAsync(builderUserId);
            if (builder is null || !await users.IsInRoleAsync(builder, PlatformRoleCodes.Builder))
            {
                ModelState.AddModelError(nameof(model.BuilderUserId), "Select a valid Builder account.");
                return View(model);
            }
        }

        var adminRole = await db.RoleMasters.SingleOrDefaultAsync(role =>
            role.Code == OrganizationRoleCodes.OrgAdmin && role.IsActive);
        if (adminRole is null)
            return Problem("The Organization Admin role is not configured.");
        var householderRole = await db.RoleMasters.IgnoreQueryFilters().SingleOrDefaultAsync(role =>
            role.OrganizationId == null
            && role.Code == OrganizationRoleCodes.Householder
            && role.IsActive);
        if (householderRole is null)
            return Problem("The default Householder role is not active or configured.");

        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var organization = new Organization
        {
            Name = model.Name,
            Type = model.Type,
            Address = model.Address ?? "",
            Phone = model.Phone ?? "",
            Currency = model.Currency,
            MaintenanceDueDay = model.MaintenanceDueDay,
            BuilderUserId = builderUserId
        };
        var adminEmail = model.AdminEmail;
        var admin = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            FirstName = model.AdminFirstName,
            LastName = model.AdminLastName,
            Mobile = model.AdminMobile,
            PhoneNumber = model.AdminMobile
        };

        var createResult = await users.CreateAsync(admin, model.AdminPassword);
        if (!createResult.Succeeded)
        {
            await transaction.RollbackAsync();
            AddIdentityErrors(createResult);
            return View(model);
        }

        if (model.Logo is { Length: > 0 })
            organization.LogoPath = await logoStorage.SaveAsync(model.Logo, HttpContext.RequestAborted);

        db.Organizations.Add(organization);
        var memberships = new[]
        {
            new OrganizationMembership
            {
                OrganizationId = organization.Id,
                UserId = admin.Id,
                RoleMasterId = adminRole.Id,
                CreatedBy = tenant.UserId
            },
            new OrganizationMembership
            {
                OrganizationId = organization.Id,
                UserId = admin.Id,
                RoleMasterId = householderRole.Id,
                CreatedBy = tenant.UserId
            }
        };
        db.OrganizationMemberships.AddRange(memberships);
        var builtInRoles = await db.RoleMasters.IgnoreQueryFilters()
            .Where(role => role.OrganizationId == null && role.IsActive)
            .ToListAsync();
        db.OrganizationRolePermissions.AddRange(
            builtInRoles.SelectMany(role => PermissionMasterDefaults.Permissions.Select(permission =>
                new OrganizationRolePermission
                {
                    OrganizationId = organization.Id,
                    RoleMasterId = role.Id,
                    PermissionCode = permission.Code,
                    IsGranted = PermissionDefaults.Grants(role.Code, permission.Code),
                    CreatedBy = tenant.UserId
                })));
        var sortOrders = new Dictionary<string, int>(StringComparer.Ordinal);
        db.OrganizationMasterValues.AddRange(OrganizationMasterDefaults.Values.Select(value =>
        {
            sortOrders.TryGetValue(value.TypeCode, out var sortOrder);
            sortOrders[value.TypeCode] = sortOrder + 1;
            return new OrganizationMasterValue
            {
                OrganizationId = organization.Id,
                TypeCode = value.TypeCode,
                Code = value.Code,
                Name = value.Name,
                SortOrder = sortOrder,
                CreatedBy = tenant.UserId
            };
        }));
        db.AuditEvents.Add(new AuditEvent
        {
            OrganizationId = organization.Id,
            CreatedBy = tenant.UserId,
            Action = "OrganizationCreated",
            RecordType = "Organization",
            RecordId = organization.Id,
            Details = "Organization and initial Organization Admin account created"
        });
        try
        {
            await db.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        catch (DbUpdateException)
        {
            logoStorage.Delete(organization.LogoPath);
            throw;
        }

        TempData["Message"] = "Organization and its Organization Admin account were created.";
        return RedirectToAction(nameof(Organizations));
    }

    [HttpGet]
    public async Task<IActionResult> EditOrganization(Guid id)
    {
        var organization = await FindManageableOrganizationAsync(id);
        if (organization is null)
            return NotFound();

        var model = new EditOrganizationModel(organization);
        if (User.IsInRole(PlatformRoleCodes.SuperDeveloper))
            model.BuilderOptions = await LoadBuilderOptionsAsync();
        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken, RequestSizeLimit(3 * 1024 * 1024)]
    public async Task<IActionResult> EditOrganization(EditOrganizationModel model)
    {
        var organization = await FindManageableOrganizationAsync(model.Id);
        if (organization is null)
            return NotFound();

        model.Name = model.Name?.Trim() ?? "";
        model.Type = model.Type?.Trim() ?? "";
        model.Address = model.Address?.Trim();
        model.Phone = model.Phone?.Trim();
        model.Currency = model.Currency?.Trim().ToUpperInvariant() ?? "";
        model.LogoPath = organization.LogoPath;
        if (User.IsInRole(PlatformRoleCodes.SuperDeveloper))
            model.BuilderOptions = await LoadBuilderOptionsAsync();
        var logoError = await logoStorage.ValidateAsync(model.Logo, HttpContext.RequestAborted);
        if (logoError is not null)
            ModelState.AddModelError(nameof(model.Logo), logoError);

        if (!ModelState.IsValid)
            return View(model);

        if (await db.Organizations.AnyAsync(x => x.Id != organization.Id && x.Name == model.Name))
        {
            ModelState.AddModelError(nameof(model.Name), "An organization with this name already exists.");
            return View(model);
        }

        if (User.IsInRole(PlatformRoleCodes.SuperDeveloper) && model.BuilderUserId is not null)
        {
            var builder = await users.FindByIdAsync(model.BuilderUserId);
            if (builder is null || !await users.IsInRoleAsync(builder, PlatformRoleCodes.Builder))
            {
                ModelState.AddModelError(nameof(model.BuilderUserId), "Select a valid Builder account.");
                return View(model);
            }
        }

        var previousLogoPath = organization.LogoPath;
        if (model.Logo is { Length: > 0 })
            organization.LogoPath = await logoStorage.SaveAsync(model.Logo, HttpContext.RequestAborted);
        organization.Name = model.Name;
        organization.Type = model.Type;
        organization.Address = model.Address ?? "";
        organization.Phone = model.Phone ?? "";
        organization.Currency = model.Currency;
        organization.MaintenanceDueDay = model.MaintenanceDueDay;
        if (User.IsInRole(PlatformRoleCodes.SuperDeveloper))
            organization.BuilderUserId = model.BuilderUserId;
        db.AuditEvents.Add(new AuditEvent
        {
            OrganizationId = organization.Id,
            CreatedBy = tenant.UserId,
            Action = "OrganizationUpdated",
            RecordType = "Organization",
            RecordId = organization.Id
        });
        try
        {
            await db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            if (!string.Equals(previousLogoPath, organization.LogoPath, StringComparison.Ordinal))
                logoStorage.Delete(organization.LogoPath);
            throw;
        }
        if (!string.Equals(previousLogoPath, organization.LogoPath, StringComparison.Ordinal))
            logoStorage.Delete(previousLogoPath);

        TempData["Message"] = $"Organization {organization.Name} updated.";
        return RedirectToAction(nameof(Organizations));
    }

    [Authorize(Roles = PlatformRoleCodes.SuperDeveloper)]
    [HttpGet]
    public async Task<IActionResult> Builders()
        => View(await LoadBuildersAsync(new CreateBuilderModel()));

    [Authorize(Roles = PlatformRoleCodes.SuperDeveloper)]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateBuilder([Bind(Prefix = "Input")] CreateBuilderModel model)
    {
        model.FirstName = model.FirstName?.Trim() ?? "";
        model.LastName = model.LastName?.Trim() ?? "";
        model.Email = model.Email?.Trim() ?? "";
        model.Mobile = model.Mobile?.Trim() ?? "";
        if (!ModelState.IsValid)
            return View("Builders", await LoadBuildersAsync(model));

        if (await users.FindByEmailAsync(model.Email) is not null)
        {
            ModelState.AddModelError("Input.Email", "An account with this email already exists.");
            return View("Builders", await LoadBuildersAsync(model));
        }

        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var builder = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FirstName = model.FirstName,
            LastName = model.LastName,
            Mobile = model.Mobile,
            PhoneNumber = model.Mobile
        };
        var result = await users.CreateAsync(builder, model.Password);
        if (result.Succeeded)
            result = await users.AddToRoleAsync(builder, PlatformRoleCodes.Builder);
        if (!result.Succeeded)
        {
            await transaction.RollbackAsync();
            AddIdentityErrors(result);
            return View("Builders", await LoadBuildersAsync(model));
        }

        await transaction.CommitAsync();
        TempData["Message"] = "Platform Builder account created.";
        return RedirectToAction(nameof(Builders));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleOrganization(Guid id)
    {
        var organization = await FindManageableOrganizationAsync(id);
        if (organization is null)
            return NotFound();

        organization.IsActive = !organization.IsActive;
        db.AuditEvents.Add(new AuditEvent
        {
            OrganizationId = organization.Id,
            CreatedBy = tenant.UserId,
            Action = organization.IsActive ? "OrganizationActivated" : "OrganizationDeactivated",
            RecordType = "Organization",
            RecordId = organization.Id
        });
        await db.SaveChangesAsync();

        TempData["Message"] = $"Organization {organization.Name} {(organization.IsActive ? "activated" : "deactivated")}.";
        return RedirectToAction(nameof(Organizations));
    }

    private async Task<BuildersPageModel> LoadBuildersAsync(CreateBuilderModel input)
    {
        var builderUsers = await users.GetUsersInRoleAsync(PlatformRoleCodes.Builder);
        return new BuildersPageModel(input, builderUsers.OrderBy(user => user.Email).ToList());
    }

    private async Task<Organization?> FindManageableOrganizationAsync(Guid id)
    {
        var isSuperDeveloper = User.IsInRole(PlatformRoleCodes.SuperDeveloper);
        var isBuilder = User.IsInRole(PlatformRoleCodes.Builder);
        return await db.Organizations.FirstOrDefaultAsync(organization =>
            organization.Id == id
            && (isSuperDeveloper || (isBuilder && organization.BuilderUserId == tenant.UserId)));
    }

    private async Task<IReadOnlyList<BuilderOption>> LoadBuilderOptionsAsync()
    {
        var builderUsers = await users.GetUsersInRoleAsync(PlatformRoleCodes.Builder);
        return builderUsers
            .OrderBy(user => user.Email)
            .Select(user => new BuilderOption(user.Id, user.Email ?? user.UserName ?? user.Id))
            .ToList();
    }

    private void AddIdentityErrors(IdentityResult result)
    {
        foreach (var error in result.Errors)
            ModelState.AddModelError(string.Empty, error.Description);
    }
}

public sealed class CreateOrganizationModel
{
    [Required, StringLength(160)]
    public string Name { get; set; } = "";

    [Required, StringLength(60)]
    public string Type { get; set; } = "";

    [StringLength(400)]
    public string? Address { get; set; }

    [StringLength(30)]
    public string? Phone { get; set; }

    [Required, StringLength(10)]
    public string Currency { get; set; } = "INR";

    [Range(1, 28)]
    public int MaintenanceDueDay { get; set; } = 10;

    [Display(Name = "Organization logo")]
    public IFormFile? Logo { get; set; }

    public string? BuilderUserId { get; set; }
    public IReadOnlyList<BuilderOption> BuilderOptions { get; set; } = [];

    [Required, StringLength(100)]
    public string AdminFirstName { get; set; } = "";

    [Required, StringLength(100)]
    public string AdminLastName { get; set; } = "";

    [Required, EmailAddress, StringLength(256)]
    public string AdminEmail { get; set; } = "";

    [Required, Phone, StringLength(30)]
    public string AdminMobile { get; set; } = "";

    [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 6)]
    public string AdminPassword { get; set; } = "";

    [Required, DataType(DataType.Password), Compare(nameof(AdminPassword))]
    public string ConfirmAdminPassword { get; set; } = "";
}

public sealed class EditOrganizationModel
{
    public EditOrganizationModel() { }

    public EditOrganizationModel(Organization organization)
    {
        Id = organization.Id;
        Name = organization.Name;
        Type = organization.Type;
        Address = organization.Address;
        Phone = organization.Phone;
        Currency = organization.Currency;
        MaintenanceDueDay = organization.MaintenanceDueDay;
        LogoPath = organization.LogoPath;
        BuilderUserId = organization.BuilderUserId;
    }

    public Guid Id { get; set; }

    [Required, StringLength(160)]
    public string Name { get; set; } = "";

    [Required, StringLength(60)]
    public string Type { get; set; } = "";

    [StringLength(400)]
    public string? Address { get; set; }

    [StringLength(30)]
    public string? Phone { get; set; }

    [Required, StringLength(10)]
    public string Currency { get; set; } = "INR";

    [Range(1, 28)]
    public int MaintenanceDueDay { get; set; } = 10;

    [Display(Name = "Organization logo")]
    public IFormFile? Logo { get; set; }

    public string? LogoPath { get; set; }

    public string? BuilderUserId { get; set; }
    public IReadOnlyList<BuilderOption> BuilderOptions { get; set; } = [];
}

public sealed record BuilderOption(string Id, string Email);
public sealed record PlatformOrganizationRow(Organization Organization, string? BuilderEmail, int MemberCount);
public sealed record PlatformOrganizationsPageModel(
    IReadOnlyList<PlatformOrganizationRow> Organizations,
    bool IsSuperDeveloper);

public sealed class CreateBuilderModel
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

public sealed record BuildersPageModel(CreateBuilderModel Input, IReadOnlyList<ApplicationUser> Builders);
