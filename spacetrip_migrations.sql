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
GO

CREATE TABLE [Activites] (
    [Id] int NOT NULL IDENTITY,
    [Nom] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Prix] decimal(18,2) NOT NULL,
    [Destination] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Activites] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Destinations] (
    [Id] int NOT NULL IDENTITY,
    [Nom] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Destinations] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Fusees] (
    [Id] int NOT NULL IDENTITY,
    [Nom] nvarchar(max) NOT NULL,
    [Capacite] int NOT NULL,
    [Prix] decimal(18,2) NOT NULL,
    CONSTRAINT [PK_Fusees] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Hotels] (
    [Id] int NOT NULL IDENTITY,
    [Nom] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Prix] decimal(18,2) NOT NULL,
    [Destination] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Hotels] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Reservations] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(max) NOT NULL,
    [DateReservation] datetime2 NOT NULL,
    [Statut] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Reservations] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Restaurants] (
    [Id] int NOT NULL IDENTITY,
    [Nom] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Destination] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Restaurants] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [Users] (
    [Id] int NOT NULL IDENTITY,
    [Nom] nvarchar(max) NOT NULL,
    [Email] nvarchar(max) NOT NULL,
    [MotDePasse] nvarchar(max) NOT NULL,
    [Role] nvarchar(max) NOT NULL,
    CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
);
GO

CREATE TABLE [ReservationItems] (
    [Id] int NOT NULL IDENTITY,
    [ResourceType] nvarchar(max) NOT NULL,
    [ResourceId] int NOT NULL,
    [ReservationId] int NOT NULL,
    CONSTRAINT [PK_ReservationItems] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ReservationItems_Reservations_ReservationId] FOREIGN KEY ([ReservationId]) REFERENCES [Reservations] ([Id]) ON DELETE CASCADE
);
GO

CREATE INDEX [IX_ReservationItems_ReservationId] ON [ReservationItems] ([ReservationId]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251222071025_InitialCreate', N'8.0.4');
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [Payments] (
    [Id] int NOT NULL IDENTITY,
    [ReservationId] int NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [TransactionId] nvarchar(max) NOT NULL,
    [PaymentDate] datetime2 NOT NULL,
    CONSTRAINT [PK_Payments] PRIMARY KEY ([Id])
);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251222084738_InitPayments', N'8.0.4');
GO

COMMIT;
GO

