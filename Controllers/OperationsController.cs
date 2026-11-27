using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocietyManager.Data;
using SocietyManager.Models;
using SocietyManager.Services;

namespace SocietyManager.Controllers;

[Authorize]
public class OperationsController(
    ApplicationDbContext db,
    TenantContext tenant,
    UserManager<ApplicationUser> users,
    OrganizationLogoStorage logoStorage) : Controller
{
    private Guid? OrgId => tenant.OrganizationId;
    private string UserId => tenant.UserId;
    private bool Can(string permission) => tenant.HasPermission(permission);

    public async Task<IActionResult> Members(string? search, Guid? roleMasterId, bool? isActive) {
        if (OrgId is null || !Can(PermissionCodes.ManageMembers)) return Forbid();
        if (!ModelState.IsValid) return BadRequest("Invalid member filter.");
        search = search?.Trim();
        if (string.IsNullOrEmpty(search)) search = null;

        var roles = await db.RoleMasters.AsNoTracking().OrderBy(x => x.Name).ToListAsync();
        if (roleMasterId.HasValue && roles.All(x => x.Id != roleMasterId.Value))
            return BadRequest("Select a role from this organization.");

        var memberships = await db.OrganizationMemberships
            .Include(x => x.RoleMaster)
            .Where(x => x.OrganizationId == OrgId)
            .OrderBy(x => x.RoleMaster.Name)
            .ThenBy(x => x.UserId)
            .ToListAsync();
        var userIds = memberships.Select(x => x.UserId).Distinct().ToArray();
        var memberUsers = await users.Users
            .AsNoTracking()
            .Where(x => userIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id);
        var memberUnits = await db.HouseUnitMembers
            .AsNoTracking()
            .Where(x => x.OrganizationId == OrgId && userIds.Contains(x.UserId))
            .Join(db.HouseUnits,
                membership => membership.HouseUnitId,
                unit => unit.Id,
                (membership, unit) => new MemberHouseUnit(
                    membership.UserId,
                    unit.UnitNumber,
                    unit.UnitType,
                    unit.OwnerName,
                    unit.MonthlyCharge,
                    membership.IsPrimary))
            .ToListAsync();
        var unitsByMember = memberUnits
            .GroupBy(x => x.UserId)
            .ToDictionary(
                group => group.Key,
                group => (IReadOnlyList<MemberHouseUnit>)group
                    .OrderByDescending(x => x.IsPrimary)
                    .ThenBy(x => x.UnitNumber)
                    .ToList());
        ViewBag.Currency = await db.Organizations
            .Where(x => x.Id == OrgId)
            .Select(x => x.Currency)
            .SingleAsync();
        var allMembers = memberships
            .GroupBy(x => x.UserId)
            .Select(group => new MemberRow(
                group.Key,
                memberUsers.TryGetValue(group.Key, out var memberUser)
                    ? $"{memberUser.FirstName} {memberUser.LastName}".Trim()
                    : "",
                memberUsers.TryGetValue(group.Key, out memberUser) ? memberUser.Email ?? "(account unavailable)" : "(account unavailable)",
                group.Select(x => x.RoleMasterId).Distinct().ToList(),
                group.Select(x => x.RoleMaster.Name).Distinct().OrderBy(name => name).ToList(),
                group.Any(x => x.IsActive),
                unitsByMember.TryGetValue(group.Key, out var associatedUnits)
                    ? associatedUnits
                    : Array.Empty<MemberHouseUnit>()))
            .OrderBy(x => x.Email)
            .ToList();
        var filteredMembers = allMembers
            .Where(x => !roleMasterId.HasValue || x.RoleMasterIds.Contains(roleMasterId.Value))
            .Where(x => !isActive.HasValue || x.IsActive == isActive.Value)
            .Where(x => search is null
                || x.Name.Contains(search, StringComparison.OrdinalIgnoreCase)
                || x.Email.Contains(search, StringComparison.OrdinalIgnoreCase))
            .ToList();
        return View(new MembersPageModel(filteredMembers, roles, search, roleMasterId, isActive, allMembers.Count));
    }

    [HttpGet]
    public async Task<IActionResult> NewMember()
    {
        if (OrgId is null || !Can(PermissionCodes.ManageMembers)) return Forbid();
        return View(new CreateMemberPageModel { Roles = await ActiveRolesAsync() });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> NewMember(CreateMemberPageModel model)
    {
        if (OrgId is null || !Can(PermissionCodes.ManageMembers)) return Forbid();

        model.FirstName = model.FirstName?.Trim() ?? "";
        model.LastName = model.LastName?.Trim() ?? "";
        model.Email = model.Email?.Trim() ?? "";
        model.Mobile = model.Mobile?.Trim() ?? "";
        model.Roles = await ActiveRolesAsync();

        if (!ModelState.IsValid)
            return View(model);

        var selectedRoleIds = model.RoleMasterIds.Distinct().ToHashSet();
        var selectedRoles = model.Roles.Where(x => selectedRoleIds.Contains(x.Id)).ToList();
        var householderRole = model.Roles.SingleOrDefault(x =>
            x.OrganizationId == null && x.Code == OrganizationRoleCodes.Householder);
        if (selectedRoles.Count != selectedRoleIds.Count)
        {
            ModelState.AddModelError(nameof(model.RoleMasterIds), "Select only active organization roles.");
            return View(model);
        }
        if (householderRole is null)
        {
            ModelState.AddModelError(string.Empty, "The default Householder role is not active or configured.");
            return View(model);
        }

        if (await users.FindByEmailAsync(model.Email) is not null)
        {
            ModelState.AddModelError(nameof(model.Email), "An account with this email already exists. Add that account from Members & roles instead.");
            return View(model);
        }

        await using var transaction = await db.Database.BeginTransactionAsync();
        var user = new ApplicationUser
        {
            UserName = model.Email,
            Email = model.Email,
            FirstName = model.FirstName,
            LastName = model.LastName,
            Mobile = model.Mobile,
            PhoneNumber = model.Mobile
        };

        var createResult = await users.CreateAsync(user, model.Password);
        if (!createResult.Succeeded)
        {
            await transaction.RollbackAsync();
            foreach (var error in createResult.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        var memberships = selectedRoles
            .Append(householderRole)
            .DistinctBy(x => x.Id)
            .Select(role => new OrganizationMembership
            {
                OrganizationId = OrgId.Value,
                UserId = user.Id,
                RoleMasterId = role.Id,
                IsActive = true,
                CreatedBy = UserId
            })
            .ToList();
        db.OrganizationMemberships.AddRange(memberships);
        db.AuditEvents.Add(Audit("MemberAccountCreated", "OrganizationMembership", memberships[0].Id));
        await db.SaveChangesAsync();
        await transaction.CommitAsync();

        TempData["Message"] = "The society member account was created with the default Householder role and selected additional roles.";
        return RedirectToAction(nameof(Members));
    }

    [HttpGet]
    public async Task<IActionResult> EditMember(string userId)
    {
        if (OrgId is null || !Can(PermissionCodes.ManageMembers)) return Forbid();
        if (string.IsNullOrWhiteSpace(userId)
            || !await db.OrganizationMemberships.AnyAsync(x => x.OrganizationId == OrgId && x.UserId == userId))
            return NotFound();

        var user = await users.FindByIdAsync(userId);
        if (user is null) return NotFound();
        return View(new EditMemberModel
        {
            UserId = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Mobile = user.Mobile
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditMember(EditMemberModel model)
    {
        if (OrgId is null || !Can(PermissionCodes.ManageMembers)) return Forbid();
        model.FirstName = model.FirstName?.Trim() ?? "";
        model.LastName = model.LastName?.Trim() ?? "";
        model.Mobile = model.Mobile?.Trim() ?? "";
        if (!ModelState.IsValid) return View(model);

        var membership = await db.OrganizationMemberships
            .FirstOrDefaultAsync(x => x.OrganizationId == OrgId && x.UserId == model.UserId);
        if (membership is null) return NotFound();

        var user = await users.FindByIdAsync(model.UserId);
        if (user is null) return NotFound();
        user.FirstName = model.FirstName;
        user.LastName = model.LastName;
        user.Mobile = model.Mobile;
        user.PhoneNumber = model.Mobile;

        var updateResult = await users.UpdateAsync(user);
        if (!updateResult.Succeeded)
        {
            foreach (var error in updateResult.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        membership.ModifiedOn = DateTime.UtcNow;
        db.AuditEvents.Add(Audit("MemberProfileUpdated", "OrganizationMembership", membership.Id));
        await db.SaveChangesAsync();
        TempData["Message"] = "Member details updated.";
        return RedirectToAction(nameof(Members));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddMember(string email, List<Guid>? roleMasterIds)
    {
        if (OrgId is null || !Can(PermissionCodes.ManageMembers)) return Forbid();
        if (string.IsNullOrWhiteSpace(email)) return BadRequest("Enter a registered user's email.");

        var availableRoles = await ActiveRolesAsync();
        var requestedRoleIds = (roleMasterIds ?? []).Distinct().ToHashSet();
        var selectedRoles = availableRoles.Where(x => requestedRoleIds.Contains(x.Id)).ToList();
        if (selectedRoles.Count != requestedRoleIds.Count)
            return BadRequest("Select only active organization roles.");

        var householderRole = availableRoles.SingleOrDefault(x =>
            x.OrganizationId == null && x.Code == OrganizationRoleCodes.Householder);
        if (householderRole is null)
        {
            TempData["Message"] = "Cannot add the member because the default Householder role is not active or configured.";
            return RedirectToAction(nameof(Members));
        }

        var user = await users.FindByEmailAsync(email.Trim());
        if (user is null)
        {
            TempData["Message"] = "The person must create an account before they can be added.";
            return RedirectToAction(nameof(Members));
        }

        var existingMemberships = await db.OrganizationMemberships
            .Where(x => x.OrganizationId == OrgId && x.UserId == user.Id)
            .ToListAsync();
        var memberIsActive = existingMemberships.Count == 0 || existingMemberships.Any(x => x.IsActive);
        foreach (var membership in existingMemberships)
        {
            if (membership.IsActive != memberIsActive)
            {
                membership.IsActive = memberIsActive;
                membership.ModifiedOn = DateTime.UtcNow;
            }
        }

        var rolesToAssign = selectedRoles.Append(householderRole).DistinctBy(x => x.Id).ToList();
        var newMemberships = rolesToAssign
            .Where(role => existingMemberships.All(x => x.RoleMasterId != role.Id))
            .Select(role => new OrganizationMembership
            {
                OrganizationId = OrgId.Value,
                UserId = user.Id,
                RoleMasterId = role.Id,
                IsActive = memberIsActive,
                CreatedBy = UserId
            })
            .ToList();
        if (newMemberships.Count > 0)
        {
            db.OrganizationMemberships.AddRange(newMemberships);
            db.AuditEvents.Add(Audit("MemberRolesAssigned", "OrganizationMembership", newMemberships[0].Id));
        }
        await db.SaveChangesAsync();
        TempData["Message"] = newMemberships.Count > 0
            ? "Organization membership now includes the default Householder role and selected additional roles."
            : "The member already has the default Householder role and all selected roles.";
        return RedirectToAction(nameof(Members));
    }

    private Task<List<RoleMaster>> ActiveRolesAsync() =>
        db.RoleMasters.AsNoTracking()
            .Where(x => x.IsActive && (x.OrganizationId == null || x.OrganizationId == OrgId))
            .OrderBy(x => x.Name)
            .ToListAsync();

    private async Task<RolesAndPermissionsPageModel> LoadRolesAndPermissionsAsync()
    {
        var organizationId = OrgId!.Value;
        var roles = await db.RoleMasters.OrderBy(x => x.Name).ToListAsync();
        var permissions = await db.PermissionMasters.AsNoTracking().OrderBy(x => x.Name).ToListAsync();
        var assignments = await db.OrganizationRolePermissions
            .Where(x => x.OrganizationId == organizationId)
            .ToListAsync();
        var addedAssignments = new List<OrganizationRolePermission>();

        foreach (var role in roles)
        {
            var roleAssignments = assignments.Where(x => x.RoleMasterId == role.Id).ToList();
            var hasConfiguredAssignments = roleAssignments.Count > 0;
            foreach (var permission in permissions.Where(permission =>
                         roleAssignments.All(assignment => assignment.PermissionCode != permission.Code)))
            {
                var assignment = new OrganizationRolePermission
                {
                    OrganizationId = organizationId,
                    RoleMasterId = role.Id,
                    PermissionCode = permission.Code,
                    IsGranted = !hasConfiguredAssignments && PermissionDefaults.Grants(role.Code, permission.Code),
                    CreatedBy = UserId
                };
                addedAssignments.Add(assignment);
            }
        }

        if (addedAssignments.Count > 0)
        {
            db.OrganizationRolePermissions.AddRange(addedAssignments);
            await db.SaveChangesAsync();
            assignments.AddRange(addedAssignments);
        }

        return new RolesAndPermissionsPageModel
        {
            Roles = roles.Select(role => new RolePermissionRoleModel(
                role.Id,
                role.Code,
                role.Name,
                role.OrganizationId is null,
                role.IsActive,
                permissions.Select(permission => new RolePermissionItemModel(
                    permission.Code,
                    permission.Name,
                    assignments.Any(assignment => assignment.RoleMasterId == role.Id
                        && assignment.PermissionCode == permission.Code
                        && assignment.IsGranted))).ToList())).ToList(),
            Permissions = permissions
        };
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleMember(string userId)
    {
        if (OrgId is null || !Can(PermissionCodes.ManageMembers)) return Forbid();
        if (string.IsNullOrWhiteSpace(userId)) return BadRequest();
        var memberships = await db.OrganizationMemberships
            .Where(x => x.OrganizationId == OrgId && x.UserId == userId)
            .ToListAsync();
        if (memberships.Count == 0) return NotFound();
        var isActive = !memberships.Any(x => x.IsActive);
        foreach (var membership in memberships)
        {
            membership.IsActive = isActive;
            membership.ModifiedOn = DateTime.UtcNow;
        }
        db.AuditEvents.Add(Audit(isActive ? "MemberActivated" : "MemberDeactivated", "OrganizationMembership", memberships[0].Id));
        await db.SaveChangesAsync();
        TempData["Message"] = $"Society access {(isActive ? "activated" : "deactivated")} for all roles.";
        return RedirectToAction(nameof(Members));
    }

    [HttpGet]
    public async Task<IActionResult> RolesAndPermissions()
    {
        if (OrgId is null || !Can(PermissionCodes.ManageRolesAndPermissions)) return Forbid();
        return View(await LoadRolesAndPermissionsAsync());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateRolePermissions(Guid roleMasterId, List<string>? permissionCodes)
    {
        if (OrgId is null || !Can(PermissionCodes.ManageRolesAndPermissions)) return Forbid();
        var role = await db.RoleMasters.FirstOrDefaultAsync(x =>
            x.Id == roleMasterId && (x.OrganizationId == null || x.OrganizationId == OrgId));
        if (role is null) return NotFound();

        var selectedCodes = (permissionCodes ?? []).ToHashSet(StringComparer.Ordinal);
        var availableCodes = await db.PermissionMasters.Select(x => x.Code).ToListAsync();
        if (selectedCodes.Except(availableCodes, StringComparer.Ordinal).Any())
            return BadRequest("One or more selected permissions are not supported.");
        if (role.Code == OrganizationRoleCodes.OrgAdmin
            && !selectedCodes.Contains(PermissionCodes.ManageRolesAndPermissions))
        {
            TempData["Message"] = "Organization Admins must retain permission to manage roles and permissions.";
            return RedirectToAction(nameof(RolesAndPermissions));
        }

        await LoadRolesAndPermissionsAsync();
        var assignments = await db.OrganizationRolePermissions
            .Where(x => x.OrganizationId == OrgId && x.RoleMasterId == roleMasterId)
            .ToListAsync();
        foreach (var assignment in assignments)
            assignment.IsGranted = selectedCodes.Contains(assignment.PermissionCode);

        db.AuditEvents.Add(Audit("RolePermissionsUpdated", "RoleMaster", roleMasterId));
        await db.SaveChangesAsync();
        TempData["Message"] = "Role permissions updated.";
        return RedirectToAction(nameof(RolesAndPermissions));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateOrganizationRole([Bind(Prefix = "NewRole")] CreateOrganizationRoleModel model)
    {
        if (OrgId is null || !Can(PermissionCodes.ManageRolesAndPermissions)) return Forbid();
        model.Code = model.Code?.Trim().ToUpperInvariant() ?? "";
        model.Name = model.Name?.Trim() ?? "";
        if (!ModelState.IsValid)
        {
            TempData["Message"] = "Enter a valid role code and name.";
            return RedirectToAction(nameof(RolesAndPermissions));
        }
        if (await db.RoleMasters.AnyAsync(x => x.Code == model.Code))
        {
            TempData["Message"] = "That role code is already in use.";
            return RedirectToAction(nameof(RolesAndPermissions));
        }

        var role = new RoleMaster
        {
            Id = Guid.NewGuid(),
            OrganizationId = OrgId.Value,
            Code = model.Code,
            Name = model.Name,
            IsActive = true
        };
        db.RoleMasters.Add(role);
        var permissions = await db.PermissionMasters.AsNoTracking().Select(x => x.Code).ToListAsync();
        db.OrganizationRolePermissions.AddRange(permissions.Select(code => new OrganizationRolePermission
        {
            OrganizationId = OrgId.Value,
            RoleMasterId = role.Id,
            PermissionCode = code,
            IsGranted = false,
            CreatedBy = UserId
        }));
        db.AuditEvents.Add(Audit("OrganizationRoleCreated", "RoleMaster", role.Id));
        await db.SaveChangesAsync();
        TempData["Message"] = "Organization role created. Configure its permissions below.";
        return RedirectToAction(nameof(RolesAndPermissions));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleOrganizationRole(Guid id)
    {
        if (OrgId is null || !Can(PermissionCodes.ManageRolesAndPermissions)) return Forbid();
        var role = await db.RoleMasters.FirstOrDefaultAsync(x => x.Id == id && x.OrganizationId == OrgId);
        if (role is null) return NotFound();

        role.IsActive = !role.IsActive;
        db.AuditEvents.Add(Audit(role.IsActive ? "OrganizationRoleActivated" : "OrganizationRoleDeactivated", "RoleMaster", id));
        await db.SaveChangesAsync();
        TempData["Message"] = $"Role {role.Name} {(role.IsActive ? "activated" : "deactivated")}.";
        return RedirectToAction(nameof(RolesAndPermissions));
    }

    [HttpGet]
    public async Task<IActionResult> OrganizationSettings()
    {
        if (OrgId is null) return Forbid();
        var organization = await db.Organizations.AsNoTracking().FirstOrDefaultAsync(x => x.Id == OrgId);
        if (organization is null) return NotFound();
        ViewBag.CanEditOrganization = tenant.HasRole(OrganizationRoleCodes.OrgAdmin);
        return View(new OrganizationProfileModel(organization));
    }

    [HttpPost, ValidateAntiForgeryToken, RequestSizeLimit(3 * 1024 * 1024)]
    public async Task<IActionResult> OrganizationSettings(OrganizationProfileModel model)
    {
        if (OrgId is null || !tenant.HasRole(OrganizationRoleCodes.OrgAdmin)) return Forbid();
        var organization = await db.Organizations.FirstOrDefaultAsync(x => x.Id == OrgId);
        if (organization is null) return NotFound();

        model.Name = model.Name?.Trim() ?? "";
        model.Type = model.Type?.Trim() ?? "";
        model.Address = model.Address?.Trim();
        model.Phone = model.Phone?.Trim();
        model.Currency = model.Currency?.Trim().ToUpperInvariant() ?? "";
        model.LogoPath = organization.LogoPath;
        var logoError = await logoStorage.ValidateAsync(model.Logo, HttpContext.RequestAborted);
        if (logoError is not null)
            ModelState.AddModelError(nameof(model.Logo), logoError);
        if (!ModelState.IsValid)
        {
            ViewBag.CanEditOrganization = true;
            return View(model);
        }

        if (await db.Organizations.AnyAsync(x => x.Id != organization.Id && x.Name == model.Name))
        {
            ModelState.AddModelError(nameof(model.Name), "An organization with this name already exists.");
            ViewBag.CanEditOrganization = true;
            return View(model);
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
        db.AuditEvents.Add(Audit("OrganizationProfileUpdated", "Organization", organization.Id));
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
        TempData["Message"] = "Organization profile updated.";
        return RedirectToAction(nameof(OrganizationSettings));
    }

    [HttpGet]
    public async Task<IActionResult> MasterData()
    {
        if (OrgId is null || !Can(PermissionCodes.ManageMasterData)) return Forbid();
        await EnsureDefaultMasterValuesAsync();
        var entries = await db.OrganizationMasterValues.OrderBy(x => x.TypeCode).ThenBy(x => x.SortOrder).ThenBy(x => x.Name).ToListAsync();
        return View(new OrganizationMasterDataPageModel(entries, OrganizationMasterTypeOptions.All));
    }

    private async Task EnsureDefaultMasterValuesAsync()
    {
        var existingCodes = await db.OrganizationMasterValues
            .Select(x => new { x.TypeCode, x.Code })
            .ToListAsync();
        var existing = existingCodes.Select(x => (x.TypeCode, x.Code)).ToHashSet();
        var sortOrders = await db.OrganizationMasterValues
            .GroupBy(x => x.TypeCode)
            .Select(group => new { TypeCode = group.Key, SortOrder = group.Max(x => x.SortOrder) })
            .ToDictionaryAsync(x => x.TypeCode, x => x.SortOrder);
        var defaults = new List<OrganizationMasterValue>();
        foreach (var value in OrganizationMasterDefaults.Values)
        {
            if (existing.Contains((value.TypeCode, value.Code)))
                continue;
            sortOrders.TryGetValue(value.TypeCode, out var sortOrder);
            defaults.Add(new OrganizationMasterValue
            {
                OrganizationId = OrgId!.Value,
                TypeCode = value.TypeCode,
                Code = value.Code,
                Name = value.Name,
                SortOrder = ++sortOrder,
                CreatedBy = UserId
            });
            sortOrders[value.TypeCode] = sortOrder;
            existing.Add((value.TypeCode, value.Code));
        }

        if (defaults.Count == 0)
            return;
        db.OrganizationMasterValues.AddRange(defaults);
        await db.SaveChangesAsync();
    }

    private Task<List<OrganizationMasterValue>> GetMasterValuesAsync(string typeCode) =>
        db.OrganizationMasterValues.AsNoTracking()
            .Where(x => x.TypeCode == typeCode && x.IsActive)
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.Name)
            .ToListAsync();

    private Task<bool> IsActiveMasterValueAsync(string typeCode, string? name) =>
        !string.IsNullOrWhiteSpace(name)
            ? db.OrganizationMasterValues.AnyAsync(x => x.TypeCode == typeCode && x.Name == name && x.IsActive)
            : Task.FromResult(false);

    private async Task SetComplaintMasterValuesAsync()
    {
        ViewBag.ComplaintCategories = await GetMasterValuesAsync(OrganizationMasterTypes.ComplaintCategory);
        ViewBag.ComplaintPriorities = await GetMasterValuesAsync(OrganizationMasterTypes.ComplaintPriority);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AddMasterValue(string typeCode, string code, string name)
    {
        if (OrgId is null || !Can(PermissionCodes.ManageMasterData)) return Forbid();
        typeCode = typeCode?.Trim() ?? "";
        code = code?.Trim().ToUpperInvariant() ?? "";
        name = name?.Trim() ?? "";
        if (!OrganizationMasterTypeOptions.All.Any(option => option.Code == typeCode)
            || string.IsNullOrWhiteSpace(code) || code.Length > 60
            || string.IsNullOrWhiteSpace(name) || name.Length > 100)
            return BadRequest("Enter a supported master type, code, and name.");
        if (await db.OrganizationMasterValues.AnyAsync(x =>
                x.TypeCode == typeCode && (x.Code == code || x.Name == name)))
        {
            TempData["Message"] = "A value with this code or name already exists in that master.";
            return RedirectToAction(nameof(MasterData));
        }

        var sortOrder = await db.OrganizationMasterValues
            .Where(x => x.TypeCode == typeCode)
            .Select(x => (int?)x.SortOrder)
            .MaxAsync() ?? 0;
        var entry = new OrganizationMasterValue
        {
            OrganizationId = OrgId.Value,
            TypeCode = typeCode,
            Code = code,
            Name = name,
            SortOrder = sortOrder + 1,
            CreatedBy = UserId
        };
        db.OrganizationMasterValues.Add(entry);
        db.AuditEvents.Add(Audit("MasterValueCreated", "OrganizationMasterValue", entry.Id));
        await db.SaveChangesAsync();
        TempData["Message"] = "Master value added.";
        return RedirectToAction(nameof(MasterData));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleMasterValue(Guid id)
    {
        if (OrgId is null || !Can(PermissionCodes.ManageMasterData)) return Forbid();
        var entry = await db.OrganizationMasterValues.FirstOrDefaultAsync(x => x.Id == id && x.OrganizationId == OrgId);
        if (entry is null) return NotFound();
        if (entry.IsActive && entry.Code == "SUBMITTED"
            && entry.TypeCode is OrganizationMasterTypes.RequestStatus or OrganizationMasterTypes.ComplaintStatus)
        {
            TempData["Message"] = "Submitted must remain active as the initial workflow status.";
            return RedirectToAction(nameof(MasterData));
        }
        entry.IsActive = !entry.IsActive;
        db.AuditEvents.Add(Audit(entry.IsActive ? "MasterValueActivated" : "MasterValueDeactivated", "OrganizationMasterValue", id));
        await db.SaveChangesAsync();
        TempData["Message"] = $"{entry.Name} {(entry.IsActive ? "activated" : "deactivated")}.";
        return RedirectToAction(nameof(MasterData));
    }

    public async Task<IActionResult> Units() {
        if (OrgId is null || !Can(PermissionCodes.ManageUnits)) return Forbid();
        await EnsureDefaultMasterValuesAsync();
        ViewBag.UnitTypes = await GetMasterValuesAsync(OrganizationMasterTypes.UnitType);
        ViewBag.Currency = await db.Organizations.Where(x => x.Id == OrgId).Select(x => x.Currency).SingleAsync();
        var units = await db.HouseUnits.OrderBy(x => x.UnitNumber).ToListAsync();
        var members = await ActiveUnitMembersAsync();
        var memberIdsByUnit = await db.HouseUnitMembers
            .Where(x => x.OrganizationId == OrgId)
            .GroupBy(x => x.HouseUnitId)
            .ToDictionaryAsync(
                x => x.Key,
                x => (IReadOnlyList<string>)x.Select(member => member.UserId).ToList());
        return View(new UnitsPageModel(units, members, memberIdsByUnit));
    }

    [HttpGet]
    public async Task<IActionResult> EditUnit(Guid id)
    {
        if (OrgId is null || !Can(PermissionCodes.ManageUnits)) return Forbid();
        await EnsureDefaultMasterValuesAsync();
        var unit = await db.HouseUnits.FirstOrDefaultAsync(x => x.Id == id && x.OrganizationId == OrgId);
        if (unit is null) return NotFound();

        ViewBag.UnitTypes = await GetMasterValuesAsync(OrganizationMasterTypes.UnitType);
        return View(new EditUnitModel
        {
            Id = unit.Id,
            UnitNumber = unit.UnitNumber,
            UnitType = unit.UnitType,
            MonthlyCharge = unit.MonthlyCharge
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditUnit(EditUnitModel model)
    {
        if (OrgId is null || !Can(PermissionCodes.ManageUnits)) return Forbid();
        model.UnitNumber = model.UnitNumber?.Trim() ?? "";
        model.UnitType = model.UnitType?.Trim() ?? "";
        await EnsureDefaultMasterValuesAsync();
        ViewBag.UnitTypes = await GetMasterValuesAsync(OrganizationMasterTypes.UnitType);

        if (!ModelState.IsValid) return View(model);
        if (!await IsActiveMasterValueAsync(OrganizationMasterTypes.UnitType, model.UnitType))
        {
            ModelState.AddModelError(nameof(model.UnitType), "Select an active unit type.");
            return View(model);
        }

        var unit = await db.HouseUnits.FirstOrDefaultAsync(x => x.Id == model.Id && x.OrganizationId == OrgId);
        if (unit is null) return NotFound();
        if (await db.HouseUnits.AnyAsync(x =>
                x.OrganizationId == OrgId && x.Id != model.Id && x.UnitNumber == model.UnitNumber))
        {
            ModelState.AddModelError(nameof(model.UnitNumber), "A unit with this number already exists.");
            return View(model);
        }

        unit.UnitNumber = model.UnitNumber;
        unit.UnitType = model.UnitType;
        unit.MonthlyCharge = model.MonthlyCharge;
        unit.ModifiedOn = DateTime.UtcNow;
        db.AuditEvents.Add(Audit("UnitUpdated", "HouseUnit", unit.Id));
        await db.SaveChangesAsync();
        TempData["Message"] = "House details updated.";
        return RedirectToAction(nameof(Units));
    }

    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> AddUnit(string unitNumber, decimal monthlyCharge, List<string>? residentUserIds, string unitType) {
        if (OrgId is null || !Can(PermissionCodes.ManageUnits)) return Forbid();
        if (string.IsNullOrWhiteSpace(unitNumber) || monthlyCharge < 0 || !await IsActiveMasterValueAsync(OrganizationMasterTypes.UnitType, unitType)) return BadRequest();
        if (await db.HouseUnits.AnyAsync(x => x.OrganizationId == OrgId && x.UnitNumber == unitNumber.Trim()))
        {
            TempData["PopupMessage"] = "This unit already exists.";
            return RedirectToAction(nameof(Units));
        }
        var memberIds = (residentUserIds ?? []).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
        foreach (var memberId in memberIds)
        {
            if (!await IsActiveOrganizationMemberAsync(memberId))
            {
                TempData["Message"] = "Select only active members of this society.";
                return RedirectToAction(nameof(Units));
            }
        }
        var ownerName = await GetMemberNamesAsync(memberIds);
        var unit = new HouseUnit
        {
            OrganizationId = OrgId.Value,
            UnitNumber = unitNumber.Trim(),
            UnitType = unitType,
            OwnerName = string.IsNullOrWhiteSpace(ownerName) ? null : ownerName,
            MonthlyCharge = monthlyCharge,
            ResidentUserId = memberIds.FirstOrDefault(),
            CreatedBy = UserId
        };
        db.HouseUnits.Add(unit);
        db.HouseUnitMembers.AddRange(memberIds.Select((memberId, index) => new HouseUnitMember
        {
            OrganizationId = OrgId.Value,
            HouseUnitId = unit.Id,
            UserId = memberId,
            IsPrimary = index == 0,
            CreatedBy = UserId
        }));
        db.AuditEvents.Add(Audit("UnitCreated", "HouseUnit", unit.Id));
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Units));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> AssignUnitMembers(Guid unitId, List<string>? residentUserIds)
    {
        if (OrgId is null || !Can(PermissionCodes.ManageUnits)) return Forbid();
        var unit = await db.HouseUnits.FirstOrDefaultAsync(x => x.Id == unitId && x.OrganizationId == OrgId);
        if (unit is null) return NotFound();

        var memberIds = (residentUserIds ?? []).Where(x => !string.IsNullOrWhiteSpace(x)).Distinct().ToList();
        foreach (var memberId in memberIds)
        {
            if (!await IsActiveOrganizationMemberAsync(memberId))
            {
                TempData["Message"] = "Select only active members of this society.";
                return RedirectToAction(nameof(Units));
            }
        }

        var existing = await db.HouseUnitMembers
            .Where(x => x.OrganizationId == OrgId && x.HouseUnitId == unitId)
            .ToListAsync();
        db.HouseUnitMembers.RemoveRange(existing);
        db.HouseUnitMembers.AddRange(memberIds.Select((memberId, index) => new HouseUnitMember
        {
            OrganizationId = OrgId.Value,
            HouseUnitId = unit.Id,
            UserId = memberId,
            IsPrimary = index == 0,
            CreatedBy = UserId
        }));
        unit.ResidentUserId = memberIds.FirstOrDefault();
        unit.OwnerName = await GetMemberNamesAsync(memberIds);
        unit.ModifiedOn = DateTime.UtcNow;
        db.AuditEvents.Add(Audit(memberIds.Count == 0 ? "UnitMembersUnlinked" : "UnitMembersAssigned", "HouseUnit", unit.Id));
        await db.SaveChangesAsync();
        TempData["Message"] = memberIds.Count == 0 ? "All members were unlinked from the unit." : "House members updated.";
        return RedirectToAction(nameof(Units));
    }

    private Task<bool> IsActiveOrganizationMemberAsync(string userId) =>
        db.OrganizationMemberships.AnyAsync(x =>
            x.OrganizationId == OrgId && x.UserId == userId && x.IsActive);

    private async Task<string> GetMemberNamesAsync(IReadOnlyCollection<string> memberIds)
    {
        if (memberIds.Count == 0) return "";
        var usersById = await users.Users
            .AsNoTracking()
            .Where(x => memberIds.Contains(x.Id))
            .ToDictionaryAsync(x => x.Id);
        var names = memberIds
            .Select(id => usersById.TryGetValue(id, out var member)
                ? $"{member.FirstName} {member.LastName}".Trim()
                : "")
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Distinct();
        return string.Join(", ", names);
    }

    private async Task<List<UnitMemberOption>> ActiveUnitMembersAsync()
    {
        var activeMemberIds = await db.OrganizationMemberships
            .Where(x => x.OrganizationId == OrgId && x.IsActive)
            .Select(x => x.UserId)
            .Distinct()
            .ToListAsync();
        var memberUsers = await users.Users
            .AsNoTracking()
            .Where(x => activeMemberIds.Contains(x.Id))
            .OrderBy(x => x.FirstName)
            .ThenBy(x => x.LastName)
            .ToListAsync();
        return memberUsers
            .Select(x => new UnitMemberOption(
                x.Id,
                $"{x.FirstName} {x.LastName}".Trim(),
                x.Email ?? ""))
            .ToList();
    }

    public async Task<IActionResult> Requests() {
        if (OrgId is null) return Forbid();
        await EnsureDefaultMasterValuesAsync();
        ViewBag.RequestStatuses = await GetMasterValuesAsync(OrganizationMasterTypes.RequestStatus);
        return View(await db.Requests.Where(x => x.OrganizationId == OrgId
            && (Can(PermissionCodes.ViewAllRequests) || Can(PermissionCodes.ReviewRequests) || x.SubmitterId == UserId))
            .OrderByDescending(x => x.CreatedOn).ToListAsync());
    }
    [HttpGet] public async Task<IActionResult> NewRequest() {
        if (OrgId is null) return Forbid();
        await EnsureDefaultMasterValuesAsync();
        ViewBag.RequestCategories = await GetMasterValuesAsync(OrganizationMasterTypes.RequestCategory);
        return View(new RequestRecord());
    }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> NewRequest(RequestRecord model) {
        if (OrgId is null) return Forbid();
        await EnsureDefaultMasterValuesAsync();
        if (!await IsActiveMasterValueAsync(OrganizationMasterTypes.RequestCategory, model.Category))
            ModelState.AddModelError(nameof(model.Category), "Select an active request category.");
        if (!ModelState.IsValid) { ViewBag.RequestCategories = await GetMasterValuesAsync(OrganizationMasterTypes.RequestCategory); return View(model); }
        model.OrganizationId = OrgId.Value; model.SubmitterId = UserId; model.CreatedBy = UserId; model.Number = "REQ-" + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
        db.Requests.Add(model); db.AuditEvents.Add(Audit("RequestSubmitted", "Request", model.Id)); await db.SaveChangesAsync(); return RedirectToAction(nameof(Requests));
    }

    public async Task<IActionResult> Complaints() => OrgId is null ? Forbid() : View(await db.Complaints.Where(x => x.OrganizationId == OrgId && (Can(PermissionCodes.ViewAllComplaints) || x.SubmitterId == UserId)).OrderByDescending(x => x.CreatedOn).ToListAsync());
    [HttpGet] public async Task<IActionResult> NewComplaint() {
        if (OrgId is null) return Forbid();
        await EnsureDefaultMasterValuesAsync();
        await SetComplaintMasterValuesAsync();
        return View(new ComplaintRecord());
    }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> NewComplaint(ComplaintRecord model) {
        if (OrgId is null) return Forbid();
        await EnsureDefaultMasterValuesAsync();
        if (!await IsActiveMasterValueAsync(OrganizationMasterTypes.ComplaintCategory, model.Category))
            ModelState.AddModelError(nameof(model.Category), "Select an active complaint category.");
        if (!await IsActiveMasterValueAsync(OrganizationMasterTypes.ComplaintPriority, model.Priority))
            ModelState.AddModelError(nameof(model.Priority), "Select an active priority.");
        if (!ModelState.IsValid) { await SetComplaintMasterValuesAsync(); return View(model); }
        model.OrganizationId = OrgId.Value; model.SubmitterId = UserId; model.CreatedBy = UserId; model.Number = "CMP-" + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
        db.Complaints.Add(model); db.AuditEvents.Add(Audit("ComplaintSubmitted", "Complaint", model.Id)); await db.SaveChangesAsync(); return RedirectToAction(nameof(Complaints));
    }

    public async Task<IActionResult> Suggestions() => OrgId is null ? Forbid() : View(await db.Suggestions.Where(x => x.OrganizationId == OrgId && (Can(PermissionCodes.ViewAllSuggestions) || x.SubmitterId == UserId)).OrderByDescending(x => x.CreatedOn).ToListAsync());
    [HttpGet] public IActionResult NewSuggestion() => OrgId is null ? Forbid() : View(new SuggestionRecord());
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> NewSuggestion(SuggestionRecord model) {
        if (OrgId is null) return Forbid();
        if (!ModelState.IsValid) return View(model);
        model.OrganizationId = OrgId.Value; model.SubmitterId = UserId; model.CreatedBy = UserId; model.Number = "SUG-" + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff");
        db.Suggestions.Add(model); db.AuditEvents.Add(Audit("SuggestionSubmitted", "Suggestion", model.Id)); await db.SaveChangesAsync(); return RedirectToAction(nameof(Suggestions));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DecideRequest(Guid id, string status, string? remarks) {
        if (OrgId is null || !Can(PermissionCodes.ReviewRequests)) return Forbid();
        if (!await IsActiveMasterValueAsync(OrganizationMasterTypes.RequestStatus, status)) return BadRequest("Select an active request status.");
        var item = await db.Requests.FirstOrDefaultAsync(x => x.Id == id && x.OrganizationId == OrgId); if (item is null) return NotFound();
        item.Status = status; item.DecisionRemarks = remarks; item.ModifiedOn = DateTime.UtcNow;
        db.AuditEvents.Add(Audit("Request" + status.Replace(" ", ""), "Request", id)); await db.SaveChangesAsync(); return RedirectToAction(nameof(Requests));
    }

    public async Task<IActionResult> Meetings() => OrgId is null ? Forbid() : View(await db.Meetings.Where(x => x.OrganizationId == OrgId && (x.IsPublished || Can(PermissionCodes.ManageMeetings))).OrderBy(x => x.StartsOn).ToListAsync());
    [HttpGet] public IActionResult NewMeeting() => OrgId is null || !Can(PermissionCodes.ManageMeetings) ? Forbid() : View(new Meeting { StartsOn = DateTime.Today.AddDays(7) });
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> NewMeeting(Meeting model) {
        if (OrgId is null || !Can(PermissionCodes.ManageMeetings)) return Forbid();
        if (!ModelState.IsValid) return View(model);
        model.OrganizationId = OrgId.Value; model.CreatedBy = UserId; db.Meetings.Add(model); db.AuditEvents.Add(Audit("MeetingCreated", "Meeting", model.Id)); await db.SaveChangesAsync(); return RedirectToAction(nameof(Meetings));
    }

    public async Task<IActionResult> Departments() => OrgId is null ? Forbid() : View(await db.Departments.Where(x => x.OrganizationId == OrgId).OrderBy(x => x.Name).ToListAsync());
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> AddDepartment(string name, string? description) {
        if (OrgId is null || !Can(PermissionCodes.ManageDepartments)) return Forbid();
        if (string.IsNullOrWhiteSpace(name)) return BadRequest("Department name is required.");
        var department = new Department { OrganizationId = OrgId.Value, Name = name.Trim(), Description = description, CreatedBy = UserId }; db.Departments.Add(department); db.AuditEvents.Add(Audit("DepartmentCreated", "Department", department.Id)); await db.SaveChangesAsync(); return RedirectToAction(nameof(Departments));
    }
    [HttpGet]
    public async Task<IActionResult> EditDepartment(Guid id)
    {
        if (OrgId is null || !Can(PermissionCodes.ManageDepartments)) return Forbid();
        var department = await db.Departments.FirstOrDefaultAsync(x => x.Id == id && x.OrganizationId == OrgId);
        if (department is null) return NotFound();
        return View(new EditDepartmentModel
        {
            Id = department.Id,
            Name = department.Name,
            Description = department.Description
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> EditDepartment(EditDepartmentModel model)
    {
        if (OrgId is null || !Can(PermissionCodes.ManageDepartments)) return Forbid();
        model.Name = model.Name?.Trim() ?? "";
        model.Description = string.IsNullOrWhiteSpace(model.Description) ? null : model.Description.Trim();
        if (!ModelState.IsValid) return View(model);

        var department = await db.Departments.FirstOrDefaultAsync(x => x.Id == model.Id && x.OrganizationId == OrgId);
        if (department is null) return NotFound();
        department.Name = model.Name;
        department.Description = model.Description;
        department.ModifiedOn = DateTime.UtcNow;
        db.AuditEvents.Add(Audit("DepartmentUpdated", "Department", department.Id));
        await db.SaveChangesAsync();
        TempData["Message"] = "Department updated.";
        return RedirectToAction(nameof(Departments));
    }

    public async Task<IActionResult> Work() => OrgId is null ? Forbid() : View(await db.WorkItems.Where(x => x.OrganizationId == OrgId && (Can(PermissionCodes.ManageWork) || x.AssignedTo == UserId)).OrderBy(x => x.DueOn).ToListAsync());
    [HttpGet] public async Task<IActionResult> NewWork() {
        if (OrgId is null || !Can(PermissionCodes.ManageWork)) return Forbid();
        await EnsureDefaultMasterValuesAsync();
        ViewBag.WorkStatuses = await GetMasterValuesAsync(OrganizationMasterTypes.WorkStatus);
        return View(new WorkItem { DueOn = DateTime.Today.AddDays(7) });
    }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> NewWork(WorkItem model) {
        if (OrgId is null || !Can(PermissionCodes.ManageWork)) return Forbid();
        await EnsureDefaultMasterValuesAsync();
        if (!await IsActiveMasterValueAsync(OrganizationMasterTypes.WorkStatus, model.Status))
            ModelState.AddModelError(nameof(model.Status), "Select an active work status.");
        if (!ModelState.IsValid) { ViewBag.WorkStatuses = await GetMasterValuesAsync(OrganizationMasterTypes.WorkStatus); return View(model); }
        model.OrganizationId = OrgId.Value; model.CreatedBy = UserId; db.WorkItems.Add(model); db.AuditEvents.Add(Audit("WorkItemCreated", "WorkItem", model.Id)); await db.SaveChangesAsync(); return RedirectToAction(nameof(Work));
    }

    public async Task<IActionResult> Ledger() {
        if (OrgId is null || !Can(PermissionCodes.ManageLedger)) return Forbid();
        ViewBag.Currency = await db.Organizations.Where(x => x.Id == OrgId).Select(x => x.Currency).SingleAsync();
        return View(await db.PettyCashEntries.OrderByDescending(x => x.TransactionDate).Take(100).ToListAsync());
    }
    [HttpGet] public async Task<IActionResult> NewEntry() {
        if (OrgId is null || !Can(PermissionCodes.ManageLedger)) return Forbid();
        ViewBag.Currency = await db.Organizations.Where(x => x.Id == OrgId).Select(x => x.Currency).SingleAsync();
        return View(new PettyCashEntry());
    }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> NewEntry(PettyCashEntry model) {
        if (OrgId is null || !Can(PermissionCodes.ManageLedger)) return Forbid();
        if (model.Amount <= 0 || model.Type is not ("Credit" or "Debit")) ModelState.AddModelError(nameof(model.Amount), "Enter a positive amount and transaction type.");
        if (!ModelState.IsValid) {
            ViewBag.Currency = await db.Organizations.Where(x => x.Id == OrgId).Select(x => x.Currency).SingleAsync();
            return View(model);
        }
        model.OrganizationId = OrgId.Value; model.CreatedBy = UserId; db.PettyCashEntries.Add(model); db.AuditEvents.Add(Audit("PettyCashPosted", "PettyCashEntry", model.Id)); await db.SaveChangesAsync(); return RedirectToAction(nameof(Ledger));
    }

    public async Task<IActionResult> Maintenance() {
        if (OrgId is null) return Forbid();
        ViewBag.Currency = await db.Organizations.Where(x => x.Id == OrgId).Select(x => x.Currency).SingleAsync();
        return View(await db.MaintenanceBills.Where(x => x.OrganizationId == OrgId && (Can(PermissionCodes.ManageMaintenance) || db.HouseUnitMembers.Any(m => m.HouseUnitId == x.HouseUnitId && m.UserId == UserId))).OrderByDescending(x => x.BillingYear).ThenByDescending(x => x.BillingMonth).Take(200).ToListAsync());
    }
    [HttpGet] public async Task<IActionResult> NewBill() {
        if (OrgId is null || !Can(PermissionCodes.CreateMaintenanceBills)) return Forbid();
        var organization = await db.Organizations.SingleAsync(x => x.Id == OrgId);
        var today = DateTime.Today;
        var dueDay = Math.Min(organization.MaintenanceDueDay, DateTime.DaysInMonth(today.Year, today.Month));
        ViewBag.DefaultDueDate = new DateTime(today.Year, today.Month, dueDay).ToString("yyyy-MM-dd");
        ViewBag.Currency = organization.Currency;
        return View(await db.HouseUnits.OrderBy(x => x.UnitNumber).ToListAsync());
    }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> NewBill(Guid houseUnitId, int year, int month, decimal principal, DateTime dueOn) {
        if (OrgId is null || !Can(PermissionCodes.CreateMaintenanceBills)) return Forbid();
        if (month is < 1 or > 12 || principal <= 0) return BadRequest();
        if (!await db.HouseUnits.AnyAsync(x => x.Id == houseUnitId && x.OrganizationId == OrgId)) return NotFound();
        if (await db.MaintenanceBills.AnyAsync(x => x.OrganizationId == OrgId && x.HouseUnitId == houseUnitId && x.BillingYear == year && x.BillingMonth == month)) return Conflict("A bill already exists for this unit and period.");
        var bill = new MaintenanceBill { OrganizationId = OrgId.Value, HouseUnitId = houseUnitId, BillingYear = year, BillingMonth = month, Principal = principal, DueOn = dueOn, CreatedBy = UserId };
        db.MaintenanceBills.Add(bill); db.AuditEvents.Add(Audit("MaintenanceBillCreated", "MaintenanceBill", bill.Id)); await db.SaveChangesAsync(); return RedirectToAction(nameof(Maintenance));
    }
    [HttpGet] public async Task<IActionResult> Pay(Guid id) {
        if (OrgId is null) return Forbid();
        var bill = await db.MaintenanceBills.FirstOrDefaultAsync(x => x.Id == id && x.OrganizationId == OrgId && (Can(PermissionCodes.ManageMaintenance) || db.HouseUnitMembers.Any(m => m.HouseUnitId == x.HouseUnitId && m.UserId == UserId)));
        if (bill is null) return NotFound();
        ViewBag.Bill = bill;
        ViewBag.Currency = await db.Organizations.Where(x => x.Id == OrgId).Select(x => x.Currency).SingleAsync();
        return View(new MaintenancePayment { MaintenanceBillId = id, Amount = bill.Principal + bill.Penalty - bill.PaidAmount });
    }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Pay(MaintenancePayment model) {
        if (OrgId is null) return Forbid();
        var bill = await db.MaintenanceBills.FirstOrDefaultAsync(x => x.Id == model.MaintenanceBillId && x.OrganizationId == OrgId && (Can(PermissionCodes.ManageMaintenance) || db.HouseUnitMembers.Any(m => m.HouseUnitId == x.HouseUnitId && m.UserId == UserId)));
        if (bill is null) return NotFound();
        if (model.Amount <= 0) ModelState.AddModelError(nameof(model.Amount), "Enter an amount greater than zero.");
        if (!ModelState.IsValid) {
            ViewBag.Bill = bill;
            ViewBag.Currency = await db.Organizations.Where(x => x.Id == OrgId).Select(x => x.Currency).SingleAsync();
            return View(model);
        }
        model.OrganizationId = OrgId.Value; model.CreatedBy = UserId; model.Status = "Submitted"; db.MaintenancePayments.Add(model); db.AuditEvents.Add(Audit("MaintenancePaymentSubmitted", "MaintenancePayment", model.Id)); await db.SaveChangesAsync(); return RedirectToAction(nameof(Payments));
    }
    public async Task<IActionResult> Payments() {
        if (OrgId is null) return Forbid();
        ViewBag.Currency = await db.Organizations.Where(x => x.Id == OrgId).Select(x => x.Currency).SingleAsync();
        return View(await db.MaintenancePayments.Where(x => x.OrganizationId == OrgId
            && (Can(PermissionCodes.ManageMaintenance) || Can(PermissionCodes.ReviewMaintenancePayments)
                || db.MaintenanceBills.Any(b => b.Id == x.MaintenanceBillId
                    && db.HouseUnitMembers.Any(m => m.HouseUnitId == b.HouseUnitId && m.UserId == UserId))))
            .OrderByDescending(x => x.CreatedOn).ToListAsync());
    }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> VerifyPayment(Guid id, bool confirm) {
        if (OrgId is null || !Can(PermissionCodes.ReviewMaintenancePayments)) return Forbid();
        var payment = await db.MaintenancePayments.FirstOrDefaultAsync(x => x.Id == id && x.OrganizationId == OrgId && x.Status == "Submitted"); if (payment is null) return NotFound();
        var bill = await db.MaintenanceBills.FirstOrDefaultAsync(x => x.Id == payment.MaintenanceBillId && x.OrganizationId == OrgId); if (bill is null) return NotFound();
        if (confirm) { payment.Status = "Confirmed"; payment.ReceiptNumber = "RCT-" + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff"); bill.PaidAmount += payment.Amount; bill.Status = bill.PaidAmount >= bill.Principal + bill.Penalty ? "Paid" : "Partially Paid"; }
        else payment.Status = "Rejected";
        db.AuditEvents.Add(Audit(confirm ? "MaintenancePaymentConfirmed" : "MaintenancePaymentRejected", "MaintenancePayment", id)); await db.SaveChangesAsync(); return RedirectToAction(nameof(Payments));
    }

    private AuditEvent Audit(string action, string type, Guid id) => new() { OrganizationId = OrgId!.Value, CreatedBy = UserId, Action = action, RecordType = type, RecordId = id };
}

public sealed record UnitMemberOption(string UserId, string Name, string Email);
public sealed record UnitsPageModel(
    IReadOnlyList<HouseUnit> Units,
    IReadOnlyList<UnitMemberOption> Members,
    IReadOnlyDictionary<Guid, IReadOnlyList<string>> MemberIdsByUnit);

public sealed record MemberRow(
    string UserId,
    string Name,
    string Email,
    IReadOnlyList<Guid> RoleMasterIds,
    IReadOnlyList<string> RoleNames,
    bool IsActive,
    IReadOnlyList<MemberHouseUnit> Houses);

public sealed record MemberHouseUnit(
    string UserId,
    string UnitNumber,
    string UnitType,
    string? OwnerName,
    decimal MonthlyCharge,
    bool IsPrimary);

public sealed record MembersPageModel(
    IReadOnlyList<MemberRow> Members,
    IReadOnlyList<RoleMaster> Roles,
    string? Search,
    Guid? RoleMasterId,
    bool? IsActive,
    int TotalCount)
{
    public bool IsFiltered =>
        !string.IsNullOrWhiteSpace(Search) || RoleMasterId.HasValue || IsActive.HasValue;
}

public sealed class CreateMemberPageModel
{
    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(100), System.ComponentModel.DataAnnotations.Display(Name = "First name")]
    public string FirstName { get; set; } = "";

    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(100), System.ComponentModel.DataAnnotations.Display(Name = "Last name")]
    public string LastName { get; set; } = "";

    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.EmailAddress, System.ComponentModel.DataAnnotations.StringLength(256), System.ComponentModel.DataAnnotations.Display(Name = "Email")]
    public string Email { get; set; } = "";

    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.Phone, System.ComponentModel.DataAnnotations.StringLength(30), System.ComponentModel.DataAnnotations.Display(Name = "Mobile number")]
    public string Mobile { get; set; } = "";

    public List<Guid> RoleMasterIds { get; set; } = [];

    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.DataType(System.ComponentModel.DataAnnotations.DataType.Password), System.ComponentModel.DataAnnotations.StringLength(100, MinimumLength = 6), System.ComponentModel.DataAnnotations.Display(Name = "Password")]
    public string Password { get; set; } = "";

    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.DataType(System.ComponentModel.DataAnnotations.DataType.Password), System.ComponentModel.DataAnnotations.Compare(nameof(Password)), System.ComponentModel.DataAnnotations.Display(Name = "Confirm password")]
    public string ConfirmPassword { get; set; } = "";

    public IReadOnlyList<RoleMaster> Roles { get; set; } = [];
}

public sealed class EditMemberModel
{
    [System.ComponentModel.DataAnnotations.Required]
    public string UserId { get; set; } = "";

    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(100), System.ComponentModel.DataAnnotations.Display(Name = "First name")]
    public string FirstName { get; set; } = "";

    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(100), System.ComponentModel.DataAnnotations.Display(Name = "Last name")]
    public string LastName { get; set; } = "";

    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.Phone, System.ComponentModel.DataAnnotations.StringLength(30), System.ComponentModel.DataAnnotations.Display(Name = "Mobile number")]
    public string Mobile { get; set; } = "";
}

public sealed class EditUnitModel
{
    public Guid Id { get; set; }

    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(30), System.ComponentModel.DataAnnotations.Display(Name = "Unit / flat number")]
    public string UnitNumber { get; set; } = "";

    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(60)]
    public string UnitType { get; set; } = "";

    [System.ComponentModel.DataAnnotations.Range(typeof(decimal), "0", "9999999999999999")]
    [System.ComponentModel.DataAnnotations.Display(Name = "Monthly maintenance charge")]
    public decimal MonthlyCharge { get; set; }
}

public sealed class EditDepartmentModel
{
    public Guid Id { get; set; }

    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(100)]
    public string Name { get; set; } = "";

    [System.ComponentModel.DataAnnotations.StringLength(500)]
    public string? Description { get; set; }
}

public sealed class CreateOrganizationRoleModel
{
    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.RegularExpression("^[A-Za-z][A-Za-z0-9_-]{1,39}$")]
    [System.ComponentModel.DataAnnotations.Display(Name = "Role code")]
    public string Code { get; set; } = "";

    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(80)]
    [System.ComponentModel.DataAnnotations.Display(Name = "Role name")]
    public string Name { get; set; } = "";
}

public sealed record RolePermissionItemModel(string Code, string Name, bool IsGranted);
public sealed record RolePermissionRoleModel(
    Guid Id,
    string Code,
    string Name,
    bool IsSystem,
    bool IsActive,
    IReadOnlyList<RolePermissionItemModel> Permissions);

public sealed class RolesAndPermissionsPageModel
{
    public IReadOnlyList<RolePermissionRoleModel> Roles { get; init; } = [];
    public IReadOnlyList<PermissionMaster> Permissions { get; init; } = [];
    public CreateOrganizationRoleModel NewRole { get; init; } = new();
}

public sealed class OrganizationProfileModel
{
    public OrganizationProfileModel() { }

    public OrganizationProfileModel(Organization organization)
    {
        Name = organization.Name;
        Type = organization.Type;
        Address = organization.Address;
        Phone = organization.Phone;
        Currency = organization.Currency;
        MaintenanceDueDay = organization.MaintenanceDueDay;
        LogoPath = organization.LogoPath;
    }

    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(160)]
    public string Name { get; set; } = "";

    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(60)]
    public string Type { get; set; } = "";

    [System.ComponentModel.DataAnnotations.StringLength(400)]
    public string? Address { get; set; }

    [System.ComponentModel.DataAnnotations.StringLength(30)]
    public string? Phone { get; set; }

    [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.StringLength(10)]
    public string Currency { get; set; } = "INR";

    [System.ComponentModel.DataAnnotations.Range(1, 28)]
    [System.ComponentModel.DataAnnotations.Display(Name = "Maintenance due day of month")]
    public int MaintenanceDueDay { get; set; } = 10;

    [System.ComponentModel.DataAnnotations.Display(Name = "Organization logo")]
    public IFormFile? Logo { get; set; }

    public string? LogoPath { get; set; }
}

public sealed record OrganizationMasterTypeOption(string Code, string Name);

public static class OrganizationMasterTypeOptions
{
    public static readonly OrganizationMasterTypeOption[] All =
    [
        new(OrganizationMasterTypes.RequestCategory, "Request category"),
        new(OrganizationMasterTypes.RequestStatus, "Request status"),
        new(OrganizationMasterTypes.ComplaintCategory, "Complaint category"),
        new(OrganizationMasterTypes.ComplaintPriority, "Complaint priority"),
        new(OrganizationMasterTypes.ComplaintStatus, "Complaint status"),
        new(OrganizationMasterTypes.WorkStatus, "Work status"),
        new(OrganizationMasterTypes.UnitType, "Unit type")
    ];
}

public sealed record OrganizationMasterDataPageModel(
    IReadOnlyList<OrganizationMasterValue> Entries,
    IReadOnlyList<OrganizationMasterTypeOption> Types);
