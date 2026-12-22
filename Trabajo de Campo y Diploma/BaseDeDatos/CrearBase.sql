/* ============================================================
   CREACIÓN DE LA BASE - Carpinter Soft
   Solo para una instalación nueva, sin datos. Orden de ejecución:
     1) CrearBase.sql   2) Auditoria.sql   3) PermisosBotones.sql
     4) DatosDePrueba.sql (opcional: clientes, productos y movimientos
        de ejemplo; elegir antes la base MiBaseDeDatos)
   Si la base ya tiene tablas, no hace nada.
   Usuario inicial: admin. Clave provisoria: Admin123 (al entrar por
   primera vez, el sistema pide elegir la contraseña definitiva).
   ============================================================ */
SET NOEXEC OFF;
IF DB_ID('MiBaseDeDatos') IS NULL CREATE DATABASE [MiBaseDeDatos];
GO
USE [MiBaseDeDatos];
GO
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET XACT_ABORT ON;
GO
IF OBJECT_ID('dbo.Usuarios') IS NOT NULL
BEGIN
    PRINT 'La base ya tiene tablas: no se modificó nada.';
    SET NOEXEC ON;
END
GO
BEGIN TRANSACTION;

/* ---------- 1. SEGURIDAD ---------- */
CREATE TABLE dbo.Modulos (
    id_modulo INT IDENTITY(1,1) CONSTRAINT PK_Modulos PRIMARY KEY,
    nombre    NVARCHAR(20) NULL);

CREATE TABLE dbo.Formularios (
    id_formulario INT IDENTITY(1,1) CONSTRAINT PK_Formularios PRIMARY KEY,
    nombre        NVARCHAR(30) NULL,
    id_modulo     INT NULL CONSTRAINT FK_Formularios_Modulos REFERENCES dbo.Modulos(id_modulo));

CREATE TABLE dbo.Permisos (
    id_permiso     INT IDENTITY(1,1) CONSTRAINT PK_Permisos PRIMARY KEY,
    nombre_permiso NVARCHAR(50) NULL,
    id_formulario  INT NULL CONSTRAINT FK_Permisos_Formularios REFERENCES dbo.Formularios(id_formulario),
    estado         BIT NULL);

CREATE TABLE dbo.Grupos (
    id_grupo     INT IDENTITY(1,1) CONSTRAINT PK_Grupos PRIMARY KEY,
    grupo_nombre NVARCHAR(60) NULL,
    estado       BIT NULL);

CREATE TABLE dbo.Usuarios (
    id_usuario INT IDENTITY(1,1) CONSTRAINT PK_Usuarios PRIMARY KEY,
    nombre     NVARCHAR(60)  NULL,
    usuario    NVARCHAR(60)  NULL,
    dni        NVARCHAR(15)  NULL,
    apellido   NVARCHAR(60)  NULL,
    email      NVARCHAR(60)  NULL,
    clave      NVARCHAR(130) NULL,
    estado     BIT NULL);

CREATE TABLE dbo.GruposPermisos (
    Grupos_id_grupo     INT NOT NULL CONSTRAINT FK_GruposPermisos_Grupos REFERENCES dbo.Grupos(id_grupo) ON DELETE CASCADE,
    Permisos_id_permiso INT NOT NULL CONSTRAINT FK_GruposPermisos_Permisos REFERENCES dbo.Permisos(id_permiso) ON DELETE CASCADE,
    CONSTRAINT PK_GruposPermisos PRIMARY KEY (Grupos_id_grupo, Permisos_id_permiso));

CREATE TABLE dbo.UsuariosGrupos (
    Usuarios_id_usuario INT NOT NULL CONSTRAINT FK_UsuariosGrupos_Usuarios REFERENCES dbo.Usuarios(id_usuario) ON DELETE CASCADE,
    Grupos_id_grupo     INT NOT NULL CONSTRAINT FK_UsuariosGrupos_Grupos REFERENCES dbo.Grupos(id_grupo) ON DELETE CASCADE,
    CONSTRAINT PK_UsuariosGrupos PRIMARY KEY (Usuarios_id_usuario, Grupos_id_grupo));

CREATE TABLE dbo.UsuariosPermisos (
    Usuarios_id_usuario INT NOT NULL CONSTRAINT FK_UsuariosPermisos_Usuarios REFERENCES dbo.Usuarios(id_usuario) ON DELETE CASCADE,
    Permisos_id_permiso INT NOT NULL CONSTRAINT FK_UsuariosPermisos_Permisos REFERENCES dbo.Permisos(id_permiso) ON DELETE CASCADE,
    CONSTRAINT PK_UsuariosPermisos PRIMARY KEY (Usuarios_id_usuario, Permisos_id_permiso));

CREATE TABLE dbo.UsuariosPermisosDenegados (
    Usuario_id_usuario  INT NOT NULL,
    Permisos_id_permiso INT NOT NULL,
    CONSTRAINT PK_UsuariosPermisosDenegados PRIMARY KEY (Usuario_id_usuario, Permisos_id_permiso));

/* ---------- 2. NEGOCIO ---------- */
CREATE TABLE dbo.Clientes (
    id_cliente INT IDENTITY(1,1) CONSTRAINT PK_Clientes PRIMARY KEY,
    dni        INT NULL,
    nombre     NVARCHAR(60) NULL,
    email      NVARCHAR(60) NULL,
    telefono   NVARCHAR(20) NULL,
    estado     BIT NULL);

CREATE TABLE dbo.Productos (
    ProductoId     INT IDENTITY(1,1) CONSTRAINT PK_Productos PRIMARY KEY,
    descripcion    NVARCHAR(60) NULL,
    stock          INT NULL,
    costo_producto DECIMAL(18,2) NULL);

CREATE TABLE dbo.Presupuestos (
    PresupuestoId INT IDENTITY(1,1) CONSTRAINT PK_Presupuestos PRIMARY KEY,
    Fecha         DATETIME NOT NULL,
    ClienteId     INT NOT NULL CONSTRAINT FK_Presupuestos_Clientes REFERENCES dbo.Clientes(id_cliente) ON DELETE CASCADE,
    UsuarioId     INT NOT NULL,
    Total         NUMERIC(18,2) NOT NULL);

CREATE TABLE dbo.Linea_Presupuestos (
    LineaPresupuestoId INT IDENTITY(1,1) CONSTRAINT PK_Linea_Presupuestos PRIMARY KEY,
    PresupuestoId      INT NOT NULL CONSTRAINT FK_LineaPresupuesto_Presupuesto REFERENCES dbo.Presupuestos(PresupuestoId) ON DELETE CASCADE,
    ProductoId         INT NOT NULL CONSTRAINT FK_LineaPresupuesto_Producto REFERENCES dbo.Productos(ProductoId) ON DELETE CASCADE,
    Cantidad           NUMERIC(18,2) NOT NULL,
    PrecioUnitario     NUMERIC(18,2) NOT NULL,
    PrecioTotal        NUMERIC(18,2) NOT NULL);

CREATE TABLE dbo.Pedidos (
    PedidoId      INT IDENTITY(1,1) CONSTRAINT PK_Pedidos PRIMARY KEY,
    id_cliente    INT NOT NULL CONSTRAINT FK_Pedidos_Clientes REFERENCES dbo.Clientes(id_cliente) ON DELETE CASCADE,
    Fecha         DATETIME NOT NULL,
    Observaciones NVARCHAR(500) NULL);

CREATE TABLE dbo.Linea_Pedidos (
    LineaPedidoId  INT IDENTITY(1,1) CONSTRAINT PK_Linea_Pedidos PRIMARY KEY,
    PedidoId       INT NOT NULL CONSTRAINT FK_LineaPedido_Pedido REFERENCES dbo.Pedidos(PedidoId) ON DELETE CASCADE,
    ProductoId     INT NOT NULL CONSTRAINT FK_LineaPedido_Producto REFERENCES dbo.Productos(ProductoId) ON DELETE CASCADE,
    Cantidad       NUMERIC(18,2) NOT NULL,
    PrecioUnitario NUMERIC(18,2) NOT NULL,
    Precio         NUMERIC(18,2) NOT NULL);

CREATE TABLE dbo.Orden_de_Fabricaciones (
    OrdenFabricacionId INT IDENTITY(1,1) CONSTRAINT PK_Orden_de_Fabricaciones PRIMARY KEY,
    Fecha              DATETIME NOT NULL,
    UsuarioId          INT NOT NULL CONSTRAINT FK_OF_Usuario REFERENCES dbo.Usuarios(id_usuario),
    ClienteId          INT NOT NULL CONSTRAINT FK_OF_Cliente REFERENCES dbo.Clientes(id_cliente),
    descripcion        NVARCHAR(MAX) NULL,
    estado             NVARCHAR(50) NULL);

CREATE TABLE dbo.Linea_Orden_de_Fabricaciones (
    LineaOrdenFabricacionId INT IDENTITY(1,1) CONSTRAINT PK_Linea_Orden_de_Fabricaciones PRIMARY KEY,
    OrdenFabricacionId      INT NOT NULL CONSTRAINT FK_LOF_Orden REFERENCES dbo.Orden_de_Fabricaciones(OrdenFabricacionId),
    ProductoId              INT NOT NULL CONSTRAINT FK_LOF_Producto REFERENCES dbo.Productos(ProductoId),
    Cantidad                NUMERIC(18,2) NOT NULL);

/* ---------- 3. DATOS INICIALES ---------- */
INSERT INTO dbo.Modulos (nombre) VALUES ('Seguridad'), ('Ventas'), ('Reportes'), ('Backup');

INSERT INTO dbo.Formularios (nombre, id_modulo)
SELECT v.formulario, m.id_modulo
FROM (VALUES ('Usuarios', 'Seguridad'), ('Grupos', 'Seguridad'), ('Permisos', 'Seguridad'),
             ('Gestionar clientes', 'Ventas'), ('Generar presupuesto', 'Ventas'),
             ('Gestionar Orden de Fabricacion', 'Ventas'), ('Gestionar Reportes', 'Reportes'),
             ('Gestionar Backup', 'Backup')) v (formulario, modulo)
JOIN dbo.Modulos m ON m.nombre = v.modulo;

INSERT INTO dbo.Permisos (nombre_permiso, id_formulario, estado)
SELECT v.permiso, f.id_formulario, 1
FROM (VALUES ('Acceso Usuarios', 'Usuarios'), ('Agregar usuario', 'Usuarios'), ('Modificar usuario', 'Usuarios'),
             ('Eliminar usuario', 'Usuarios'), ('Resetear clave', 'Usuarios'),
             ('Acceso Grupos', 'Grupos'),
             ('Acceso Permisos', 'Permisos'), ('Administrar permisos de usuario', 'Permisos'),
             ('Acceso Gestionar clientes', 'Gestionar clientes'),
             ('Acceso Generar presupuesto', 'Generar presupuesto'),
             ('Acceso Gestionar Orden de Fabricacion', 'Gestionar Orden de Fabricacion'),
             ('Crear orden de fabricacion', 'Gestionar Orden de Fabricacion'),
             ('Eliminar orden de fabricacion', 'Gestionar Orden de Fabricacion'),
             ('Cambiar estado orden de fabricacion', 'Gestionar Orden de Fabricacion'),
             ('Acceso Gestionar Reportes', 'Gestionar Reportes'),
             ('Acceso Gestionar Backup', 'Gestionar Backup')) v (permiso, formulario)
JOIN dbo.Formularios f ON f.nombre = v.formulario;

INSERT INTO dbo.Grupos (grupo_nombre, estado) VALUES ('Admin', 1), ('Ventas', 1), ('Mano de Obra', 1);

INSERT INTO dbo.GruposPermisos (Grupos_id_grupo, Permisos_id_permiso)
SELECT g.id_grupo, p.id_permiso
FROM dbo.Grupos g CROSS JOIN dbo.Permisos p
WHERE g.grupo_nombre = 'Admin'
   OR (g.grupo_nombre = 'Mano de Obra' AND p.nombre_permiso = 'Cambiar estado orden de fabricacion');

-- El asterisco indica que la clave es provisoria.
INSERT INTO dbo.Usuarios (nombre, apellido, usuario, dni, email, clave, estado)
VALUES ('Administrador', 'Sistema', 'admin', '11111111', 'admin@example.com',
        '*' + LOWER(CONVERT(VARCHAR(128), HASHBYTES('SHA2_512', 'Admin123'), 2)), 1);

INSERT INTO dbo.UsuariosGrupos (Usuarios_id_usuario, Grupos_id_grupo)
SELECT u.id_usuario, g.id_grupo FROM dbo.Usuarios u CROSS JOIN dbo.Grupos g
WHERE u.usuario = 'admin' AND g.grupo_nombre = 'Admin';

COMMIT;
PRINT 'Base creada. Falta ejecutar Auditoria.sql y PermisosBotones.sql.';
GO
SET NOEXEC OFF;
GO
