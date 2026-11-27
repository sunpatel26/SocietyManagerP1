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
    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
        CREATE TABLE [stihydra_bal].[AspNetRoles] (
            [Id] nvarchar(450) NOT NULL,
            [Name] nvarchar(256) NULL,
            [NormalizedName] nvarchar(256) NULL,
            [ConcurrencyStamp] nvarchar(max) NULL,
            CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
        );
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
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
            CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
        );
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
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
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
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
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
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
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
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
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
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
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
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
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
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
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
        CREATE TABLE [stihydra_bal].[OrganizationMemberships] (
            [Id] uniqueidentifier NOT NULL,
            [UserId] nvarchar(450) NOT NULL,
            [RoleCode] nvarchar(40) NOT NULL,
            [IsActive] bit NOT NULL,
            [OrganizationId] uniqueidentifier NOT NULL,
            [CreatedOn] datetime2 NOT NULL,
            [CreatedBy] nvarchar(450) NOT NULL,
            [ModifiedOn] datetime2 NULL,
            CONSTRAINT [PK_OrganizationMemberships] PRIMARY KEY ([Id])
        );
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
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
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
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
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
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
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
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
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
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
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
        CREATE TABLE [stihydra_bal].[AspNetRoleClaims] (
            [Id] int NOT NULL IDENTITY,
            [RoleId] nvarchar(450) NOT NULL,
            [ClaimType] nvarchar(max) NULL,
            [ClaimValue] nvarchar(max) NULL,
            CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
            CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [stihydra_bal].[AspNetRoles] ([Id]) ON DELETE CASCADE
        );
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
        CREATE TABLE [stihydra_bal].[AspNetUserClaims] (
            [Id] int NOT NULL IDENTITY,
            [UserId] nvarchar(450) NOT NULL,
            [ClaimType] nvarchar(max) NULL,
            [ClaimValue] nvarchar(max) NULL,
            CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
            CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [stihydra_bal].[AspNetUsers] ([Id]) ON DELETE CASCADE
        );
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
        CREATE TABLE [stihydra_bal].[AspNetUserLogins] (
            [LoginProvider] nvarchar(128) NOT NULL,
            [ProviderKey] nvarchar(128) NOT NULL,
            [ProviderDisplayName] nvarchar(max) NULL,
            [UserId] nvarchar(450) NOT NULL,
            CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
            CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [stihydra_bal].[AspNetUsers] ([Id]) ON DELETE CASCADE
        );
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
        CREATE TABLE [stihydra_bal].[AspNetUserRoles] (
            [UserId] nvarchar(450) NOT NULL,
            [RoleId] nvarchar(450) NOT NULL,
            CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
            CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [stihydra_bal].[AspNetRoles] ([Id]) ON DELETE CASCADE,
            CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [stihydra_bal].[AspNetUsers] ([Id]) ON DELETE CASCADE
        );
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
        CREATE TABLE [stihydra_bal].[AspNetUserTokens] (
            [UserId] nvarchar(450) NOT NULL,
            [LoginProvider] nvarchar(128) NOT NULL,
            [Name] nvarchar(128) NOT NULL,
            [Value] nvarchar(max) NULL,
            CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
            CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [stihydra_bal].[AspNetUsers] ([Id]) ON DELETE CASCADE
        );
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
        CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [stihydra_bal].[AspNetRoleClaims] ([RoleId]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
        EXEC(N'CREATE UNIQUE INDEX [RoleNameIndex] ON [stihydra_bal].[AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL');
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
        CREATE INDEX [IX_AspNetUserClaims_UserId] ON [stihydra_bal].[AspNetUserClaims] ([UserId]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
        CREATE INDEX [IX_AspNetUserLogins_UserId] ON [stihydra_bal].[AspNetUserLogins] ([UserId]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
        CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [stihydra_bal].[AspNetUserRoles] ([RoleId]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
        CREATE INDEX [EmailIndex] ON [stihydra_bal].[AspNetUsers] ([NormalizedEmail]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
        EXEC(N'CREATE UNIQUE INDEX [UserNameIndex] ON [stihydra_bal].[AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL');
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
        CREATE INDEX [IX_Complaints_OrganizationId_Status] ON [stihydra_bal].[Complaints] ([OrganizationId], [Status]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
        CREATE UNIQUE INDEX [IX_HouseUnits_OrganizationId_UnitNumber] ON [stihydra_bal].[HouseUnits] ([OrganizationId], [UnitNumber]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
        CREATE UNIQUE INDEX [IX_MaintenanceBills_OrganizationId_HouseUnitId_BillingYear_BillingMonth] ON [stihydra_bal].[MaintenanceBills] ([OrganizationId], [HouseUnitId], [BillingYear], [BillingMonth]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
        CREATE INDEX [IX_MaintenancePayments_OrganizationId_MaintenanceBillId_Status] ON [stihydra_bal].[MaintenancePayments] ([OrganizationId], [MaintenanceBillId], [Status]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
        CREATE UNIQUE INDEX [IX_OrganizationMemberships_OrganizationId_UserId_RoleCode] ON [stihydra_bal].[OrganizationMemberships] ([OrganizationId], [UserId], [RoleCode]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
        CREATE INDEX [IX_Organizations_Name] ON [stihydra_bal].[Organizations] ([Name]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
        CREATE INDEX [IX_PettyCashEntries_OrganizationId_TransactionDate] ON [stihydra_bal].[PettyCashEntries] ([OrganizationId], [TransactionDate]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
        CREATE INDEX [IX_Requests_OrganizationId_Status] ON [stihydra_bal].[Requests] ([OrganizationId], [Status]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
        CREATE INDEX [IX_Suggestions_OrganizationId_Status] ON [stihydra_bal].[Suggestions] ([OrganizationId], [Status]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
        CREATE INDEX [IX_WorkItems_OrganizationId_Status_DueOn] ON [stihydra_bal].[WorkItems] ([OrganizationId], [Status], [DueOn]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261116175437_InitialSqlServerClean'
    )
    BEGIN
        INSERT INTO [stihydra_bal].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
        VALUES (N'20261116175437_InitialSqlServerClean', N'10.0.15');
    END;

    COMMIT;
    GO

    BEGIN TRANSACTION;
    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119160859_AddProfilesAndRoleMaster'
    )
    BEGIN
        CREATE TABLE [stihydra_bal].[RoleMasters] (
            [Id] uniqueidentifier NOT NULL,
            [Code] nvarchar(40) NOT NULL,
            [Name] nvarchar(80) NOT NULL,
            [IsActive] bit NOT NULL,
            CONSTRAINT [PK_RoleMasters] PRIMARY KEY ([Id])
        );
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119160859_AddProfilesAndRoleMaster'
    )
    BEGIN
        IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Code', N'IsActive', N'Name') AND [object_id] = OBJECT_ID(N'[stihydra_bal].[RoleMasters]'))
            SET IDENTITY_INSERT [stihydra_bal].[RoleMasters] ON;
        EXEC(N'INSERT INTO [stihydra_bal].[RoleMasters] ([Id], [Code], [IsActive], [Name])
        VALUES (''201e5e6f-f11c-4095-8ac3-ae906c70e99c'', N''Resident'', CAST(1 AS bit), N''Resident''),
        (''5cbf41e5-eeba-4a2d-bbfd-5fb6a3b8c81d'', N''CommitteeMember'', CAST(1 AS bit), N''Committee Member''),
        (''70253f86-5fb7-43ce-b176-50c5d12d53a4'', N''Treasurer'', CAST(1 AS bit), N''Treasurer''),
        (''b2d26df0-05cb-4da9-b7f2-4aa3b492d4a0'', N''President'', CAST(1 AS bit), N''President''),
        (''b811b5fd-df5b-4d18-8800-cc4ea162cb5c'', N''Secretary'', CAST(1 AS bit), N''Secretary''),
        (''c34d1c9a-5747-46e6-9d6d-19b0f5741901'', N''VicePresident'', CAST(1 AS bit), N''Vice President''),
        (''da88bbf0-4777-4e81-9a65-1c8634bb4071'', N''OrgAdmin'', CAST(1 AS bit), N''Organization Admin'')');
        IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'Code', N'IsActive', N'Name') AND [object_id] = OBJECT_ID(N'[stihydra_bal].[RoleMasters]'))
            SET IDENTITY_INSERT [stihydra_bal].[RoleMasters] OFF;
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119160859_AddProfilesAndRoleMaster'
    )
    BEGIN
        ALTER TABLE [stihydra_bal].[OrganizationMemberships] ADD [RoleMasterId] uniqueidentifier NULL;
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119160859_AddProfilesAndRoleMaster'
    )
    BEGIN
        IF COL_LENGTH(N'[stihydra_bal].[OrganizationMemberships]', N'RoleCode') IS NOT NULL
        BEGIN
            EXEC(N'
                UPDATE [m]
                SET [RoleMasterId] = [r].[Id]
                FROM [stihydra_bal].[OrganizationMemberships] AS [m]
                INNER JOIN [stihydra_bal].[RoleMasters] AS [r] ON [r].[Code] = [m].[RoleCode];');
        END;

        UPDATE [stihydra_bal].[OrganizationMemberships]
        SET [RoleMasterId] = (SELECT [Id] FROM [stihydra_bal].[RoleMasters] WHERE [Code] = N'Resident')
        WHERE [RoleMasterId] IS NULL;
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119160859_AddProfilesAndRoleMaster'
    )
    BEGIN
        DECLARE @var nvarchar(max);
        SELECT @var = QUOTENAME([d].[name])
        FROM [sys].[default_constraints] [d]
        INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
        WHERE ([d].[parent_object_id] = OBJECT_ID(N'[stihydra_bal].[OrganizationMemberships]') AND [c].[name] = N'RoleMasterId');
        IF @var IS NOT NULL EXEC(N'ALTER TABLE [stihydra_bal].[OrganizationMemberships] DROP CONSTRAINT ' + @var + ';');
        ALTER TABLE [stihydra_bal].[OrganizationMemberships] ALTER COLUMN [RoleMasterId] uniqueidentifier NOT NULL;
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119160859_AddProfilesAndRoleMaster'
    )
    BEGIN
        IF EXISTS (
            SELECT 1
            FROM [sys].[indexes]
            WHERE [name] = N'IX_OrganizationMemberships_OrganizationId_UserId_RoleCode'
                AND [object_id] = OBJECT_ID(N'[stihydra_bal].[OrganizationMemberships]'))
        BEGIN
            DROP INDEX [IX_OrganizationMemberships_OrganizationId_UserId_RoleCode]
                ON [stihydra_bal].[OrganizationMemberships];
        END;

        IF COL_LENGTH(N'[stihydra_bal].[OrganizationMemberships]', N'RoleCode') IS NOT NULL
        BEGIN
            EXEC(N'ALTER TABLE [stihydra_bal].[OrganizationMemberships] DROP COLUMN [RoleCode];');
        END;
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119160859_AddProfilesAndRoleMaster'
    )
    BEGIN
        ALTER TABLE [stihydra_bal].[AspNetUsers] ADD [FirstName] nvarchar(100) NOT NULL DEFAULT N'';
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119160859_AddProfilesAndRoleMaster'
    )
    BEGIN
        ALTER TABLE [stihydra_bal].[AspNetUsers] ADD [LastName] nvarchar(100) NOT NULL DEFAULT N'';
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119160859_AddProfilesAndRoleMaster'
    )
    BEGIN
        ALTER TABLE [stihydra_bal].[AspNetUsers] ADD [Mobile] nvarchar(30) NOT NULL DEFAULT N'';
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119160859_AddProfilesAndRoleMaster'
    )
    BEGIN
        CREATE UNIQUE INDEX [IX_OrganizationMemberships_OrganizationId_UserId_RoleMasterId] ON [stihydra_bal].[OrganizationMemberships] ([OrganizationId], [UserId], [RoleMasterId]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119160859_AddProfilesAndRoleMaster'
    )
    BEGIN
        CREATE INDEX [IX_OrganizationMemberships_RoleMasterId] ON [stihydra_bal].[OrganizationMemberships] ([RoleMasterId]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119160859_AddProfilesAndRoleMaster'
    )
    BEGIN
        CREATE UNIQUE INDEX [IX_RoleMasters_Code] ON [stihydra_bal].[RoleMasters] ([Code]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119160859_AddProfilesAndRoleMaster'
    )
    BEGIN
        ALTER TABLE [stihydra_bal].[OrganizationMemberships] ADD CONSTRAINT [FK_OrganizationMemberships_RoleMasters_RoleMasterId] FOREIGN KEY ([RoleMasterId]) REFERENCES [stihydra_bal].[RoleMasters] ([Id]) ON DELETE NO ACTION;
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119160859_AddProfilesAndRoleMaster'
    )
    BEGIN
        INSERT INTO [stihydra_bal].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
        VALUES (N'20261119160859_AddProfilesAndRoleMaster', N'10.0.15');
    END;

    COMMIT;
    GO

    BEGIN TRANSACTION;
    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119181228_AddOrganizationPermissionsAndMasterData'
    )
    BEGIN
        DROP INDEX [IX_RoleMasters_Code] ON [stihydra_bal].[RoleMasters];
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119181228_AddOrganizationPermissionsAndMasterData'
    )
    BEGIN
        ALTER TABLE [stihydra_bal].[RoleMasters] ADD [OrganizationId] uniqueidentifier NULL;
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119181228_AddOrganizationPermissionsAndMasterData'
    )
    BEGIN
        ALTER TABLE [stihydra_bal].[HouseUnits] ADD [UnitType] nvarchar(60) NOT NULL DEFAULT N'Flat';
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119181228_AddOrganizationPermissionsAndMasterData'
    )
    BEGIN
        CREATE TABLE [stihydra_bal].[OrganizationMasterValues] (
            [Id] uniqueidentifier NOT NULL,
            [TypeCode] nvarchar(40) NOT NULL,
            [Code] nvarchar(60) NOT NULL,
            [Name] nvarchar(100) NOT NULL,
            [SortOrder] int NOT NULL,
            [IsActive] bit NOT NULL,
            [OrganizationId] uniqueidentifier NOT NULL,
            [CreatedOn] datetime2 NOT NULL,
            [CreatedBy] nvarchar(450) NOT NULL,
            [ModifiedOn] datetime2 NULL,
            CONSTRAINT [PK_OrganizationMasterValues] PRIMARY KEY ([Id])
        );
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119181228_AddOrganizationPermissionsAndMasterData'
    )
    BEGIN
        CREATE TABLE [stihydra_bal].[PermissionMasters] (
            [Code] nvarchar(60) NOT NULL,
            [Name] nvarchar(100) NOT NULL,
            [Description] nvarchar(300) NOT NULL,
            CONSTRAINT [PK_PermissionMasters] PRIMARY KEY ([Code])
        );
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119181228_AddOrganizationPermissionsAndMasterData'
    )
    BEGIN
        CREATE TABLE [stihydra_bal].[OrganizationRolePermissions] (
            [Id] uniqueidentifier NOT NULL,
            [RoleMasterId] uniqueidentifier NOT NULL,
            [PermissionCode] nvarchar(60) NOT NULL,
            [IsGranted] bit NOT NULL,
            [OrganizationId] uniqueidentifier NOT NULL,
            [CreatedOn] datetime2 NOT NULL,
            [CreatedBy] nvarchar(450) NOT NULL,
            [ModifiedOn] datetime2 NULL,
            CONSTRAINT [PK_OrganizationRolePermissions] PRIMARY KEY ([Id]),
            CONSTRAINT [FK_OrganizationRolePermissions_PermissionMasters_PermissionCode] FOREIGN KEY ([PermissionCode]) REFERENCES [stihydra_bal].[PermissionMasters] ([Code]) ON DELETE NO ACTION,
            CONSTRAINT [FK_OrganizationRolePermissions_RoleMasters_RoleMasterId] FOREIGN KEY ([RoleMasterId]) REFERENCES [stihydra_bal].[RoleMasters] ([Id]) ON DELETE NO ACTION
        );
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119181228_AddOrganizationPermissionsAndMasterData'
    )
    BEGIN
        IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Code', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[stihydra_bal].[PermissionMasters]'))
            SET IDENTITY_INSERT [stihydra_bal].[PermissionMasters] ON;
        EXEC(N'INSERT INTO [stihydra_bal].[PermissionMasters] ([Code], [Description], [Name])
        VALUES (N''complaints.view-all'', N''View complaints submitted by any member.'', N''View all complaints''),
        (N''departments.manage'', N''Create and manage organization departments.'', N''Manage departments''),
        (N''ledger.manage'', N''Post and review petty cash entries.'', N''Manage petty cash''),
        (N''maintenance.bills.create'', N''Create billing periods and maintenance bills.'', N''Create maintenance bills''),
        (N''maintenance.manage'', N''Create maintenance bills and review payments.'', N''Manage maintenance''),
        (N''maintenance.payments.review'', N''Confirm or reject maintenance payments.'', N''Review maintenance payments''),
        (N''master-data.manage'', N''Configure organization-specific categories, statuses, and unit types.'', N''Manage master data''),
        (N''meetings.manage'', N''Create, edit, and publish meetings.'', N''Manage meetings''),
        (N''members.manage'', N''Create, assign, and deactivate organization members.'', N''Manage members''),
        (N''organization.settings.manage'', N''Edit organization profile and billing settings.'', N''Manage organization profile''),
        (N''requests.review'', N''Approve or reject organization requests.'', N''Review requests''),
        (N''requests.view-all'', N''View requests submitted by any member.'', N''View all requests''),
        (N''roles.permissions.manage'', N''Create organization roles and configure their permissions.'', N''Manage roles and permissions''),
        (N''suggestions.view-all'', N''View suggestions submitted by any member.'', N''View all suggestions''),
        (N''units.manage'', N''Create and manage organization units.'', N''Manage homes and units''),
        (N''work.manage'', N''Create and manage organization work items.'', N''Manage work'')');
        IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Code', N'Description', N'Name') AND [object_id] = OBJECT_ID(N'[stihydra_bal].[PermissionMasters]'))
            SET IDENTITY_INSERT [stihydra_bal].[PermissionMasters] OFF;
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119181228_AddOrganizationPermissionsAndMasterData'
    )
    BEGIN
        EXEC(N'UPDATE [stihydra_bal].[RoleMasters] SET [OrganizationId] = NULL
        WHERE [Id] = ''201e5e6f-f11c-4095-8ac3-ae906c70e99c'';
        SELECT @@ROWCOUNT');
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119181228_AddOrganizationPermissionsAndMasterData'
    )
    BEGIN
        EXEC(N'UPDATE [stihydra_bal].[RoleMasters] SET [OrganizationId] = NULL
        WHERE [Id] = ''5cbf41e5-eeba-4a2d-bbfd-5fb6a3b8c81d'';
        SELECT @@ROWCOUNT');
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119181228_AddOrganizationPermissionsAndMasterData'
    )
    BEGIN
        EXEC(N'UPDATE [stihydra_bal].[RoleMasters] SET [OrganizationId] = NULL
        WHERE [Id] = ''70253f86-5fb7-43ce-b176-50c5d12d53a4'';
        SELECT @@ROWCOUNT');
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119181228_AddOrganizationPermissionsAndMasterData'
    )
    BEGIN
        EXEC(N'UPDATE [stihydra_bal].[RoleMasters] SET [OrganizationId] = NULL
        WHERE [Id] = ''b2d26df0-05cb-4da9-b7f2-4aa3b492d4a0'';
        SELECT @@ROWCOUNT');
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119181228_AddOrganizationPermissionsAndMasterData'
    )
    BEGIN
        EXEC(N'UPDATE [stihydra_bal].[RoleMasters] SET [OrganizationId] = NULL
        WHERE [Id] = ''b811b5fd-df5b-4d18-8800-cc4ea162cb5c'';
        SELECT @@ROWCOUNT');
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119181228_AddOrganizationPermissionsAndMasterData'
    )
    BEGIN
        EXEC(N'UPDATE [stihydra_bal].[RoleMasters] SET [OrganizationId] = NULL
        WHERE [Id] = ''c34d1c9a-5747-46e6-9d6d-19b0f5741901'';
        SELECT @@ROWCOUNT');
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119181228_AddOrganizationPermissionsAndMasterData'
    )
    BEGIN
        EXEC(N'UPDATE [stihydra_bal].[RoleMasters] SET [OrganizationId] = NULL
        WHERE [Id] = ''da88bbf0-4777-4e81-9a65-1c8634bb4071'';
        SELECT @@ROWCOUNT');
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119181228_AddOrganizationPermissionsAndMasterData'
    )
    BEGIN
        EXEC(N'CREATE UNIQUE INDEX [IX_RoleMasters_OrganizationId_Code] ON [stihydra_bal].[RoleMasters] ([OrganizationId], [Code]) WHERE [OrganizationId] IS NOT NULL');
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119181228_AddOrganizationPermissionsAndMasterData'
    )
    BEGIN
        CREATE UNIQUE INDEX [IX_OrganizationMasterValues_OrganizationId_TypeCode_Code] ON [stihydra_bal].[OrganizationMasterValues] ([OrganizationId], [TypeCode], [Code]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119181228_AddOrganizationPermissionsAndMasterData'
    )
    BEGIN
        CREATE UNIQUE INDEX [IX_OrganizationRolePermissions_OrganizationId_RoleMasterId_PermissionCode] ON [stihydra_bal].[OrganizationRolePermissions] ([OrganizationId], [RoleMasterId], [PermissionCode]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119181228_AddOrganizationPermissionsAndMasterData'
    )
    BEGIN
        CREATE INDEX [IX_OrganizationRolePermissions_PermissionCode] ON [stihydra_bal].[OrganizationRolePermissions] ([PermissionCode]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119181228_AddOrganizationPermissionsAndMasterData'
    )
    BEGIN
        CREATE INDEX [IX_OrganizationRolePermissions_RoleMasterId] ON [stihydra_bal].[OrganizationRolePermissions] ([RoleMasterId]);
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119181228_AddOrganizationPermissionsAndMasterData'
    )
    BEGIN
        ALTER TABLE [stihydra_bal].[RoleMasters] ADD CONSTRAINT [FK_RoleMasters_Organizations_OrganizationId] FOREIGN KEY ([OrganizationId]) REFERENCES [stihydra_bal].[Organizations] ([Id]) ON DELETE CASCADE;
    END;

    IF NOT EXISTS (
        SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261119181228_AddOrganizationPermissionsAndMasterData'
    )
    BEGIN
        INSERT INTO [stihydra_bal].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
        VALUES (N'20261119181228_AddOrganizationPermissionsAndMasterData', N'10.0.15');
    END;

    COMMIT;
    GO

    BEGIN TRANSACTION;
    IF NOT EXISTS (
        SELECT 1 FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261120162020_RenameResidentRoleToHouseholder'
    )
    BEGIN
        UPDATE [stihydra_bal].[RoleMasters]
        SET [Name] = N'Householder'
        WHERE [Id] = '201e5e6f-f11c-4095-8ac3-ae906c70e99c'
            AND [Code] = N'Resident'
            AND [OrganizationId] IS NULL;

        INSERT INTO [stihydra_bal].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
        VALUES (N'20261120162020_RenameResidentRoleToHouseholder', N'10.0.15');
    END;

    COMMIT;
    GO

    BEGIN TRANSACTION;
    IF NOT EXISTS (
        SELECT 1 FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261120220000_AddOrganizationBuilderOwnership'
    )
    BEGIN
        ALTER TABLE [stihydra_bal].[Organizations]
            ADD [BuilderUserId] nvarchar(450) NULL;

        CREATE INDEX [IX_Organizations_BuilderUserId]
            ON [stihydra_bal].[Organizations] ([BuilderUserId]);

        INSERT INTO [stihydra_bal].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
        VALUES (N'20261120220000_AddOrganizationBuilderOwnership', N'10.0.15');
    END;

    COMMIT;
    GO

    BEGIN TRANSACTION;
    IF NOT EXISTS (
        SELECT 1 FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261120233000_AssignHouseholderRoleToOrganizationMembers'
    )
    BEGIN
        INSERT INTO [stihydra_bal].[OrganizationMemberships]
            ([Id], [UserId], [RoleMasterId], [IsActive], [OrganizationId], [CreatedOn], [CreatedBy], [ModifiedOn])
        SELECT
            NEWID(),
            membership.[UserId],
            householder.[Id],
            CONVERT(bit, MAX(CONVERT(int, membership.[IsActive]))),
            membership.[OrganizationId],
            MIN(membership.[CreatedOn]),
            N'SystemMigration',
            NULL
        FROM [stihydra_bal].[OrganizationMemberships] AS membership
        CROSS JOIN [stihydra_bal].[RoleMasters] AS householder
        WHERE householder.[OrganizationId] IS NULL
            AND householder.[Code] = N'Resident'
            AND householder.[IsActive] = 1
        GROUP BY membership.[OrganizationId], membership.[UserId], householder.[Id]
        HAVING NOT EXISTS (
            SELECT 1
            FROM [stihydra_bal].[OrganizationMemberships] AS existing
            WHERE existing.[OrganizationId] = membership.[OrganizationId]
                AND existing.[UserId] = membership.[UserId]
                AND existing.[RoleMasterId] = householder.[Id]
        );

        INSERT INTO [stihydra_bal].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
        VALUES (N'20261120233000_AssignHouseholderRoleToOrganizationMembers', N'10.0.15');
    END;

    COMMIT;
    GO

    BEGIN TRANSACTION;
    IF NOT EXISTS (
        SELECT 1 FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261121004300_AddHouseUnitMembers'
    )
    BEGIN
        IF OBJECT_ID(N'[stihydra_bal].[HouseUnitMembers]', N'U') IS NULL
        BEGIN
            CREATE TABLE [stihydra_bal].[HouseUnitMembers] (
                [Id] uniqueidentifier NOT NULL,
                [HouseUnitId] uniqueidentifier NOT NULL,
                [UserId] nvarchar(450) NOT NULL,
                [IsPrimary] bit NOT NULL,
                [OrganizationId] uniqueidentifier NOT NULL,
                [CreatedOn] datetime2 NOT NULL,
                [CreatedBy] nvarchar(450) NOT NULL,
                [ModifiedOn] datetime2 NULL,
                CONSTRAINT [PK_HouseUnitMembers] PRIMARY KEY ([Id]),
                CONSTRAINT [FK_HouseUnitMembers_HouseUnits_HouseUnitId]
                    FOREIGN KEY ([HouseUnitId]) REFERENCES [stihydra_bal].[HouseUnits] ([Id]) ON DELETE CASCADE
            );
        END;

        IF NOT EXISTS (
            SELECT 1 FROM sys.indexes
            WHERE [name] = N'IX_HouseUnitMembers_OrganizationId_HouseUnitId_UserId'
                AND [object_id] = OBJECT_ID(N'[stihydra_bal].[HouseUnitMembers]')
        )
            CREATE UNIQUE INDEX [IX_HouseUnitMembers_OrganizationId_HouseUnitId_UserId]
                ON [stihydra_bal].[HouseUnitMembers] ([OrganizationId], [HouseUnitId], [UserId]);

        IF NOT EXISTS (
            SELECT 1 FROM sys.indexes
            WHERE [name] = N'IX_HouseUnitMembers_OrganizationId_UserId'
                AND [object_id] = OBJECT_ID(N'[stihydra_bal].[HouseUnitMembers]')
        )
            CREATE INDEX [IX_HouseUnitMembers_OrganizationId_UserId]
                ON [stihydra_bal].[HouseUnitMembers] ([OrganizationId], [UserId]);

        INSERT INTO [stihydra_bal].[HouseUnitMembers]
            ([Id], [OrganizationId], [HouseUnitId], [UserId], [IsPrimary], [CreatedOn], [CreatedBy], [ModifiedOn])
        SELECT NEWID(), [OrganizationId], [Id], [ResidentUserId], CONVERT(bit, 1),
            [CreatedOn], [CreatedBy], NULL
        FROM [stihydra_bal].[HouseUnits] AS units
        WHERE [ResidentUserId] IS NOT NULL
            AND NOT EXISTS (
                SELECT 1
                FROM [stihydra_bal].[HouseUnitMembers] AS members
                WHERE members.[OrganizationId] = units.[OrganizationId]
                    AND members.[HouseUnitId] = units.[Id]
                    AND members.[UserId] = units.[ResidentUserId]
            );

        INSERT INTO [stihydra_bal].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
        VALUES (N'20261121004300_AddHouseUnitMembers', N'10.0.15');
    END;

    COMMIT;
    GO

    BEGIN TRANSACTION;
    IF NOT EXISTS (
        SELECT 1 FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261121135306_AddOrganizationLogo'
    )
    BEGIN
        IF COL_LENGTH(N'stihydra_bal.Organizations', N'LogoPath') IS NULL
            ALTER TABLE [stihydra_bal].[Organizations] ADD [LogoPath] nvarchar(300) NULL;

        IF OBJECT_ID(N'[stihydra_bal].[HouseUnitMembers]', N'U') IS NOT NULL
        AND NOT EXISTS (
                SELECT 1 FROM sys.indexes
                WHERE [name] = N'IX_HouseUnitMembers_HouseUnitId'
                    AND [object_id] = OBJECT_ID(N'[stihydra_bal].[HouseUnitMembers]')
            )
            CREATE INDEX [IX_HouseUnitMembers_HouseUnitId]
                ON [stihydra_bal].[HouseUnitMembers] ([HouseUnitId]);

        INSERT INTO [stihydra_bal].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
        VALUES (N'20261121135306_AddOrganizationLogo', N'10.0.15');
    END;

    COMMIT;
    GO

    BEGIN TRANSACTION;
    IF NOT EXISTS (
        SELECT 1 FROM [stihydra_bal].[__EFMigrationsHistory]
        WHERE [MigrationId] = N'20261124184332_AddErrorTickets'
    )
    BEGIN
        IF OBJECT_ID(N'[stihydra_bal].[ErrorTickets]', N'U') IS NULL
        BEGIN
            CREATE TABLE [stihydra_bal].[ErrorTickets] (
                [Id] uniqueidentifier NOT NULL,
                [TicketNumber] nvarchar(40) NOT NULL,
                [ReporterUserId] nvarchar(450) NULL,
                [ReporterEmail] nvarchar(256) NULL,
                [OrganizationId] uniqueidentifier NULL,
                [OrganizationName] nvarchar(160) NULL,
                [Path] nvarchar(2000) NOT NULL,
                [ExceptionType] nvarchar(300) NOT NULL,
                [ErrorMessage] nvarchar(4000) NOT NULL,
                [StackTrace] nvarchar(max) NULL,
                [Status] nvarchar(24) NOT NULL,
                [StatusMessage] nvarchar(2000) NULL,
                [UpdatedByUserId] nvarchar(450) NULL,
                [CreatedOn] datetime2 NOT NULL,
                [UpdatedOn] datetime2 NULL,
                CONSTRAINT [PK_ErrorTickets] PRIMARY KEY ([Id])
            );
        END;

        IF NOT EXISTS (
            SELECT 1 FROM sys.indexes
            WHERE [name] = N'IX_ErrorTickets_TicketNumber'
                AND [object_id] = OBJECT_ID(N'[stihydra_bal].[ErrorTickets]')
        )
            CREATE UNIQUE INDEX [IX_ErrorTickets_TicketNumber]
                ON [stihydra_bal].[ErrorTickets] ([TicketNumber]);

        IF NOT EXISTS (
            SELECT 1 FROM sys.indexes
            WHERE [name] = N'IX_ErrorTickets_Status_CreatedOn'
                AND [object_id] = OBJECT_ID(N'[stihydra_bal].[ErrorTickets]')
        )
            CREATE INDEX [IX_ErrorTickets_Status_CreatedOn]
                ON [stihydra_bal].[ErrorTickets] ([Status], [CreatedOn]);

        INSERT INTO [stihydra_bal].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
        VALUES (N'20261124184332_AddErrorTickets', N'10.0.15');
    END;

    COMMIT;
    GO

