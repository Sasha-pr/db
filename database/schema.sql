-- Структура базы «КомфортОтдых» для SQL Server.
-- Приложение создаёт эти таблицы само при запуске и заполняет их примерами.
-- Этот скрипт нужен, чтобы открыть структуру в SSMS. Повторный запуск безопасен.
IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217145004_InitialCreate'
)
BEGIN
    CREATE TABLE [AdminUsers] (
        [Id] int NOT NULL IDENTITY,
        [Login] nvarchar(60) NOT NULL,
        [PasswordHash] nvarchar(200) NOT NULL,
        [DisplayName] nvarchar(80) NOT NULL,
        CONSTRAINT [PK_AdminUsers] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217145004_InitialCreate'
)
BEGIN
    CREATE TABLE [Clients] (
        [Id] int NOT NULL IDENTITY,
        [FullName] nvarchar(120) NOT NULL,
        [Email] nvarchar(160) NOT NULL,
        [Phone] nvarchar(32) NOT NULL,
        [PassportNumber] nvarchar(32) NULL,
        [BirthDate] date NULL,
        [CreatedAt] datetimeoffset NOT NULL,
        CONSTRAINT [PK_Clients] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217145004_InitialCreate'
)
BEGIN
    CREATE TABLE [Countries] (
        [Id] int NOT NULL IDENTITY,
        [Name] nvarchar(80) NOT NULL,
        [Code] nvarchar(2) NOT NULL,
        [Description] nvarchar(500) NOT NULL,
        CONSTRAINT [PK_Countries] PRIMARY KEY ([Id])
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217145004_InitialCreate'
)
BEGIN
    CREATE TABLE [Tours] (
        [Id] int NOT NULL IDENTITY,
        [CountryId] int NOT NULL,
        [Title] nvarchar(140) NOT NULL,
        [City] nvarchar(80) NOT NULL,
        [Hotel] nvarchar(140) NOT NULL,
        [Description] nvarchar(2000) NOT NULL,
        [MealPlan] nvarchar(80) NOT NULL,
        [StartDate] date NOT NULL,
        [EndDate] date NOT NULL,
        [Price] decimal(12,2) NOT NULL,
        [SeatsTotal] int NOT NULL,
        [IsPublished] bit NOT NULL,
        CONSTRAINT [PK_Tours] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Tours_Countries_CountryId] FOREIGN KEY ([CountryId]) REFERENCES [Countries] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217145004_InitialCreate'
)
BEGIN
    CREATE TABLE [Bookings] (
        [Id] int NOT NULL IDENTITY,
        [ClientId] int NOT NULL,
        [TourId] int NOT NULL,
        [CreatedAt] datetimeoffset NOT NULL,
        [Persons] int NOT NULL,
        [TotalPrice] decimal(12,2) NOT NULL,
        [Status] nvarchar(20) NOT NULL,
        [Comment] nvarchar(500) NULL,
        CONSTRAINT [PK_Bookings] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Bookings_Clients_ClientId] FOREIGN KEY ([ClientId]) REFERENCES [Clients] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Bookings_Tours_TourId] FOREIGN KEY ([TourId]) REFERENCES [Tours] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217145004_InitialCreate'
)
BEGIN
    CREATE TABLE [Payments] (
        [Id] int NOT NULL IDENTITY,
        [BookingId] int NOT NULL,
        [Amount] decimal(12,2) NOT NULL,
        [Method] nvarchar(20) NOT NULL,
        [Status] nvarchar(20) NOT NULL,
        [PaidAt] datetimeoffset NOT NULL,
        [Note] nvarchar(300) NULL,
        CONSTRAINT [PK_Payments] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Payments_Bookings_BookingId] FOREIGN KEY ([BookingId]) REFERENCES [Bookings] ([Id]) ON DELETE NO ACTION
    );
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217145004_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_AdminUsers_Login] ON [AdminUsers] ([Login]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217145004_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Bookings_ClientId] ON [Bookings] ([ClientId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217145004_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Bookings_Status] ON [Bookings] ([Status]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217145004_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Bookings_TourId] ON [Bookings] ([TourId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217145004_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Clients_Email] ON [Clients] ([Email]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217145004_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Countries_Code] ON [Countries] ([Code]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217145004_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Countries_Name] ON [Countries] ([Name]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217145004_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Payments_BookingId] ON [Payments] ([BookingId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217145004_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Tours_CountryId] ON [Tours] ([CountryId]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217145004_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Tours_StartDate] ON [Tours] ([StartDate]);
END;

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261217145004_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261217145004_InitialCreate', N'10.0.16');
END;

COMMIT;
GO

