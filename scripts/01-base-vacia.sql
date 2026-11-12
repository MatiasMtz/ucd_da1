-- Base vacía de UCD: crea la base y todas las tablas, sin datos.
-- Generado con: dotnet ef migrations script --idempotent --project src/UCD.Persistencia --startup-project src/UCD.Web
-- Registra las migraciones en __EFMigrationsHistory, así la aplicación no vuelve a aplicarlas al arrancar.
-- El usuario root lo crea la aplicación al arrancar si no existe.

IF DB_ID(N'UCD') IS NULL
BEGIN
    CREATE DATABASE [UCD];
END;
GO

USE [UCD];
GO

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
    WHERE [MigrationId] = N'20261106004828_Inicial'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261106004828_Inicial', N'8.0.33');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109234153_CatalogoTiposYUnidades'
)
BEGIN
    CREATE TABLE [Catalogo] (
        [Id] int NOT NULL IDENTITY,
        [Nombre] nvarchar(80) NOT NULL,
        [EstaEliminado] bit NOT NULL,
        CONSTRAINT [PK_Catalogo] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109234153_CatalogoTiposYUnidades'
)
BEGIN
    CREATE TABLE [TipoEquipamiento] (
        [Id] int NOT NULL IDENTITY,
        [Nombre] nvarchar(80) NOT NULL,
        [Descripcion] nvarchar(300) NULL,
        [DuracionMaximaDias] int NOT NULL,
        [AprobacionPrevia] bit NOT NULL,
        [Categoria] int NOT NULL,
        [Estado] int NOT NULL,
        [CatalogoId] int NOT NULL,
        CONSTRAINT [PK_TipoEquipamiento] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TipoEquipamiento_Catalogo_CatalogoId] FOREIGN KEY ([CatalogoId]) REFERENCES [Catalogo] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109234153_CatalogoTiposYUnidades'
)
BEGIN
    CREATE TABLE [UnidadFisica] (
        [Id] int NOT NULL IDENTITY,
        [Identificacion] nvarchar(8) NOT NULL,
        [Ubicacion] nvarchar(80) NOT NULL,
        [NumeroSerie] nvarchar(50) NULL,
        [Estado] int NOT NULL,
        [Observaciones] nvarchar(300) NULL,
        [TipoEquipamientoId] int NOT NULL,
        CONSTRAINT [PK_UnidadFisica] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_UnidadFisica_TipoEquipamiento_TipoEquipamientoId] FOREIGN KEY ([TipoEquipamientoId]) REFERENCES [TipoEquipamiento] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109234153_CatalogoTiposYUnidades'
)
BEGIN
    CREATE INDEX [IX_TipoEquipamiento_CatalogoId] ON [TipoEquipamiento] ([CatalogoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109234153_CatalogoTiposYUnidades'
)
BEGIN
    CREATE UNIQUE INDEX [IX_UnidadFisica_Identificacion] ON [UnidadFisica] ([Identificacion]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109234153_CatalogoTiposYUnidades'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_UnidadFisica_NumeroSerie] ON [UnidadFisica] ([NumeroSerie]) WHERE [NumeroSerie] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109234153_CatalogoTiposYUnidades'
)
BEGIN
    CREATE INDEX [IX_UnidadFisica_TipoEquipamientoId] ON [UnidadFisica] ([TipoEquipamientoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261109234153_CatalogoTiposYUnidades'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261109234153_CatalogoTiposYUnidades', N'8.0.33');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110010344_TiposUsuario'
)
BEGIN
    CREATE TABLE [TiposUsuario] (
        [Id] int NOT NULL IDENTITY,
        [MaxUnidadesPorCatalogo] int NOT NULL,
        [MaxPrestamosConcurrentes] int NOT NULL,
        [Descripcion] nvarchar(100) NULL,
        [Imagen] nvarchar(max) NULL,
        [Tipo] nvarchar(34) NOT NULL,
        CONSTRAINT [PK_TiposUsuario] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110010344_TiposUsuario'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261110010344_TiposUsuario', N'8.0.33');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110130235_Usuarios'
)
BEGIN
    CREATE TABLE [Usuarios] (
        [Id] int NOT NULL IDENTITY,
        [Dni] nvarchar(450) NOT NULL,
        [Nombre] nvarchar(max) NOT NULL,
        [Apellido] nvarchar(max) NOT NULL,
        [Email] nvarchar(450) NOT NULL,
        [Activo] bit NOT NULL,
        [TipoId] int NOT NULL,
        [DebeCambiarContraseña] bit NOT NULL,
        [Contraseña] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Usuarios] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Usuarios_TiposUsuario_TipoId] FOREIGN KEY ([TipoId]) REFERENCES [TiposUsuario] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110130235_Usuarios'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Usuarios_Dni] ON [Usuarios] ([Dni]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110130235_Usuarios'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Usuarios_Email] ON [Usuarios] ([Email]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110130235_Usuarios'
)
BEGIN
    CREATE INDEX [IX_Usuarios_TipoId] ON [Usuarios] ([TipoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110130235_Usuarios'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261110130235_Usuarios', N'8.0.33');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110133603_DescripcionTipoUsuarioRequerida'
)
BEGIN
    DECLARE @var0 sysname;
    SELECT @var0 = [d].[name]
    FROM [sys].[default_constraints] [d]
    INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
    WHERE ([d].[parent_object_id] = OBJECT_ID(N'[TiposUsuario]') AND [c].[name] = N'Descripcion');
    IF @var0 IS NOT NULL EXEC(N'ALTER TABLE [TiposUsuario] DROP CONSTRAINT [' + @var0 + '];');
    EXEC(N'UPDATE [TiposUsuario] SET [Descripcion] = N'''' WHERE [Descripcion] IS NULL');
    ALTER TABLE [TiposUsuario] ALTER COLUMN [Descripcion] nvarchar(100) NOT NULL;
    ALTER TABLE [TiposUsuario] ADD DEFAULT N'' FOR [Descripcion];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110133603_DescripcionTipoUsuarioRequerida'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261110133603_DescripcionTipoUsuarioRequerida', N'8.0.33');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110140240_RegistrosAuditoria'
)
BEGIN
    CREATE TABLE [RegistrosAuditoria] (
        [Id] int NOT NULL IDENTITY,
        [FechaHora] datetime2 NOT NULL,
        [EjecutorId] int NULL,
        [Accion] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_RegistrosAuditoria] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_RegistrosAuditoria_Usuarios_EjecutorId] FOREIGN KEY ([EjecutorId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110140240_RegistrosAuditoria'
)
BEGIN
    CREATE INDEX [IX_RegistrosAuditoria_EjecutorId] ON [RegistrosAuditoria] ([EjecutorId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261110140240_RegistrosAuditoria'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261110140240_RegistrosAuditoria', N'8.0.33');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111042921_Prestamos'
)
BEGIN
    CREATE TABLE [Prestamos] (
        [Id] int NOT NULL IDENTITY,
        [SolicitanteId] int NOT NULL,
        [TipoEquipamientoId] int NOT NULL,
        [Cantidad] int NOT NULL,
        [FechaInicio] datetime2 NOT NULL,
        [FechaEsperadaDevolucion] datetime2 NOT NULL,
        [Estado] nvarchar(20) NOT NULL,
        [ResolutorId] int NULL,
        [MotivoRechazo] nvarchar(max) NULL,
        CONSTRAINT [PK_Prestamos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Prestamos_TipoEquipamiento_TipoEquipamientoId] FOREIGN KEY ([TipoEquipamientoId]) REFERENCES [TipoEquipamiento] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Prestamos_Usuarios_ResolutorId] FOREIGN KEY ([ResolutorId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Prestamos_Usuarios_SolicitanteId] FOREIGN KEY ([SolicitanteId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111042921_Prestamos'
)
BEGIN
    CREATE TABLE [PrestamoUnidadFisica] (
        [PrestamoId] int NOT NULL,
        [UnidadesAsignadasId] int NOT NULL,
        CONSTRAINT [PK_PrestamoUnidadFisica] PRIMARY KEY ([PrestamoId], [UnidadesAsignadasId]),
        CONSTRAINT [FK_PrestamoUnidadFisica_Prestamos_PrestamoId] FOREIGN KEY ([PrestamoId]) REFERENCES [Prestamos] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_PrestamoUnidadFisica_UnidadFisica_UnidadesAsignadasId] FOREIGN KEY ([UnidadesAsignadasId]) REFERENCES [UnidadFisica] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111042921_Prestamos'
)
BEGIN
    CREATE INDEX [IX_Prestamos_ResolutorId] ON [Prestamos] ([ResolutorId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111042921_Prestamos'
)
BEGIN
    CREATE INDEX [IX_Prestamos_SolicitanteId] ON [Prestamos] ([SolicitanteId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111042921_Prestamos'
)
BEGIN
    CREATE INDEX [IX_Prestamos_TipoEquipamientoId] ON [Prestamos] ([TipoEquipamientoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111042921_Prestamos'
)
BEGIN
    CREATE INDEX [IX_PrestamoUnidadFisica_UnidadesAsignadasId] ON [PrestamoUnidadFisica] ([UnidadesAsignadasId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111042921_Prestamos'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261111042921_Prestamos', N'8.0.33');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111043511_UnidadesAsignadasSinCascada'
)
BEGIN
    ALTER TABLE [PrestamoUnidadFisica] DROP CONSTRAINT [FK_PrestamoUnidadFisica_Prestamos_PrestamoId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111043511_UnidadesAsignadasSinCascada'
)
BEGIN
    ALTER TABLE [PrestamoUnidadFisica] DROP CONSTRAINT [FK_PrestamoUnidadFisica_UnidadFisica_UnidadesAsignadasId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111043511_UnidadesAsignadasSinCascada'
)
BEGIN
    ALTER TABLE [PrestamoUnidadFisica] ADD CONSTRAINT [FK_PrestamoUnidadFisica_Prestamos_PrestamoId] FOREIGN KEY ([PrestamoId]) REFERENCES [Prestamos] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111043511_UnidadesAsignadasSinCascada'
)
BEGIN
    ALTER TABLE [PrestamoUnidadFisica] ADD CONSTRAINT [FK_PrestamoUnidadFisica_UnidadFisica_UnidadesAsignadasId] FOREIGN KEY ([UnidadesAsignadasId]) REFERENCES [UnidadFisica] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111043511_UnidadesAsignadasSinCascada'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261111043511_UnidadesAsignadasSinCascada', N'8.0.33');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111232356_TablaCatalogos'
)
BEGIN
    ALTER TABLE [TipoEquipamiento] DROP CONSTRAINT [FK_TipoEquipamiento_Catalogo_CatalogoId];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111232356_TablaCatalogos'
)
BEGIN
    ALTER TABLE [Catalogo] DROP CONSTRAINT [PK_Catalogo];
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111232356_TablaCatalogos'
)
BEGIN
    EXEC sp_rename N'[Catalogo]', N'Catalogos';
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111232356_TablaCatalogos'
)
BEGIN
    ALTER TABLE [Catalogos] ADD CONSTRAINT [PK_Catalogos] PRIMARY KEY ([Id]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111232356_TablaCatalogos'
)
BEGIN
    ALTER TABLE [TipoEquipamiento] ADD CONSTRAINT [FK_TipoEquipamiento_Catalogos_CatalogoId] FOREIGN KEY ([CatalogoId]) REFERENCES [Catalogos] ([Id]) ON DELETE NO ACTION;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111232356_TablaCatalogos'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261111232356_TablaCatalogos', N'8.0.33');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111235101_Devoluciones'
)
BEGIN
    CREATE TABLE [Devoluciones] (
        [Id] int NOT NULL IDENTITY,
        [PrestamoId] int NOT NULL,
        [RegistradorId] int NOT NULL,
        [FechaHora] datetime2 NOT NULL,
        CONSTRAINT [PK_Devoluciones] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Devoluciones_Prestamos_PrestamoId] FOREIGN KEY ([PrestamoId]) REFERENCES [Prestamos] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Devoluciones_Usuarios_RegistradorId] FOREIGN KEY ([RegistradorId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111235101_Devoluciones'
)
BEGIN
    CREATE TABLE [DetalleDevolucion] (
        [Id] int NOT NULL IDENTITY,
        [UnidadId] int NOT NULL,
        [Observaciones] nvarchar(300) NULL,
        [DevolucionId] int NOT NULL,
        CONSTRAINT [PK_DetalleDevolucion] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DetalleDevolucion_Devoluciones_DevolucionId] FOREIGN KEY ([DevolucionId]) REFERENCES [Devoluciones] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_DetalleDevolucion_UnidadFisica_UnidadId] FOREIGN KEY ([UnidadId]) REFERENCES [UnidadFisica] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111235101_Devoluciones'
)
BEGIN
    CREATE TABLE [CondicionDevolucion] (
        [Id] int NOT NULL IDENTITY,
        [DetalleDevolucionId] int NULL,
        [Tipo] nvarchar(34) NOT NULL,
        CONSTRAINT [PK_CondicionDevolucion] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_CondicionDevolucion_DetalleDevolucion_DetalleDevolucionId] FOREIGN KEY ([DetalleDevolucionId]) REFERENCES [DetalleDevolucion] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111235101_Devoluciones'
)
BEGIN
    EXEC(N'CREATE UNIQUE INDEX [IX_CondicionDevolucion_DetalleDevolucionId] ON [CondicionDevolucion] ([DetalleDevolucionId]) WHERE [DetalleDevolucionId] IS NOT NULL');
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111235101_Devoluciones'
)
BEGIN
    CREATE INDEX [IX_DetalleDevolucion_DevolucionId] ON [DetalleDevolucion] ([DevolucionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111235101_Devoluciones'
)
BEGIN
    CREATE INDEX [IX_DetalleDevolucion_UnidadId] ON [DetalleDevolucion] ([UnidadId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111235101_Devoluciones'
)
BEGIN
    CREATE INDEX [IX_Devoluciones_PrestamoId] ON [Devoluciones] ([PrestamoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111235101_Devoluciones'
)
BEGIN
    CREATE INDEX [IX_Devoluciones_RegistradorId] ON [Devoluciones] ([RegistradorId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261111235101_Devoluciones'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261111235101_Devoluciones', N'8.0.33');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112012337_Notificaciones'
)
BEGIN
    CREATE TABLE [Notificaciones] (
        [Id] int NOT NULL IDENTITY,
        [FechaHora] datetime2 NOT NULL,
        [PrestamoId] int NOT NULL,
        [Leida] bit NOT NULL,
        [Tipo] nvarchar(34) NOT NULL,
        CONSTRAINT [PK_Notificaciones] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Notificaciones_Prestamos_PrestamoId] FOREIGN KEY ([PrestamoId]) REFERENCES [Prestamos] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112012337_Notificaciones'
)
BEGIN
    CREATE INDEX [IX_Notificaciones_PrestamoId] ON [Notificaciones] ([PrestamoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112012337_Notificaciones'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261112012337_Notificaciones', N'8.0.33');
END;
GO

COMMIT;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112031908_Movimientos'
)
BEGIN
    CREATE TABLE [Movimientos] (
        [Id] int NOT NULL IDENTITY,
        [FechaHora] datetime2 NOT NULL,
        [Tipo] nvarchar(20) NOT NULL,
        [ResolutorId] int NULL,
        [PrestamoId] int NOT NULL,
        [UnidadId] int NULL,
        CONSTRAINT [PK_Movimientos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Movimientos_Prestamos_PrestamoId] FOREIGN KEY ([PrestamoId]) REFERENCES [Prestamos] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Movimientos_UnidadFisica_UnidadId] FOREIGN KEY ([UnidadId]) REFERENCES [UnidadFisica] ([Id]) ON DELETE NO ACTION,
        CONSTRAINT [FK_Movimientos_Usuarios_ResolutorId] FOREIGN KEY ([ResolutorId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112031908_Movimientos'
)
BEGIN
    CREATE INDEX [IX_Movimientos_PrestamoId] ON [Movimientos] ([PrestamoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112031908_Movimientos'
)
BEGIN
    CREATE INDEX [IX_Movimientos_ResolutorId] ON [Movimientos] ([ResolutorId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112031908_Movimientos'
)
BEGIN
    CREATE INDEX [IX_Movimientos_UnidadId] ON [Movimientos] ([UnidadId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261112031908_Movimientos'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261112031908_Movimientos', N'8.0.33');
END;
GO

COMMIT;
GO

