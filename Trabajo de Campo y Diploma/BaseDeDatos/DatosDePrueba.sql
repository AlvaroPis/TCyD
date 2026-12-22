/* ============================================================
   Carpinter Soft - Datos de ejemplo
   Carga clientes, productos, presupuestos, órdenes de fabricación
   y pedidos (con sus líneas). Todos los datos son ficticios.
   No modifica ni borra registros existentes; solo descuenta el
   stock de los productos presupuestados, igual que el sistema.
   Se puede ejecutar más de una vez: si ya se cargó, no hace nada.
   ============================================================ */
SET NOCOUNT ON;
SET XACT_ABORT ON;

IF EXISTS (SELECT 1 FROM dbo.Clientes WHERE dni = 28456123)
BEGIN
    PRINT 'Los datos de ejemplo ya estaban cargados.';
    RETURN;
END

BEGIN TRANSACTION;

/* ---------- 1. CLIENTES ---------- */
INSERT INTO dbo.Clientes (dni, nombre, email, telefono, estado) VALUES
 (28456123, N'Marta Quiroga',            N'marta.quiroga@example.com',   N'3415550101', 1),
 (31278945, N'Esteban Luna',             N'esteban.luna@example.com',    N'3415550102', 1),
 (35901267, N'Carolina Ferreyra',        N'carolina.ferreyra@example.com', N'3415550103', 1),
 (26734589, N'Hugo Benítez',             N'hugo.benitez@example.com',    N'3415550104', 1),
 (38145670, N'Lucía Montenegro',         N'lucia.montenegro@example.com', N'3415550105', 1),
 (33562018, N'Rubén Acosta',             N'ruben.acosta@example.com',    N'3415550106', 1),
 (40218736, N'Valeria Sosa',             N'valeria.sosa@example.com',    N'3415550107', 1),
 (24890351, N'Oscar Villalba',           N'oscar.villalba@example.com',  N'3415550108', 0);

/* ---------- 2. PRODUCTOS ---------- */
INSERT INTO dbo.Productos (descripcion, stock, costo_producto) VALUES
 (N'Placard de tres puertas',    12, 95000.00),
 (N'Cama de dos plazas',         15, 68000.50),
 (N'Mesa de luz',                30, 15500.00),
 (N'Biblioteca de cedro',        10, 57000.75),
 (N'Banco de jardín',            18, 21000.00),
 (N'Bajo mesada de cocina',       8, 74000.00),
 (N'Ventana de madera',          14, 33000.40);

-- Productos que la base original ya tenía: solo se agregan en una instalación nueva.
INSERT INTO dbo.Productos (descripcion, stock, costo_producto)
SELECT v.descripcion, v.stock, v.costo
FROM (VALUES (N'Mesa de roble', 9, 25000.50), (N'Silla de pino', 21, 12000.75),
             (N'Estantería de melamina', 6, 35000.00), (N'Puerta de madera maciza', 5, 42000.80),
             (N'Escritorio moderno', 7, 38000.25)) v (descripcion, stock, costo)
WHERE NOT EXISTS (SELECT 1 FROM dbo.Productos p WHERE p.descripcion = v.descripcion);

/* ---------- 3. PRESUPUESTOS ----------
   n agrupa las líneas de un mismo presupuesto. */
DECLARE @pre TABLE (n INT, fecha DATETIME, dni INT, usuario INT);
INSERT INTO @pre VALUES
 (1, '20261109 10:15', 28456123, 5), (2, '20261113 16:40', 31278945, 5),
 (3, '20261119 11:05', 35901267, 3), (4, '20261125 09:30', 26734589, 5),
 (5, '20261202 17:20', 38145670, 1), (6, '20261209 12:10', 33562018, 5),
 (7, '20261214 10:50', 28456123, 3), (8, '20261217 15:35', 40218736, 5);

-- En una instalación nueva puede no existir ese usuario: se usa el primero.
UPDATE @pre SET usuario = (SELECT MIN(id_usuario) FROM dbo.Usuarios)
WHERE usuario NOT IN (SELECT id_usuario FROM dbo.Usuarios);

DECLARE @preLin TABLE (n INT, producto NVARCHAR(60), cantidad INT);
INSERT INTO @preLin VALUES
 (1, N'Placard de tres puertas', 1), (1, N'Mesa de luz', 2),
 (2, N'Cama de dos plazas', 1),      (2, N'Mesa de luz', 2),
 (3, N'Biblioteca de cedro', 2),     (3, N'Escritorio moderno', 1),
 (4, N'Banco de jardín', 6),
 (5, N'Bajo mesada de cocina', 1),   (5, N'Silla de pino', 4), (5, N'Mesa de roble', 1),
 (6, N'Ventana de madera', 4),       (6, N'Puerta de madera maciza', 1),
 (7, N'Biblioteca de cedro', 1),
 (8, N'Cama de dos plazas', 2),      (8, N'Placard de tres puertas', 1);

DECLARE @preId TABLE (n INT, id INT);
MERGE dbo.Presupuestos AS t
USING (SELECT p.n, p.fecha, c.id_cliente, p.usuario,
              (SELECT SUM(l.cantidad * pr.costo_producto)
               FROM @preLin l JOIN dbo.Productos pr ON pr.descripcion = l.producto
               WHERE l.n = p.n) AS total
       FROM @pre p JOIN dbo.Clientes c ON c.dni = p.dni) AS s ON 1 = 0
WHEN NOT MATCHED THEN INSERT (Fecha, ClienteId, UsuarioId, Total)
     VALUES (s.fecha, s.id_cliente, s.usuario, s.total)
OUTPUT s.n, inserted.PresupuestoId INTO @preId;

INSERT INTO dbo.Linea_Presupuestos (PresupuestoId, ProductoId, Cantidad, PrecioUnitario, PrecioTotal)
SELECT i.id, pr.ProductoId, l.cantidad, pr.costo_producto, l.cantidad * pr.costo_producto
FROM @preLin l JOIN @preId i ON i.n = l.n JOIN dbo.Productos pr ON pr.descripcion = l.producto;

UPDATE pr SET stock = pr.stock - x.cantidad
FROM dbo.Productos pr
JOIN (SELECT producto, SUM(cantidad) AS cantidad FROM @preLin GROUP BY producto) x ON x.producto = pr.descripcion;

/* ---------- 4. ÓRDENES DE FABRICACIÓN ---------- */
DECLARE @ord TABLE (n INT, fecha DATETIME, dni INT, usuario INT, descripcion NVARCHAR(200), estado NVARCHAR(50));
INSERT INTO @ord VALUES
 (1, '20261111 09:00', 28456123, 1, N'Placard y mesas de luz para dormitorio', N'Completado'),
 (2, '20261116 10:30', 31278945, 1, N'Cama matrimonial con mesas de luz',      N'Completado'),
 (3, '20261127 08:45', 26734589, 3, N'Bancos para patio de escuela',           N'Suspendido'),
 (4, '20261204 11:20', 38145670, 1, N'Muebles de cocina y comedor',            N'Pendiente'),
 (5, '20261211 14:00', 33562018, 3, N'Aberturas para reforma de vivienda',     N'Pendiente'),
 (6, '20261219 09:40', 40218736, 1, N'Camas y placard para departamento',      N'Pendiente');

-- En una instalación nueva puede no existir ese usuario: se usa el primero.
UPDATE @ord SET usuario = (SELECT MIN(id_usuario) FROM dbo.Usuarios)
WHERE usuario NOT IN (SELECT id_usuario FROM dbo.Usuarios);

DECLARE @ordLin TABLE (n INT, producto NVARCHAR(60), cantidad INT);
INSERT INTO @ordLin VALUES
 (1, N'Placard de tres puertas', 1), (1, N'Mesa de luz', 2),
 (2, N'Cama de dos plazas', 1),      (2, N'Mesa de luz', 2),
 (3, N'Banco de jardín', 6),
 (4, N'Bajo mesada de cocina', 1),   (4, N'Silla de pino', 4), (4, N'Mesa de roble', 1),
 (5, N'Ventana de madera', 4),       (5, N'Puerta de madera maciza', 1),
 (6, N'Cama de dos plazas', 2),      (6, N'Placard de tres puertas', 1);

DECLARE @ordId TABLE (n INT, id INT);
MERGE dbo.Orden_de_Fabricaciones AS t
USING (SELECT o.*, c.id_cliente FROM @ord o JOIN dbo.Clientes c ON c.dni = o.dni) AS s ON 1 = 0
WHEN NOT MATCHED THEN INSERT (Fecha, UsuarioId, ClienteId, descripcion, estado)
     VALUES (s.fecha, s.usuario, s.id_cliente, s.descripcion, s.estado)
OUTPUT s.n, inserted.OrdenFabricacionId INTO @ordId;

INSERT INTO dbo.Linea_Orden_de_Fabricaciones (OrdenFabricacionId, ProductoId, Cantidad)
SELECT i.id, pr.ProductoId, l.cantidad
FROM @ordLin l JOIN @ordId i ON i.n = l.n JOIN dbo.Productos pr ON pr.descripcion = l.producto;

/* ---------- 5. PEDIDOS ---------- */
DECLARE @ped TABLE (n INT, fecha DATETIME, dni INT, obs NVARCHAR(500));
INSERT INTO @ped VALUES
 (1, '20261110 12:00', 28456123, N'Entregar por la mañana'),
 (2, '20261115 18:10', 31278945, N'Coordinar la entrega por teléfono'),
 (3, '20261126 10:00', 26734589, N'Terminación con barniz para exterior'),
 (4, '20261203 16:25', 38145670, N'Tomar medidas antes de fabricar'),
 (5, '20261210 09:15', 33562018, NULL),
 (6, '20261218 11:45', 40218736, N'Retira el cliente en el local');

DECLARE @pedLin TABLE (n INT, producto NVARCHAR(60), cantidad INT);
INSERT INTO @pedLin SELECT n, producto, cantidad FROM @ordLin;

DECLARE @pedId TABLE (n INT, id INT);
MERGE dbo.Pedidos AS t
USING (SELECT p.*, c.id_cliente FROM @ped p JOIN dbo.Clientes c ON c.dni = p.dni) AS s ON 1 = 0
WHEN NOT MATCHED THEN INSERT (id_cliente, Fecha, Observaciones) VALUES (s.id_cliente, s.fecha, s.obs)
OUTPUT s.n, inserted.PedidoId INTO @pedId;

INSERT INTO dbo.Linea_Pedidos (PedidoId, ProductoId, Cantidad, PrecioUnitario, Precio)
SELECT i.id, pr.ProductoId, l.cantidad, pr.costo_producto, l.cantidad * pr.costo_producto
FROM @pedLin l JOIN @pedId i ON i.n = l.n JOIN dbo.Productos pr ON pr.descripcion = l.producto;

/* ---------- 6. CONTROLES: si algo no cierra, no se carga nada ---------- */
IF (SELECT COUNT(*) FROM @preId) <> 8 OR (SELECT COUNT(*) FROM @ordId) <> 6 OR (SELECT COUNT(*) FROM @pedId) <> 6
   OR (SELECT COUNT(*) FROM dbo.Linea_Presupuestos l JOIN @preId i ON i.id = l.PresupuestoId) <> (SELECT COUNT(*) FROM @preLin)
   OR (SELECT COUNT(*) FROM dbo.Linea_Orden_de_Fabricaciones l JOIN @ordId i ON i.id = l.OrdenFabricacionId) <> (SELECT COUNT(*) FROM @ordLin)
   OR (SELECT COUNT(*) FROM dbo.Linea_Pedidos l JOIN @pedId i ON i.id = l.PedidoId) <> (SELECT COUNT(*) FROM @pedLin)
   OR EXISTS (SELECT 1 FROM dbo.Productos WHERE stock < 0)
    THROW 50001, 'Los datos de ejemplo no son coherentes. No se cargó nada.', 1;

COMMIT TRANSACTION;
PRINT 'Datos de ejemplo cargados.';
