USE [stihydra_aisinhousedb];
GO

IF OBJECT_ID(N'[stihydra_bal].[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [stihydra_bal].[__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [stihydra_bal].[AspNetRoles] (
    [Id] nvarchar(450) NOT NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
);

CREATE TABLE [stihydra_bal].[AspNetUsers] (
    [Id] nvarchar(450) NOT NULL,
    [UserName] nvarchar(256) NULL,
    [NormalizedUserName] nvarchar(256) NULL,
    [Email] nvarchar(256) NULL,
    [NormalizedEmail] nvarchar(256) NULL,
    [EmailConfirmed] bit NOT NULL,
    [PasswordHash] nvarchar(max) NULL,
    [SecurityStamp] nvarchar(max) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [PhoneNumberConfirmed] bit NOT NULL,
    [TwoFactorEnabled] bit NOT NULL,
    [LockoutEnd] datetimeoffset NULL,
    [LockoutEnabled] bit NOT NULL,
    [AccessFailedCount] int NOT NULL,
    [FirstName] nvarchar(100) NOT NULL,
    [LastName] nvarchar(100) NOT NULL,
    [Mobile] nvarchar(30) NOT NULL,
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
);

CREATE TABLE [stihydra_bal].[AuditEvents] (
    [Id] uniqueidentifier NOT NULL,
    [Action] nvarchar(100) NOT NULL,
    [RecordType] nvarchar(100) NOT NULL,
    [RecordId] uniqueidentifier NULL,
    [Details] nvarchar(2000) NULL,
    [OrganizationId] uniqueidentifier NOT NULL,
    [CreatedOn] datetime2 NOT NULL,
    [CreatedBy] nvarchar(450) NOT NULL,
    [ModifiedOn] datetime2 NULL,
    CONSTRAINT [PK_AuditEvents] PRIMARY KEY ([Id])
);

CREATE TABLE [stihydra_bal].[Complaints] (
    [Id] uniqueidentifier NOT NULL,
    [SubmitterId] nvarchar(450) NOT NULL,
    [AssignedTo] nvarchar(450) NULL,
    [Category] nvarchar(80) NOT NULL,
    [Priority] nvarchar(20) NOT NULL,
    [Resolution] nvarchar(1000) NULL,
    [OrganizationId] uniqueidentifier NOT NULL,
    [CreatedOn] datetime2 NOT NULL,
    [CreatedBy] nvarchar(450) NOT NULL,
    [ModifiedOn] datetime2 NULL,
    [Number] nvarchar(24) NOT NULL,
    [Title] nvarchar(180) NOT NULL,
    [Description] nvarchar(3000) NOT NULL,
    [Status] nvarchar(40) NOT NULL,
    CONSTRAINT [PK_Complaints] PRIMARY KEY ([Id])
);

CREATE TABLE [stihydra_bal].[Departments] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(100) NOT NULL,
    [Description] nvarchar(500) NULL,
    [IsActive] bit NOT NULL,
    [OrganizationId] uniqueidentifier NOT NULL,
    [CreatedOn] datetime2 NOT NULL,
    [CreatedBy] nvarchar(450) NOT NULL,
    [ModifiedOn] datetime2 NULL,
    CONSTRAINT [PK_Departments] PRIMARY KEY ([Id])
);

CREATE TABLE [stihydra_bal].[HouseUnits] (
    [Id] uniqueidentifier NOT NULL,
    [UnitNumber] nvarchar(30) NOT NULL,
    [OwnerName] nvarchar(120) NULL,
    [ResidentUserId] nvarchar(450) NULL,
    [MonthlyCharge] decimal(18,2) NOT NULL,
    [OrganizationId] uniqueidentifier NOT NULL,
    [CreatedOn] datetime2 NOT NULL,
    [CreatedBy] nvarchar(450) NOT NULL,
    [ModifiedOn] datetime2 NULL,
    CONSTRAINT [PK_HouseUnits] PRIMARY KEY ([Id])
);

CREATE TABLE [stihydra_bal].[MaintenanceBills] (
    [Id] uniqueidentifier NOT NULL,
    [HouseUnitId] uniqueidentifier NOT NULL,
    [BillingYear] int NOT NULL,
    [BillingMonth] int NOT NULL,
    [Principal] decimal(18,2) NOT NULL,
    [Penalty] decimal(18,2) NOT NULL,
    [PaidAmount] decimal(18,2) NOT NULL,
    [DueOn] datetime2 NOT NULL,
    [Status] nvarchar(24) NOT NULL,
    [OrganizationId] uniqueidentifier NOT NULL,
    [CreatedOn] datetime2 NOT NULL,
    [CreatedBy] nvarchar(450) NOT NULL,
    [ModifiedOn] datetime2 NULL,
    CONSTRAINT [PK_MaintenanceBills] PRIMARY KEY ([Id])
);

CREATE TABLE [stihydra_bal].[MaintenancePayments] (
    [Id] uniqueidentifier NOT NULL,
    [MaintenanceBillId] uniqueidentifier NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [PaidOn] datetime2 NOT NULL,
    [Mode] nvarchar(30) NOT NULL,
    [Reference] nvarchar(100) NULL,
    [Status] nvarchar(30) NOT NULL,
    [ReceiptNumber] nvarchar(500) NULL,
    [OrganizationId] uniqueidentifier NOT NULL,
    [CreatedOn] datetime2 NOT NULL,
    [CreatedBy] nvarchar(450) NOT NULL,
    [ModifiedOn] datetime2 NULL,
    CONSTRAINT [PK_MaintenancePayments] PRIMARY KEY ([Id])
);

CREATE TABLE [stihydra_bal].[Meetings] (
    [Id] uniqueidentifier NOT NULL,
    [Title] nvarchar(180) NOT NULL,
    [StartsOn] datetime2 NOT NULL,
    [Location] nvarchar(500) NULL,
    [AgendaAndMinutes] nvarchar(max) NULL,
    [IsPublished] bit NOT NULL,
    [OrganizationId] uniqueidentifier NOT NULL,
    [CreatedOn] datetime2 NOT NULL,
    [CreatedBy] nvarchar(450) NOT NULL,
    [ModifiedOn] datetime2 NULL,
    CONSTRAINT [PK_Meetings] PRIMARY KEY ([Id])
);

CREATE TABLE [stihydra_bal].[RoleMasters] (
    [Id] uniqueidentifier NOT NULL,
    [Code] nvarchar(40) NOT NULL,
    [Name] nvarchar(80) NOT NULL,
    [IsActive] bit NOT NULL,
    CONSTRAINT [PK_RoleMasters] PRIMARY KEY ([Id])
);

INSERT INTO [stihydra_bal].[RoleMasters] ([Id], [Code], [Name], [IsActive])
VALUES
    ('201e5e6f-f11c-4095-8ac3-ae906c70e99c', N'Resident', N'Resident', 1),
    ('5cbf41e5-eeba-4a2d-bbfd-5fb6a3b8c81d', N'CommitteeMember', N'Committee Member', 1),
    ('70253f86-5fb7-43ce-b176-50c5d12d53a4', N'Treasurer', N'Treasurer', 1),
    ('b2d26df0-05cb-4da9-b7f2-4aa3b492d4a0', N'President', N'President', 1),
    ('b811b5fd-df5b-4d18-8800-cc4ea162cb5c', N'Secretary', N'Secretary', 1),
    ('c34d1c9a-5747-46e6-9d6d-19b0f5741901', N'VicePresident', N'Vice President', 1),
    ('da88bbf0-4777-4e81-9a65-1c8634bb4071', N'OrgAdmin', N'Organization Admin', 1);

CREATE TABLE [stihydra_bal].[OrganizationMemberships] (
    [Id] uniqueidentifier NOT NULL,
    [UserId] nvarchar(450) NOT NULL,
    [RoleMasterId] uniqueidentifier NOT NULL,
    [IsActive] bit NOT NULL,
    [OrganizationId] uniqueidentifier NOT NULL,
    [CreatedOn] datetime2 NOT NULL,
    [CreatedBy] nvarchar(450) NOT NULL,
    [ModifiedOn] datetime2 NULL,
    CONSTRAINT [PK_OrganizationMemberships] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_OrganizationMemberships_RoleMasters_RoleMasterId] FOREIGN KEY ([RoleMasterId]) REFERENCES [stihydra_bal].[RoleMasters] ([Id])
);

CREATE TABLE [stihydra_bal].[Organizations] (
    [Id] uniqueidentifier NOT NULL,
    [Name] nvarchar(160) NOT NULL,
    [Type] nvarchar(60) NOT NULL,
    [Address] nvarchar(400) NOT NULL,
    [Phone] nvarchar(30) NOT NULL,
    [Currency] nvarchar(10) NOT NULL,
    [MaintenanceDueDay] int NOT NULL,
    [IsActive] bit NOT NULL,
    [CreatedOn] datetime2 NOT NULL,
    CONSTRAINT [PK_Organizations] PRIMARY KEY ([Id])
);

CREATE TABLE [stihydra_bal].[PettyCashEntries] (
    [Id] uniqueidentifier NOT NULL,
    [TransactionDate] datetime2 NOT NULL,
    [Type] nvarchar(10) NOT NULL,
    [Description] nvarchar(160) NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [DocumentNumber] nvarchar(24) NULL,
    [OrganizationId] uniqueidentifier NOT NULL,
    [CreatedOn] datetime2 NOT NULL,
    [CreatedBy] nvarchar(450) NOT NULL,
    [ModifiedOn] datetime2 NULL,
    CONSTRAINT [PK_PettyCashEntries] PRIMARY KEY ([Id])
);

CREATE TABLE [stihydra_bal].[Requests] (
    [Id] uniqueidentifier NOT NULL,
    [SubmitterId] nvarchar(450) NOT NULL,
    [Category] nvarchar(60) NOT NULL,
    [DecisionRemarks] nvarchar(2000) NULL,
    [OrganizationId] uniqueidentifier NOT NULL,
    [CreatedOn] datetime2 NOT NULL,
    [CreatedBy] nvarchar(450) NOT NULL,
    [ModifiedOn] datetime2 NULL,
    [Number] nvarchar(24) NOT NULL,
    [Title] nvarchar(180) NOT NULL,
    [Description] nvarchar(3000) NOT NULL,
    [Status] nvarchar(40) NOT NULL,
    CONSTRAINT [PK_Requests] PRIMARY KEY ([Id])
);

CREATE TABLE [stihydra_bal].[Suggestions] (
    [Id] uniqueidentifier NOT NULL,
    [SubmitterId] nvarchar(450) NOT NULL,
    [DecisionRemarks] nvarchar(2000) NULL,
    [OrganizationId] uniqueidentifier NOT NULL,
    [CreatedOn] datetime2 NOT NULL,
    [CreatedBy] nvarchar(450) NOT NULL,
    [ModifiedOn] datetime2 NULL,
    [Number] nvarchar(24) NOT NULL,
    [Title] nvarchar(180) NOT NULL,
    [Description] nvarchar(3000) NOT NULL,
    [Status] nvarchar(40) NOT NULL,
    CONSTRAINT [PK_Suggestions] PRIMARY KEY ([Id])
);

CREATE TABLE [stihydra_bal].[WorkItems] (
    [Id] uniqueidentifier NOT NULL,
    [Title] nvarchar(180) NOT NULL,
    [Notes] nvarchar(2000) NULL,
    [AssignedTo] nvarchar(450) NULL,
    [DepartmentId] uniqueidentifier NULL,
    [DueOn] datetime2 NULL,
    [Status] nvarchar(30) NOT NULL,
    [OrganizationId] uniqueidentifier NOT NULL,
    [CreatedOn] datetime2 NOT NULL,
    [CreatedBy] nvarchar(450) NOT NULL,
    [ModifiedOn] datetime2 NULL,
    CONSTRAINT [PK_WorkItems] PRIMARY KEY ([Id])
);

CREATE TABLE [stihydra_bal].[AspNetRoleClaims] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [stihydra_bal].[AspNetRoles] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [stihydra_bal].[AspNetUserClaims] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [stihydra_bal].[AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [stihydra_bal].[AspNetUserLogins] (
    [LoginProvider] nvarchar(128) NOT NULL,
    [ProviderKey] nvarchar(128) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [stihydra_bal].[AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [stihydra_bal].[AspNetUserRoles] (
    [UserId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [stihydra_bal].[AspNetRoles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [stihydra_bal].[AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [stihydra_bal].[AspNetUserTokens] (
    [UserId] nvarchar(450) NOT NULL,
    [LoginProvider] nvarchar(128) NOT NULL,
    [Name] nvarchar(128) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [stihydra_bal].[AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [stihydra_bal].[AspNetRoleClaims] ([RoleId]);

CREATE UNIQUE INDEX [RoleNameIndex] ON [stihydra_bal].[AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;

CREATE INDEX [IX_AspNetUserClaims_UserId] ON [stihydra_bal].[AspNetUserClaims] ([UserId]);

CREATE INDEX [IX_AspNetUserLogins_UserId] ON [stihydra_bal].[AspNetUserLogins] ([UserId]);

CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [stihydra_bal].[AspNetUserRoles] ([RoleId]);

CREATE INDEX [EmailIndex] ON [stihydra_bal].[AspNetUsers] ([NormalizedEmail]);

CREATE UNIQUE INDEX [UserNameIndex] ON [stihydra_bal].[AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;

CREATE INDEX [IX_Complaints_OrganizationId_Status] ON [stihydra_bal].[Complaints] ([OrganizationId], [Status]);

CREATE UNIQUE INDEX [IX_HouseUnits_OrganizationId_UnitNumber] ON [stihydra_bal].[HouseUnits] ([OrganizationId], [UnitNumber]);

CREATE UNIQUE INDEX [IX_MaintenanceBills_OrganizationId_HouseUnitId_BillingYear_BillingMonth] ON [stihydra_bal].[MaintenanceBills] ([OrganizationId], [HouseUnitId], [BillingYear], [BillingMonth]);

CREATE INDEX [IX_MaintenancePayments_OrganizationId_MaintenanceBillId_Status] ON [stihydra_bal].[MaintenancePayments] ([OrganizationId], [MaintenanceBillId], [Status]);

CREATE UNIQUE INDEX [IX_OrganizationMemberships_OrganizationId_UserId_RoleMasterId] ON [stihydra_bal].[OrganizationMemberships] ([OrganizationId], [UserId], [RoleMasterId]);

CREATE INDEX [IX_OrganizationMemberships_RoleMasterId] ON [stihydra_bal].[OrganizationMemberships] ([RoleMasterId]);

CREATE INDEX [IX_Organizations_Name] ON [stihydra_bal].[Organizations] ([Name]);

CREATE INDEX [IX_PettyCashEntries_OrganizationId_TransactionDate] ON [stihydra_bal].[PettyCashEntries] ([OrganizationId], [TransactionDate]);

CREATE UNIQUE INDEX [IX_RoleMasters_Code] ON [stihydra_bal].[RoleMasters] ([Code]);

CREATE INDEX [IX_Requests_OrganizationId_Status] ON [stihydra_bal].[Requests] ([OrganizationId], [Status]);

CREATE INDEX [IX_Suggestions_OrganizationId_Status] ON [stihydra_bal].[Suggestions] ([OrganizationId], [Status]);

CREATE INDEX [IX_WorkItems_OrganizationId_Status_DueOn] ON [stihydra_bal].[WorkItems] ([OrganizationId], [Status], [DueOn]);

INSERT INTO [stihydra_bal].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261116175437_InitialSqlServerClean', N'10.0.15');

INSERT INTO [stihydra_bal].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261119160859_AddProfilesAndRoleMaster', N'10.0.15');

COMMIT;
GO

