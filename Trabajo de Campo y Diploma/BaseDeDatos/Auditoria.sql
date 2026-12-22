/* ============================================================
   AUDITORÍA - Carpinter Soft
   Crea las tablas, procedimientos y triggers de auditoría, y da de
   alta el formulario "Gestionar Auditoria" con su permiso.
   Se puede ejecutar más de una vez sin perder lo ya registrado.
   ============================================================ */
USE [MiBaseDeDatos];
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ---------- 1. TABLAS ----------
   No tienen claves foráneas a propósito: el historial tiene que
   sobrevivir aunque se elimine la orden o el usuario.
   La hora se toma con SYSDATETIME(), que lee el reloj de Windows. */
IF OBJECT_ID('dbo.Auditoria_Sesiones') IS NULL
CREATE TABLE dbo.Auditoria_Sesiones (
    id_auditoria_sesion INT IDENTITY(1,1) CONSTRAINT PK_Auditoria_Sesiones PRIMARY KEY,
    id_usuario  INT           NOT NULL,
    usuario     NVARCHAR(60)  NOT NULL,
    tipo_evento NVARCHAR(10)  NOT NULL CONSTRAINT CK_AudSesion_Evento CHECK (tipo_evento IN ('LOGIN', 'LOGOUT')),
    fecha_hora  DATETIME      NOT NULL CONSTRAINT DF_AudSesion_Fecha DEFAULT SYSDATETIME(),
    equipo      NVARCHAR(128) NOT NULL CONSTRAINT DF_AudSesion_Equipo DEFAULT ISNULL(HOST_NAME(), 'Desconocido')
);
GO
IF OBJECT_ID('dbo.Auditoria_Ordenes') IS NULL
CREATE TABLE dbo.Auditoria_Ordenes (
    id_auditoria_orden INT IDENTITY(1,1) CONSTRAINT PK_Auditoria_Ordenes PRIMARY KEY,
    OrdenFabricacionId INT           NOT NULL,
    tabla              NVARCHAR(10)  NOT NULL CONSTRAINT CK_AudOrden_Tabla CHECK (tabla IN ('Orden', 'Linea')),
    id_registro        INT           NOT NULL,
    accion             NVARCHAR(15)  NOT NULL CONSTRAINT CK_AudOrden_Accion CHECK (accion IN ('INICIAL', 'ALTA', 'MODIFICACION', 'BAJA')),
    campo              NVARCHAR(60)  NOT NULL,
    valor_anterior     NVARCHAR(MAX) NULL,
    valor_nuevo        NVARCHAR(MAX) NULL,
    id_usuario         INT           NULL,
    usuario            NVARCHAR(128) NOT NULL,
    fecha_hora         DATETIME      NOT NULL CONSTRAINT DF_AudOrden_Fecha DEFAULT SYSDATETIME()
);
GO

/* ---------- 2. PROCEDIMIENTOS ALMACENADOS ---------- */

-- Informa a la conexión qué usuario del sistema está operando.
CREATE OR ALTER PROCEDURE dbo.usp_EstablecerUsuarioAuditoria
    @id_usuario INT
AS
BEGIN
    SET NOCOUNT ON;
    EXEC sp_set_session_context @key = N'id_usuario', @value = @id_usuario;
END
GO

-- Registra un inicio (LOGIN) o cierre (LOGOUT) de sesión.
CREATE OR ALTER PROCEDURE dbo.usp_RegistrarSesion
    @id_usuario INT, @tipo_evento NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Auditoria_Sesiones (id_usuario, usuario, tipo_evento)
    SELECT id_usuario, ISNULL(usuario, ''), @tipo_evento
    FROM dbo.Usuarios WHERE id_usuario = @id_usuario;

    IF @@ROWCOUNT = 0
        THROW 50001, 'No se pudo registrar la sesión: el usuario no existe.', 1;
END
GO

-- Reporte de inicios y cierres de sesión.
CREATE OR ALTER PROCEDURE dbo.usp_ReporteSesiones
    @desde DATE, @hasta DATE, @id_usuario INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT fecha_hora, usuario, tipo_evento, equipo
    FROM dbo.Auditoria_Sesiones
    WHERE fecha_hora >= @desde AND fecha_hora < DATEADD(DAY, 1, @hasta)
      AND (@id_usuario IS NULL OR id_usuario = @id_usuario)
    ORDER BY id_auditoria_sesion DESC;
END
GO

-- Reporte de trazabilidad: del valor original a cada transformación.
CREATE OR ALTER PROCEDURE dbo.usp_ReporteOrdenes
    @desde DATE, @hasta DATE, @id_orden INT = NULL, @id_usuario INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SELECT a.fecha_hora, a.usuario, a.OrdenFabricacionId, a.accion, a.tabla, a.id_registro, a.campo,
           a.valor_anterior + ISNULL(' - ' + COALESCE(ca.nombre, pa.descripcion, ua.usuario), '') AS valor_anterior,
           a.valor_nuevo    + ISNULL(' - ' + COALESCE(cn.nombre, pn.descripcion, un.usuario), '') AS valor_nuevo
    FROM dbo.Auditoria_Ordenes a
    -- Agrega el nombre actual al lado de cada código, para que se entienda.
    LEFT JOIN dbo.Clientes  ca ON a.campo = 'ClienteId'  AND ca.id_cliente = TRY_CONVERT(INT, a.valor_anterior)
    LEFT JOIN dbo.Clientes  cn ON a.campo = 'ClienteId'  AND cn.id_cliente = TRY_CONVERT(INT, a.valor_nuevo)
    LEFT JOIN dbo.Productos pa ON a.campo = 'ProductoId' AND pa.ProductoId = TRY_CONVERT(INT, a.valor_anterior)
    LEFT JOIN dbo.Productos pn ON a.campo = 'ProductoId' AND pn.ProductoId = TRY_CONVERT(INT, a.valor_nuevo)
    LEFT JOIN dbo.Usuarios  ua ON a.campo = 'UsuarioId'  AND ua.id_usuario = TRY_CONVERT(INT, a.valor_anterior)
    LEFT JOIN dbo.Usuarios  un ON a.campo = 'UsuarioId'  AND un.id_usuario = TRY_CONVERT(INT, a.valor_nuevo)
    WHERE a.fecha_hora >= @desde AND a.fecha_hora < DATEADD(DAY, 1, @hasta)
      AND (@id_orden IS NULL OR a.OrdenFabricacionId = @id_orden)
      AND (@id_usuario IS NULL OR a.id_usuario = @id_usuario)
    ORDER BY a.id_auditoria_orden;
END
GO

/* ---------- 3. SITUACIÓN INICIAL ----------
   Guarda cómo estaban las órdenes que ya existían antes de la auditoría. */
IF OBJECT_ID('dbo.trg_Auditoria_Orden') IS NULL
BEGIN
    INSERT INTO dbo.Auditoria_Ordenes (OrdenFabricacionId, tabla, id_registro, accion, campo, valor_nuevo, usuario)
    SELECT o.OrdenFabricacionId, 'Orden', o.OrdenFabricacionId, 'INICIAL', v.campo, v.valor, SUSER_SNAME()
    FROM dbo.Orden_de_Fabricaciones o
    CROSS APPLY (VALUES
        ('Fecha', CONVERT(NVARCHAR(MAX), o.Fecha, 120)),
        ('UsuarioId', CONVERT(NVARCHAR(MAX), o.UsuarioId)),
        ('ClienteId', CONVERT(NVARCHAR(MAX), o.ClienteId)),
        ('descripcion', o.descripcion),
        ('estado', o.estado)) v (campo, valor)
    WHERE v.valor IS NOT NULL;

    INSERT INTO dbo.Auditoria_Ordenes (OrdenFabricacionId, tabla, id_registro, accion, campo, valor_nuevo, usuario)
    SELECT l.OrdenFabricacionId, 'Linea', l.LineaOrdenFabricacionId, 'INICIAL', v.campo, v.valor, SUSER_SNAME()
    FROM dbo.Linea_Orden_de_Fabricaciones l
    CROSS APPLY (VALUES
        ('ProductoId', CONVERT(NVARCHAR(MAX), l.ProductoId)),
        ('Cantidad', CONVERT(NVARCHAR(MAX), l.Cantidad))) v (campo, valor);
END
GO

/* ---------- 4. TRIGGERS ----------
   Una fila por cada campo que cambió. Si la operación no viene del
   sistema, se registra el usuario de SQL Server. */
CREATE OR ALTER TRIGGER dbo.trg_Auditoria_Orden ON dbo.Orden_de_Fabricaciones
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @id INT = CONVERT(INT, SESSION_CONTEXT(N'id_usuario'));
    DECLARE @usuario NVARCHAR(128) =
        ISNULL((SELECT usuario FROM dbo.Usuarios WHERE id_usuario = @id), SUSER_SNAME());

    INSERT INTO dbo.Auditoria_Ordenes (OrdenFabricacionId, tabla, id_registro, accion,
                                       campo, valor_anterior, valor_nuevo, id_usuario, usuario)
    SELECT ISNULL(i.OrdenFabricacionId, d.OrdenFabricacionId), 'Orden',
           ISNULL(i.OrdenFabricacionId, d.OrdenFabricacionId),
           CASE WHEN d.OrdenFabricacionId IS NULL THEN 'ALTA'
                WHEN i.OrdenFabricacionId IS NULL THEN 'BAJA'
                ELSE 'MODIFICACION' END,
           v.campo, v.anterior, v.nuevo, @id, @usuario
    FROM inserted i
    FULL JOIN deleted d ON d.OrdenFabricacionId = i.OrdenFabricacionId
    CROSS APPLY (VALUES
        ('Fecha', CONVERT(NVARCHAR(MAX), d.Fecha, 120), CONVERT(NVARCHAR(MAX), i.Fecha, 120)),
        ('UsuarioId', CONVERT(NVARCHAR(MAX), d.UsuarioId), CONVERT(NVARCHAR(MAX), i.UsuarioId)),
        ('ClienteId', CONVERT(NVARCHAR(MAX), d.ClienteId), CONVERT(NVARCHAR(MAX), i.ClienteId)),
        ('descripcion', d.descripcion, i.descripcion),
        ('estado', d.estado, i.estado)) v (campo, anterior, nuevo)
    WHERE EXISTS (SELECT v.anterior EXCEPT SELECT v.nuevo);
END
GO

CREATE OR ALTER TRIGGER dbo.trg_Auditoria_Linea_Orden ON dbo.Linea_Orden_de_Fabricaciones
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @id INT = CONVERT(INT, SESSION_CONTEXT(N'id_usuario'));
    DECLARE @usuario NVARCHAR(128) =
        ISNULL((SELECT usuario FROM dbo.Usuarios WHERE id_usuario = @id), SUSER_SNAME());

    INSERT INTO dbo.Auditoria_Ordenes (OrdenFabricacionId, tabla, id_registro, accion,
                                       campo, valor_anterior, valor_nuevo, id_usuario, usuario)
    SELECT ISNULL(i.OrdenFabricacionId, d.OrdenFabricacionId), 'Linea',
           ISNULL(i.LineaOrdenFabricacionId, d.LineaOrdenFabricacionId),
           CASE WHEN d.LineaOrdenFabricacionId IS NULL THEN 'ALTA'
                WHEN i.LineaOrdenFabricacionId IS NULL THEN 'BAJA'
                ELSE 'MODIFICACION' END,
           v.campo, v.anterior, v.nuevo, @id, @usuario
    FROM inserted i
    FULL JOIN deleted d ON d.LineaOrdenFabricacionId = i.LineaOrdenFabricacionId
    CROSS APPLY (VALUES
        ('ProductoId', CONVERT(NVARCHAR(MAX), d.ProductoId), CONVERT(NVARCHAR(MAX), i.ProductoId)),
        ('Cantidad', CONVERT(NVARCHAR(MAX), d.Cantidad), CONVERT(NVARCHAR(MAX), i.Cantidad))) v (campo, anterior, nuevo)
    WHERE EXISTS (SELECT v.anterior EXCEPT SELECT v.nuevo);
END
GO

/* ---------- 5. FORMULARIO Y PERMISO ----------
   La pantalla queda en el módulo Reportes y se habilita al grupo Admin. */
IF NOT EXISTS (SELECT 1 FROM dbo.Formularios WHERE nombre = 'Gestionar Auditoria')
    INSERT INTO dbo.Formularios (nombre, id_modulo)
    SELECT 'Gestionar Auditoria', id_modulo FROM dbo.Modulos WHERE nombre = 'Reportes';

IF NOT EXISTS (SELECT 1 FROM dbo.Permisos WHERE nombre_permiso = 'Acceso Gestionar Auditoria')
BEGIN
    INSERT INTO dbo.Permisos (nombre_permiso, id_formulario, estado)
    SELECT 'Acceso Gestionar Auditoria', id_formulario, 1 FROM dbo.Formularios WHERE nombre = 'Gestionar Auditoria';

    INSERT INTO dbo.GruposPermisos (Grupos_id_grupo, Permisos_id_permiso)
    SELECT g.id_grupo, p.id_permiso
    FROM dbo.Grupos g CROSS JOIN dbo.Permisos p
    WHERE g.grupo_nombre = 'Admin' AND p.nombre_permiso = 'Acceso Gestionar Auditoria';
END
GO
