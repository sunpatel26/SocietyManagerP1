using System.Security.Claims;

namespace SocietyManager.Services;

public sealed class TenantContext(IHttpContextAccessor accessor)
{
    public Guid? OrganizationId => Guid.TryParse(accessor.HttpContext?.User.FindFirstValue("organization_id"), out var id) ? id : null;
    public string UserId => accessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "";
    public string Role => accessor.HttpContext?.User.FindAll("organization_role").Select(x => x.Value).FirstOrDefault(x => x != "Resident") ?? "Householder";
    public bool HasRole(string role) => accessor.HttpContext?.User.FindAll("organization_role").Any(x => x.Value == role) == true;
    public bool HasPermission(string permission) => accessor.HttpContext?.User.FindAll("organization_permission").Any(x => x.Value == permission) == true;
}
