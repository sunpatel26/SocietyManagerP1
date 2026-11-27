BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121004300_AddHouseUnitMembers'
)
BEGIN
    CREATE TABLE [stihydra_bal].[HouseUnitMembers] (
        [Id] uniqueidentifier NOT NULL,
        [OrganizationId] uniqueidentifier NOT NULL,
        [HouseUnitId] uniqueidentifier NOT NULL,
        [UserId] nvarchar(450) NOT NULL,
        [IsPrimary] bit NOT NULL,
        [CreatedOn] datetime2 NOT NULL,
        [CreatedBy] nvarchar(450) NOT NULL,
        [ModifiedOn] datetime2 NULL,
        CONSTRAINT [PK_HouseUnitMembers] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_HouseUnitMembers_HouseUnits_HouseUnitId] FOREIGN KEY ([HouseUnitId]) REFERENCES [stihydra_bal].[HouseUnits] ([Id]) ON DELETE CASCADE
    );
END;

IF NOT EXISTS (
    SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121004300_AddHouseUnitMembers'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_HouseUnitMembers_OrganizationId_HouseUnitId_UserId] ON [stihydra_bal].[HouseUnitMembers] ([OrganizationId], [HouseUnitId], [UserId]) WHERE [OrganizationId] IS NOT NULL AND [HouseUnitId] IS NOT NULL AND [UserId] IS NOT NULL');
END;

IF NOT EXISTS (
    SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121004300_AddHouseUnitMembers'
)
BEGIN
    CREATE INDEX [IX_HouseUnitMembers_OrganizationId_UserId] ON [stihydra_bal].[HouseUnitMembers] ([OrganizationId], [UserId]);
END;

IF NOT EXISTS (
    SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121004300_AddHouseUnitMembers'
)
BEGIN
    INSERT INTO [stihydra_bal].[HouseUnitMembers]
        ([Id], [OrganizationId], [HouseUnitId], [UserId], [IsPrimary], [CreatedOn], [CreatedBy], [ModifiedOn])
    SELECT NEWID(), [OrganizationId], [Id], [ResidentUserId], CONVERT(bit, 1),
           [CreatedOn], [CreatedBy], NULL
    FROM [stihydra_bal].[HouseUnits]
    WHERE [ResidentUserId] IS NOT NULL;
END;

IF NOT EXISTS (
    SELECT * FROM [stihydra_bal].[__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261121004300_AddHouseUnitMembers'
)
BEGIN
    INSERT INTO [stihydra_bal].[__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261121004300_AddHouseUnitMembers', N'10.0.15');
END;

COMMIT;
GO

