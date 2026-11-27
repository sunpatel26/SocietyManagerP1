using System.ComponentModel.DataAnnotations;

namespace SocietyManager.Models;

public sealed class Organization
{
    public Guid Id { get; set; } = Guid.NewGuid();
    [Required, StringLength(160)] public string Name { get; set; } = "";
    [StringLength(60)] public string Type { get; set; } = "Housing Society";
    [StringLength(400)] public string Address { get; set; } = "";
    [StringLength(30)] public string Phone { get; set; } = "";
    [StringLength(10)] public string Currency { get; set; } = "INR";
    public int MaintenanceDueDay { get; set; } = 10;
    [StringLength(300)] public string? LogoPath { get; set; }
    [StringLength(450)] public string? BuilderUserId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
}

public interface IOrganizationRecord
{
    Guid Id { get; set; }
    Guid OrganizationId { get; set; }
    DateTime CreatedOn { get; set; }
    string CreatedBy { get; set; }
}

public abstract class OrganizationRecord : IOrganizationRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OrganizationId { get; set; }
    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    [StringLength(450)] public string CreatedBy { get; set; } = "";
    public DateTime? ModifiedOn { get; set; }
}

public static class OrganizationRoleCodes
{
    public const string OrgAdmin = "OrgAdmin";
    public const string President = "President";
    public const string VicePresident = "VicePresident";
    public const string Treasurer = "Treasurer";
    public const string Secretary = "Secretary";
    public const string CommitteeMember = "CommitteeMember";
    public const string Resident = "Resident";
    public const string Householder = Resident;
}

public static class PlatformRoleCodes
{
    public const string SuperDeveloper = "PlatformSuperDeveloper";
    public const string Builder = "PlatformBuilder";
}

public sealed class RoleMaster
{
    public Guid Id { get; set; }
    public Guid? OrganizationId { get; set; }
    [Required, StringLength(40)] public string Code { get; set; } = "";
    [Required, StringLength(80)] public string Name { get; set; } = "";
    public bool IsActive { get; set; } = true;
}

public static class PermissionCodes
{
    public const string ManageMembers = "members.manage";
    public const string ManageUnits = "units.manage";
    public const string ManageDepartments = "departments.manage";
    public const string ManageWork = "work.manage";
    public const string ReviewRequests = "requests.review";
    public const string ViewAllRequests = "requests.view-all";
    public const string ViewAllComplaints = "complaints.view-all";
    public const string ViewAllSuggestions = "suggestions.view-all";
    public const string ManageMeetings = "meetings.manage";
    public const string ManageLedger = "ledger.manage";
    public const string ManageMaintenance = "maintenance.manage";
    public const string CreateMaintenanceBills = "maintenance.bills.create";
    public const string ReviewMaintenancePayments = "maintenance.payments.review";
    public const string ManageOrganizationSettings = "organization.settings.manage";
    public const string ManageRolesAndPermissions = "roles.permissions.manage";
    public const string ManageMasterData = "master-data.manage";
}

public sealed class PermissionMaster
{
    [Key, StringLength(60)]
    public string Code { get; set; } = "";

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [StringLength(300)]
    public string Description { get; set; } = "";
}

public sealed class OrganizationRolePermission : OrganizationRecord
{
    public Guid RoleMasterId { get; set; }
    public RoleMaster RoleMaster { get; set; } = null!;

    [Required, StringLength(60)]
    public string PermissionCode { get; set; } = "";

    public PermissionMaster Permission { get; set; } = null!;
    public bool IsGranted { get; set; }
}

public sealed class OrganizationMasterValue : OrganizationRecord
{
    [Required, StringLength(40)]
    public string TypeCode { get; set; } = "";

    [Required, StringLength(60)]
    public string Code { get; set; } = "";

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public static class OrganizationMasterTypes
{
    public const string RequestCategory = "request-category";
    public const string RequestStatus = "request-status";
    public const string ComplaintCategory = "complaint-category";
    public const string ComplaintPriority = "complaint-priority";
    public const string ComplaintStatus = "complaint-status";
    public const string WorkStatus = "work-status";
    public const string UnitType = "unit-type";
}

public static class OrganizationMasterDefaults
{
    public static readonly (string TypeCode, string Code, string Name)[] Values =
    [
        (OrganizationMasterTypes.RequestCategory, "GENERAL", "General"),
        (OrganizationMasterTypes.RequestCategory, "MAINTENANCE", "Maintenance"),
        (OrganizationMasterTypes.RequestCategory, "FACILITY", "Facility"),
        (OrganizationMasterTypes.RequestCategory, "SAFETY", "Safety"),
        (OrganizationMasterTypes.RequestStatus, "SUBMITTED", "Submitted"),
        (OrganizationMasterTypes.RequestStatus, "APPROVED", "Approved"),
        (OrganizationMasterTypes.RequestStatus, "REJECTED", "Rejected"),
        (OrganizationMasterTypes.RequestStatus, "RETURNED", "Returned for Information"),
        (OrganizationMasterTypes.RequestStatus, "CLOSED", "Closed"),
        (OrganizationMasterTypes.ComplaintCategory, "MAINTENANCE", "Maintenance"),
        (OrganizationMasterTypes.ComplaintCategory, "SAFETY", "Safety"),
        (OrganizationMasterTypes.ComplaintCategory, "NOISE", "Noise"),
        (OrganizationMasterTypes.ComplaintCategory, "CLEANING", "Cleaning"),
        (OrganizationMasterTypes.ComplaintCategory, "OTHER", "Other"),
        (OrganizationMasterTypes.ComplaintPriority, "NORMAL", "Normal"),
        (OrganizationMasterTypes.ComplaintPriority, "HIGH", "High"),
        (OrganizationMasterTypes.ComplaintPriority, "URGENT", "Urgent"),
        (OrganizationMasterTypes.ComplaintStatus, "SUBMITTED", "Submitted"),
        (OrganizationMasterTypes.ComplaintStatus, "IN_PROGRESS", "In Progress"),
        (OrganizationMasterTypes.ComplaintStatus, "RESOLVED", "Resolved"),
        (OrganizationMasterTypes.ComplaintStatus, "CLOSED", "Closed"),
        (OrganizationMasterTypes.WorkStatus, "OPEN", "Open"),
        (OrganizationMasterTypes.WorkStatus, "IN_PROGRESS", "In Progress"),
        (OrganizationMasterTypes.WorkStatus, "COMPLETED", "Completed"),
        (OrganizationMasterTypes.UnitType, "FLAT", "Flat"),
        (OrganizationMasterTypes.UnitType, "APARTMENT", "Apartment"),
        (OrganizationMasterTypes.UnitType, "SHOP", "Shop"),
        (OrganizationMasterTypes.UnitType, "PARKING", "Parking")
    ];
}

public static class RoleMasterDefaults
{
    public static readonly RoleMaster[] Roles =
    [
        new() { Id = Guid.Parse("da88bbf0-4777-4e81-9a65-1c8634bb4071"), Code = OrganizationRoleCodes.OrgAdmin, Name = "Organization Admin" },
        new() { Id = Guid.Parse("b2d26df0-05cb-4da9-b7f2-4aa3b492d4a0"), Code = OrganizationRoleCodes.President, Name = "President" },
        new() { Id = Guid.Parse("c34d1c9a-5747-46e6-9d6d-19b0f5741901"), Code = OrganizationRoleCodes.VicePresident, Name = "Vice President" },
        new() { Id = Guid.Parse("70253f86-5fb7-43ce-b176-50c5d12d53a4"), Code = OrganizationRoleCodes.Treasurer, Name = "Treasurer" },
        new() { Id = Guid.Parse("b811b5fd-df5b-4d18-8800-cc4ea162cb5c"), Code = OrganizationRoleCodes.Secretary, Name = "Secretary" },
        new() { Id = Guid.Parse("5cbf41e5-eeba-4a2d-bbfd-5fb6a3b8c81d"), Code = OrganizationRoleCodes.CommitteeMember, Name = "Committee Member" },
        new() { Id = Guid.Parse("201e5e6f-f11c-4095-8ac3-ae906c70e99c"), Code = OrganizationRoleCodes.Resident, Name = "Householder" }
    ];
}

public static class PermissionMasterDefaults
{
    public static readonly PermissionMaster[] Permissions =
    [
        new() { Code = PermissionCodes.ManageMembers, Name = "Manage members", Description = "Create, assign, and deactivate organization members." },
        new() { Code = PermissionCodes.ManageUnits, Name = "Manage homes and units", Description = "Create and manage organization units." },
        new() { Code = PermissionCodes.ManageDepartments, Name = "Manage departments", Description = "Create and manage organization departments." },
        new() { Code = PermissionCodes.ManageWork, Name = "Manage work", Description = "Create and manage organization work items." },
        new() { Code = PermissionCodes.ReviewRequests, Name = "Review requests", Description = "Approve or reject organization requests." },
        new() { Code = PermissionCodes.ViewAllRequests, Name = "View all requests", Description = "View requests submitted by any member." },
        new() { Code = PermissionCodes.ViewAllComplaints, Name = "View all complaints", Description = "View complaints submitted by any member." },
        new() { Code = PermissionCodes.ViewAllSuggestions, Name = "View all suggestions", Description = "View suggestions submitted by any member." },
        new() { Code = PermissionCodes.ManageMeetings, Name = "Manage meetings", Description = "Create, edit, and publish meetings." },
        new() { Code = PermissionCodes.ManageLedger, Name = "Manage petty cash", Description = "Post and review petty cash entries." },
        new() { Code = PermissionCodes.ManageMaintenance, Name = "Manage maintenance", Description = "Create maintenance bills and review payments." },
        new() { Code = PermissionCodes.CreateMaintenanceBills, Name = "Create maintenance bills", Description = "Create billing periods and maintenance bills." },
        new() { Code = PermissionCodes.ReviewMaintenancePayments, Name = "Review maintenance payments", Description = "Confirm or reject maintenance payments." },
        new() { Code = PermissionCodes.ManageOrganizationSettings, Name = "Manage organization profile", Description = "Edit organization profile and billing settings." },
        new() { Code = PermissionCodes.ManageRolesAndPermissions, Name = "Manage roles and permissions", Description = "Create organization roles and configure their permissions." },
        new() { Code = PermissionCodes.ManageMasterData, Name = "Manage master data", Description = "Configure organization-specific categories, statuses, and unit types." }
    ];
}

public static class PermissionDefaults
{
    private static readonly string[] OrganizationAdminPermissions =
    [
        PermissionCodes.ManageMembers,
        PermissionCodes.ManageUnits,
        PermissionCodes.ManageDepartments,
        PermissionCodes.ManageWork,
        PermissionCodes.ReviewRequests,
        PermissionCodes.ViewAllRequests,
        PermissionCodes.ViewAllComplaints,
        PermissionCodes.ViewAllSuggestions,
        PermissionCodes.ManageMeetings,
        PermissionCodes.ManageLedger,
        PermissionCodes.ManageMaintenance,
        PermissionCodes.CreateMaintenanceBills,
        PermissionCodes.ReviewMaintenancePayments,
        PermissionCodes.ManageOrganizationSettings,
        PermissionCodes.ManageRolesAndPermissions,
        PermissionCodes.ManageMasterData
    ];

    public static bool Grants(string roleCode, string permissionCode) => roleCode switch
    {
        OrganizationRoleCodes.OrgAdmin => OrganizationAdminPermissions.Contains(permissionCode),
        OrganizationRoleCodes.President or OrganizationRoleCodes.VicePresident =>
            permissionCode is PermissionCodes.ReviewRequests
                or PermissionCodes.ViewAllRequests
                or PermissionCodes.ViewAllComplaints
                or PermissionCodes.ViewAllSuggestions,
        OrganizationRoleCodes.Secretary =>
            permissionCode is PermissionCodes.ViewAllComplaints or PermissionCodes.ManageMeetings,
        OrganizationRoleCodes.Treasurer =>
            permissionCode is PermissionCodes.ManageLedger
                or PermissionCodes.ManageMaintenance
                or PermissionCodes.ReviewMaintenancePayments,
        _ => false
    };
}

public sealed class OrganizationMembership : OrganizationRecord
{
    [Required, StringLength(450)] public string UserId { get; set; } = "";
    public Guid RoleMasterId { get; set; }
    public RoleMaster RoleMaster { get; set; } = null!;
    public bool IsActive { get; set; } = true;
}

public sealed class HouseUnit : OrganizationRecord
{
    [Required, StringLength(30)] public string UnitNumber { get; set; } = "";
    [StringLength(60)] public string UnitType { get; set; } = "Flat";
    [StringLength(120)] public string? OwnerName { get; set; }
    [StringLength(450)] public string? ResidentUserId { get; set; }
    public decimal MonthlyCharge { get; set; }
}

public sealed class HouseUnitMember : OrganizationRecord
{
    public Guid HouseUnitId { get; set; }
    [Required, StringLength(450)] public string UserId { get; set; } = "";
    public bool IsPrimary { get; set; }
}

public abstract class WorkflowRecord : OrganizationRecord
{
    [Required, StringLength(24)] public string Number { get; set; } = "";
    [Required, StringLength(180)] public string Title { get; set; } = "";
    [StringLength(3000)] public string Description { get; set; } = "";
    [StringLength(40)] public string Status { get; set; } = "Submitted";
}

public sealed class RequestRecord : WorkflowRecord
{
    [StringLength(450)] public string SubmitterId { get; set; } = "";
    [StringLength(60)] public string Category { get; set; } = "General";
    [StringLength(2000)] public string? DecisionRemarks { get; set; }
}

public sealed class ComplaintRecord : WorkflowRecord
{
    [StringLength(450)] public string SubmitterId { get; set; } = "";
    [StringLength(450)] public string? AssignedTo { get; set; }
    [StringLength(80)] public string Category { get; set; } = "General";
    [StringLength(20)] public string Priority { get; set; } = "Normal";
    [StringLength(1000)] public string? Resolution { get; set; }
}

public sealed class SuggestionRecord : WorkflowRecord
{
    [StringLength(450)] public string SubmitterId { get; set; } = "";
    [StringLength(2000)] public string? DecisionRemarks { get; set; }
}

public sealed class AuditEvent : OrganizationRecord
{
    [StringLength(100)] public string Action { get; set; } = "";
    [StringLength(100)] public string RecordType { get; set; } = "";
    public Guid? RecordId { get; set; }
    [StringLength(2000)] public string? Details { get; set; }
}

public static class ErrorTicketStatuses
{
    public const string Open = "Open";
    public const string InProgress = "In progress";
    public const string Resolved = "Resolved";

    public static readonly string[] All = [Open, InProgress, Resolved];
}

public sealed class ErrorTicket
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required, StringLength(40)]
    public string TicketNumber { get; set; } = "";

    [StringLength(450)]
    public string? ReporterUserId { get; set; }

    [StringLength(256)]
    public string? ReporterEmail { get; set; }

    public Guid? OrganizationId { get; set; }

    [StringLength(160)]
    public string? OrganizationName { get; set; }

    [Required, StringLength(2000)]
    public string Path { get; set; } = "";

    [Required, StringLength(300)]
    public string ExceptionType { get; set; } = "";

    [Required, StringLength(4000)]
    public string ErrorMessage { get; set; } = "";

    [StringLength(12000)]
    public string? StackTrace { get; set; }

    [Required, StringLength(24)]
    public string Status { get; set; } = ErrorTicketStatuses.Open;

    [StringLength(2000)]
    public string? StatusMessage { get; set; }

    [StringLength(450)]
    public string? UpdatedByUserId { get; set; }

    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedOn { get; set; }
}

public sealed class Department : OrganizationRecord
{
    [Required, StringLength(100)] public string Name { get; set; } = "";
    [StringLength(500)] public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class WorkItem : OrganizationRecord
{
    [Required, StringLength(180)] public string Title { get; set; } = "";
    [StringLength(2000)] public string? Notes { get; set; }
    [StringLength(450)] public string? AssignedTo { get; set; }
    public Guid? DepartmentId { get; set; }
    public DateTime? DueOn { get; set; }
    [StringLength(30)] public string Status { get; set; } = "Open";
}

public sealed class Meeting : OrganizationRecord
{
    [Required, StringLength(180)] public string Title { get; set; } = "";
    public DateTime StartsOn { get; set; }
    [StringLength(500)] public string? Location { get; set; }
    [StringLength(5000)] public string? AgendaAndMinutes { get; set; }
    public bool IsPublished { get; set; }
}

public sealed class PettyCashEntry : OrganizationRecord
{
    public DateTime TransactionDate { get; set; } = DateTime.Today;
    [StringLength(10)] public string Type { get; set; } = "Credit";
    [StringLength(160)] public string Description { get; set; } = "";
    public decimal Amount { get; set; }
    [StringLength(24)] public string? DocumentNumber { get; set; }
}

public sealed class MaintenanceBill : OrganizationRecord
{
    public Guid HouseUnitId { get; set; }
    public int BillingYear { get; set; }
    public int BillingMonth { get; set; }
    public decimal Principal { get; set; }
    public decimal Penalty { get; set; }
    public decimal PaidAmount { get; set; }
    public DateTime DueOn { get; set; }
    [StringLength(24)] public string Status { get; set; } = "Due";
}

public sealed class MaintenancePayment : OrganizationRecord
{
    public Guid MaintenanceBillId { get; set; }
    public decimal Amount { get; set; }
    public DateTime PaidOn { get; set; } = DateTime.Today;
    [StringLength(30)] public string Mode { get; set; } = "UPI";
    [StringLength(100)] public string? Reference { get; set; }
    [StringLength(30)] public string Status { get; set; } = "Submitted";
    [StringLength(500)] public string? ReceiptNumber { get; set; }
}
