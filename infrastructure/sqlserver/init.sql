-- ============================================================
-- Casino Atlantic City — Script de Base de Datos
-- SQL Server
-- ============================================================
USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'CasinoDB')
BEGIN
    CREATE DATABASE CasinoAtlanticCityDB;
END
GO

USE CasinoAtlanticCityDB;
GO

-- ─────────────────────────────────────────
-- USUARIOS
-- ─────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Usuarios' AND xtype='U')
BEGIN
    CREATE TABLE Usuarios (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        Email       NVARCHAR(150) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(500) NOT NULL,
        Nombre      NVARCHAR(200) NOT NULL,
        Rol         NVARCHAR(50) NOT NULL DEFAULT 'Operador', -- Admin, Operador
        Activo      BIT NOT NULL DEFAULT 1,
        FechaCreacion DATETIME2 NOT NULL DEFAULT GETUTCDATE()
    );
END
GO

-- ─────────────────────────────────────────
-- REFRESH TOKENS
-- ─────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='RefreshTokens' AND xtype='U')
BEGIN
    CREATE TABLE RefreshTokens (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        UsuarioId   INT NOT NULL REFERENCES Usuarios(Id),
        Token       NVARCHAR(500) NOT NULL,
        FechaExpiracion DATETIME2 NOT NULL,
        Revocado    BIT NOT NULL DEFAULT 0,
        FechaCreacion DATETIME2 NOT NULL DEFAULT GETUTCDATE()
    );
END
GO

-- ─────────────────────────────────────────
-- CARGA ARCHIVO (Trazabilidad principal)
-- ─────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='CargaArchivo' AND xtype='U')
BEGIN
    CREATE TABLE CargaArchivo (
        Id              INT IDENTITY(1,1) PRIMARY KEY,
        NombreArchivo   NVARCHAR(200) NOT NULL,
        RutaSeaweed     NVARCHAR(500) NULL,
        Usuario         NVARCHAR(150) NOT NULL,
        UsuarioId       INT NOT NULL REFERENCES Usuarios(Id),
        Periodo         NVARCHAR(20) NOT NULL,   -- ej: "2026-08"
        Estado          NVARCHAR(50) NOT NULL DEFAULT 'Pendiente',
        -- Pendiente | En proceso | Cargado | Finalizado | Notificado | Rechazado | Bloqueado
        TotalRegistros  INT NULL,
        RegistrosOk     INT NULL,
        RegistrosFallidos INT NULL,
        FechaRegistro   DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        FechaInicioProceso DATETIME2 NULL,
        FechaFin        DATETIME2 NULL,
        MensajeError    NVARCHAR(MAX) NULL
    );
END
GO

-- ─────────────────────────────────────────
-- DATA PROCESADA (Registros del Excel)
-- ─────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='DataProcesada' AND xtype='U')
BEGIN
    CREATE TABLE DataProcesada (
        Id              INT IDENTITY(1,1) PRIMARY KEY,
        CargaArchivoId  INT NOT NULL REFERENCES CargaArchivo(Id),
        CodigoProducto  NVARCHAR(100) NOT NULL,
        NombreProducto  NVARCHAR(300) NOT NULL DEFAULT 'Sin nombre',
        Descripcion     NVARCHAR(MAX) NULL,
        Precio          DECIMAL(18,2) NOT NULL DEFAULT 0,
        Cantidad        INT NOT NULL DEFAULT 0,
        Categoria       NVARCHAR(100) NOT NULL DEFAULT 'Sin categoría',
        Periodo         NVARCHAR(20) NOT NULL,
        FechaRegistro   DATETIME2 NOT NULL DEFAULT GETUTCDATE()
    );
END
GO

-- ─────────────────────────────────────────
-- AUDITORIA DE FALLIDOS
-- ─────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='AuditoriaFallidos' AND xtype='U')
BEGIN
    CREATE TABLE AuditoriaFallidos (
        Id              INT IDENTITY(1,1) PRIMARY KEY,
        CargaArchivoId  INT NOT NULL REFERENCES CargaArchivo(Id),
        NumeroFila      INT NULL,
        CodigoProducto  NVARCHAR(100) NULL,
        MotivoFallo     NVARCHAR(500) NOT NULL,
        -- 'Duplicado', 'Periodo bloqueado', 'Periodo rechazado', 'Validación', etc.
        DatosOriginales NVARCHAR(MAX) NULL,  -- JSON con la fila original
        FechaRegistro   DATETIME2 NOT NULL DEFAULT GETUTCDATE()
    );
END
GO

-- ─────────────────────────────────────────
-- ÍNDICES
-- ─────────────────────────────────────────
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_CargaArchivo_Periodo')
    CREATE INDEX IX_CargaArchivo_Periodo ON CargaArchivo(Periodo);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_CargaArchivo_Estado')
    CREATE INDEX IX_CargaArchivo_Estado ON CargaArchivo(Estado);
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_DataProcesada_CodigoProducto')
    CREATE INDEX IX_DataProcesada_CodigoProducto ON DataProcesada(CodigoProducto);
GO

-- ─────────────────────────────────────────
-- STORED PROCEDURES
-- ─────────────────────────────────────────

-- SP: Obtener cargas por usuario
CREATE OR ALTER PROCEDURE sp_GetCargasByUsuario
    @UsuarioId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        c.Id, c.NombreArchivo, c.Usuario, c.Periodo,
        c.Estado, c.TotalRegistros, c.RegistrosOk,
        c.RegistrosFallidos, c.FechaRegistro, c.FechaFin
    FROM CargaArchivo c
    WHERE c.UsuarioId = @UsuarioId
    ORDER BY c.FechaRegistro DESC;
END
GO

-- SP: Verificar duplicidad de periodo
CREATE OR ALTER PROCEDURE sp_VerificarPeriodo
    @Periodo NVARCHAR(20),
    @Estado NVARCHAR(50) OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP 1 @Estado = Estado
    FROM CargaArchivo
    WHERE Periodo = @Periodo
      AND Estado IN ('Cargado','Finalizado','Notificado','Pendiente','En proceso')
    ORDER BY FechaRegistro DESC;
END
GO

-- SP: Actualizar estado de carga
CREATE OR ALTER PROCEDURE sp_ActualizarEstadoCarga
    @Id     INT,
    @Estado NVARCHAR(50),
    @FechaFin DATETIME2 = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE CargaArchivo
    SET Estado = @Estado,
        FechaFin = CASE WHEN @Estado IN ('Finalizado','Notificado','Rechazado') THEN ISNULL(@FechaFin, GETUTCDATE()) ELSE FechaFin END,
        FechaInicioProceso = CASE WHEN @Estado = 'En proceso' THEN GETUTCDATE() ELSE FechaInicioProceso END
    WHERE Id = @Id;
END
GO

-- SP: Insertar data procesada (bulk)
CREATE OR ALTER PROCEDURE sp_InsertarDataProcesada
    @CargaArchivoId INT,
    @CodigoProducto NVARCHAR(100),
    @NombreProducto NVARCHAR(300),
    @Descripcion    NVARCHAR(MAX),
    @Precio         DECIMAL(18,2),
    @Cantidad       INT,
    @Categoria      NVARCHAR(100),
    @Periodo        NVARCHAR(20)
AS
BEGIN
    SET NOCOUNT ON;
    -- Verificar duplicado por CodigoProducto
    IF EXISTS (SELECT 1 FROM DataProcesada WHERE CodigoProducto = @CodigoProducto)
    BEGIN
        SELECT 0 AS Insertado, 'Existente' AS Motivo;
        RETURN;
    END
    INSERT INTO DataProcesada (CargaArchivoId, CodigoProducto, NombreProducto, Descripcion, Precio, Cantidad, Categoria, Periodo)
    VALUES (@CargaArchivoId, @CodigoProducto, @NombreProducto, @Descripcion, @Precio, @Cantidad, @Categoria, @Periodo);
    SELECT 1 AS Insertado, 'OK' AS Motivo;
END
GO


