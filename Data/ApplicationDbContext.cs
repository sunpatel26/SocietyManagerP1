using Microsoft.AspNetCore.Identity;
﻿using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SocietyManager.Models;
using SocietyManager.Services;

namespace SocietyManager.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, TenantContext tenant) : IdentityDbContext<ApplicationUser>(options)
{
    public const string SchemaName = "stihydra_bal";

    public DbSet<Organization> Organizations => Set<Organization>();
    public DbSet<OrganizationMembership> OrganizationMemberships => Set<OrganizationMembership>();
    public DbSet<RoleMaster> RoleMasters => Set<RoleMaster>();
    public DbSet<PermissionMaster> PermissionMasters => Set<PermissionMaster>();
    public DbSet<OrganizationRolePermission> OrganizationRolePermissions => Set<OrganizationRolePermission>();
    public DbSet<OrganizationMasterValue> OrganizationMasterValues => Set<OrganizationMasterValue>();
    public DbSet<HouseUnit> HouseUnits => Set<HouseUnit>();
    public DbSet<HouseUnitMember> HouseUnitMembers => Set<HouseUnitMember>();
    public DbSet<RequestRecord> Requests => Set<RequestRecord>();
    public DbSet<ComplaintRecord> Complaints => Set<ComplaintRecord>();
    public DbSet<SuggestionRecord> Suggestions => Set<SuggestionRecord>();
    public DbSet<AuditEvent> AuditEvents => Set<AuditEvent>();
    public DbSet<ErrorTicket> ErrorTickets => Set<ErrorTicket>();
    public DbSet<Department> Departments => Set<Department>();
    public DbSet<WorkItem> WorkItems => Set<WorkItem>();
    public DbSet<Meeting> Meetings => Set<Meeting>();
    public DbSet<PettyCashEntry> PettyCashEntries => Set<PettyCashEntry>();
    public DbSet<MaintenanceBill> MaintenanceBills => Set<MaintenanceBill>();
    public DbSet<MaintenancePayment> MaintenancePayments => Set<MaintenancePayment>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.HasDefaultSchema(SchemaName);
        builder.Entity<IdentityUserLogin<string>>(entity =>
        {
            entity.Property(x => x.LoginProvider).HasMaxLength(128);
            entity.Property(x => x.ProviderKey).HasMaxLength(128);
        });
        builder.Entity<IdentityUserToken<string>>(entity =>
        {
            entity.Property(x => x.LoginProvider).HasMaxLength(128);
            entity.Property(x => x.Name).HasMaxLength(128);
        });
        builder.Entity<HouseUnit>().Property(x => x.MonthlyCharge).HasPrecision(18, 2);
        builder.Entity<PettyCashEntry>().Property(x => x.Amount).HasPrecision(18, 2);
        builder.Entity<MaintenanceBill>().Property(x => x.Principal).HasPrecision(18, 2);
        builder.Entity<MaintenanceBill>().Property(x => x.Penalty).HasPrecision(18, 2);
        builder.Entity<MaintenanceBill>().Property(x => x.PaidAmount).HasPrecision(18, 2);
        builder.Entity<MaintenancePayment>().Property(x => x.Amount).HasPrecision(18, 2);
        builder.Entity<Organization>().HasIndex(x => x.Name);
        builder.Entity<Organization>().HasIndex(x => x.BuilderUserId);
        builder.Entity<ErrorTicket>().HasIndex(x => x.TicketNumber).IsUnique();
        builder.Entity<ErrorTicket>().HasIndex(x => new { x.Status, x.CreatedOn });
        builder.Entity<OrganizationMembership>().HasIndex(x => new { x.OrganizationId, x.UserId, x.RoleMasterId }).IsUnique();
        builder.Entity<OrganizationMembership>().HasOne(x => x.RoleMaster).WithMany().HasForeignKey(x => x.RoleMasterId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<RoleMaster>().HasOne<Organization>().WithMany().HasForeignKey(x => x.OrganizationId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<RoleMaster>().HasIndex(x => new { x.OrganizationId, x.Code }).IsUnique();
        builder.Entity<RoleMaster>().HasData(RoleMasterDefaults.Roles);
        builder.Entity<PermissionMaster>().HasData(PermissionMasterDefaults.Permissions);
        builder.Entity<OrganizationRolePermission>().HasOne(x => x.RoleMaster).WithMany().HasForeignKey(x => x.RoleMasterId).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<OrganizationRolePermission>().HasOne(x => x.Permission).WithMany().HasForeignKey(x => x.PermissionCode).OnDelete(DeleteBehavior.Restrict);
        builder.Entity<OrganizationRolePermission>().HasIndex(x => new { x.OrganizationId, x.RoleMasterId, x.PermissionCode }).IsUnique();
        builder.Entity<OrganizationMasterValue>().HasIndex(x => new { x.OrganizationId, x.TypeCode, x.Code }).IsUnique();
        builder.Entity<HouseUnit>().HasIndex(x => new { x.OrganizationId, x.UnitNumber }).IsUnique();
        builder.Entity<HouseUnitMember>().HasIndex(x => new { x.OrganizationId, x.HouseUnitId, x.UserId }).IsUnique();
        builder.Entity<HouseUnitMember>().HasIndex(x => new { x.OrganizationId, x.UserId });
        builder.Entity<HouseUnitMember>().HasOne<HouseUnit>().WithMany().HasForeignKey(x => x.HouseUnitId).OnDelete(DeleteBehavior.Cascade);
        builder.Entity<PettyCashEntry>().HasIndex(x => new { x.OrganizationId, x.TransactionDate });
        builder.Entity<MaintenanceBill>().HasIndex(x => new { x.OrganizationId, x.HouseUnitId, x.BillingYear, x.BillingMonth }).IsUnique();
        builder.Entity<MaintenancePayment>().HasIndex(x => new { x.OrganizationId, x.MaintenanceBillId, x.Status });
        builder.Entity<RequestRecord>().HasIndex(x => new { x.OrganizationId, x.Status });
        builder.Entity<ComplaintRecord>().HasIndex(x => new { x.OrganizationId, x.Status });
        builder.Entity<SuggestionRecord>().HasIndex(x => new { x.OrganizationId, x.Status });
        builder.Entity<WorkItem>().HasIndex(x => new { x.OrganizationId, x.Status, x.DueOn });

        builder.Entity<OrganizationMembership>().HasQueryFilter(x => CurrentOrganizationId.HasValue && x.OrganizationId == CurrentOrganizationId.Value);
        builder.Entity<HouseUnit>().HasQueryFilter(x => CurrentOrganizationId.HasValue && x.OrganizationId == CurrentOrganizationId.Value);
        builder.Entity<HouseUnitMember>().HasQueryFilter(x => CurrentOrganizationId.HasValue && x.OrganizationId == CurrentOrganizationId.Value);
        builder.Entity<RequestRecord>().HasQueryFilter(x => CurrentOrganizationId.HasValue && x.OrganizationId == CurrentOrganizationId.Value);
        builder.Entity<ComplaintRecord>().HasQueryFilter(x => CurrentOrganizationId.HasValue && x.OrganizationId == CurrentOrganizationId.Value);
        builder.Entity<SuggestionRecord>().HasQueryFilter(x => CurrentOrganizationId.HasValue && x.OrganizationId == CurrentOrganizationId.Value);
        builder.Entity<AuditEvent>().HasQueryFilter(x => CurrentOrganizationId.HasValue && x.OrganizationId == CurrentOrganizationId.Value);
        builder.Entity<Department>().HasQueryFilter(x => CurrentOrganizationId.HasValue && x.OrganizationId == CurrentOrganizationId.Value);
        builder.Entity<WorkItem>().HasQueryFilter(x => CurrentOrganizationId.HasValue && x.OrganizationId == CurrentOrganizationId.Value);
        builder.Entity<Meeting>().HasQueryFilter(x => CurrentOrganizationId.HasValue && x.OrganizationId == CurrentOrganizationId.Value);
        builder.Entity<PettyCashEntry>().HasQueryFilter(x => CurrentOrganizationId.HasValue && x.OrganizationId == CurrentOrganizationId.Value);
        builder.Entity<MaintenanceBill>().HasQueryFilter(x => CurrentOrganizationId.HasValue && x.OrganizationId == CurrentOrganizationId.Value);
        builder.Entity<MaintenancePayment>().HasQueryFilter(x => CurrentOrganizationId.HasValue && x.OrganizationId == CurrentOrganizationId.Value);
        builder.Entity<OrganizationRolePermission>().HasQueryFilter(x => CurrentOrganizationId.HasValue && x.OrganizationId == CurrentOrganizationId.Value);
        builder.Entity<OrganizationMasterValue>().HasQueryFilter(x => CurrentOrganizationId.HasValue && x.OrganizationId == CurrentOrganizationId.Value);
        builder.Entity<RoleMaster>().HasQueryFilter(x => x.OrganizationId == null || x.OrganizationId == CurrentOrganizationId);
    }

    public Guid? CurrentOrganizationId => tenant.OrganizationId;
}
