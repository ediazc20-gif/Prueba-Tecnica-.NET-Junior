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

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201032743_InicialCrearTablas'
)
BEGIN
    CREATE TABLE [Asesores] (
        [Id] int NOT NULL IDENTITY,
        [CodigoUnico] nvarchar(20) NOT NULL,
        [Nombre] nvarchar(150) NOT NULL,
        [Nivel] int NOT NULL,
        [JefeInmediatoId] int NULL,
        CONSTRAINT [PK_Asesores] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Asesores_Asesores_JefeInmediatoId] FOREIGN KEY ([JefeInmediatoId]) REFERENCES [Asesores] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201032743_InicialCrearTablas'
)
BEGIN
    CREATE TABLE [Clientes] (
        [Id] int NOT NULL IDENTITY,
        [CodigoUnico] nvarchar(20) NOT NULL,
        [Nombre] nvarchar(150) NOT NULL,
        [Direccion] nvarchar(250) NOT NULL,
        [Telefono] nvarchar(30) NOT NULL,
        [Email] nvarchar(150) NOT NULL,
        [AsesorId] int NULL,
        CONSTRAINT [PK_Clientes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Clientes_Asesores_AsesorId] FOREIGN KEY ([AsesorId]) REFERENCES [Asesores] ([Id]) ON DELETE SET NULL
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201032743_InicialCrearTablas'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Asesores_CodigoUnico] ON [Asesores] ([CodigoUnico]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201032743_InicialCrearTablas'
)
BEGIN
    CREATE INDEX [IX_Asesores_JefeInmediatoId] ON [Asesores] ([JefeInmediatoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201032743_InicialCrearTablas'
)
BEGIN
    CREATE INDEX [IX_Clientes_AsesorId] ON [Clientes] ([AsesorId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201032743_InicialCrearTablas'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Clientes_CodigoUnico] ON [Clientes] ([CodigoUnico]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261201032743_InicialCrearTablas'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261201032743_InicialCrearTablas', N'8.0.11');
END;
GO

COMMIT;
GO

