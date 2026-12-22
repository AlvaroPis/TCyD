/* ============================================================
   PERMISOS DE LOS BOTONES - Carpinter Soft
   Da de alta los permisos de Agregar, Modificar y Eliminar en las
   pantallas de Clientes, Grupos y Permisos. Sin ellos, esos botones
   no se muestran a nadie. Ejecutarlo también después de restaurar un
   respaldo anterior a este cambio.
   Se puede ejecutar más de una vez: lo que ya existe no se toca.
   ============================================================ */
USE [MiBaseDeDatos];
GO
SET XACT_ABORT ON;
BEGIN TRANSACTION;

DECLARE @nuevos TABLE (id_permiso INT, nombre NVARCHAR(50));

INSERT INTO dbo.Permisos (nombre_permiso, id_formulario, estado)
OUTPUT inserted.id_permiso, inserted.nombre_permiso INTO @nuevos
SELECT v.permiso, f.id_formulario, 1
FROM (VALUES ('Agregar cliente', 'Gestionar clientes'), ('Modificar cliente', 'Gestionar clientes'),
             ('Eliminar cliente', 'Gestionar clientes'),
             ('Agregar grupo', 'Grupos'), ('Modificar grupo', 'Grupos'), ('Eliminar grupo', 'Grupos'),
             ('Agregar permiso', 'Permisos'), ('Modificar permiso', 'Permisos'),
             ('Eliminar permiso', 'Permisos')) v (permiso, formulario)
JOIN dbo.Formularios f ON f.nombre = v.formulario
WHERE NOT EXISTS (SELECT 1 FROM dbo.Permisos p WHERE p.nombre_permiso = v.permiso);

-- El grupo Admin recibe todos los nuevos.
INSERT INTO dbo.GruposPermisos (Grupos_id_grupo, Permisos_id_permiso)
SELECT g.id_grupo, n.id_permiso FROM dbo.Grupos g CROSS JOIN @nuevos n WHERE g.grupo_nombre = 'Admin';

-- Quien ya podía entrar a Clientes conserva lo que podía hacer ahí.
INSERT INTO dbo.GruposPermisos (Grupos_id_grupo, Permisos_id_permiso)
SELECT gp.Grupos_id_grupo, n.id_permiso
FROM dbo.GruposPermisos gp
JOIN dbo.Permisos p ON p.id_permiso = gp.Permisos_id_permiso AND p.nombre_permiso = 'Acceso Gestionar clientes'
CROSS JOIN @nuevos n
WHERE n.nombre LIKE '% cliente'
  AND NOT EXISTS (SELECT 1 FROM dbo.GruposPermisos x
                  WHERE x.Grupos_id_grupo = gp.Grupos_id_grupo AND x.Permisos_id_permiso = n.id_permiso);

INSERT INTO dbo.UsuariosPermisos (Usuarios_id_usuario, Permisos_id_permiso)
SELECT up.Usuarios_id_usuario, n.id_permiso
FROM dbo.UsuariosPermisos up
JOIN dbo.Permisos p ON p.id_permiso = up.Permisos_id_permiso AND p.nombre_permiso = 'Acceso Gestionar clientes'
CROSS JOIN @nuevos n
WHERE n.nombre LIKE '% cliente';

COMMIT;
DECLARE @total INT = (SELECT COUNT(*) FROM @nuevos);
PRINT CONCAT('Permisos nuevos: ', @total);
GO
