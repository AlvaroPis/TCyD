using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;   

namespace Trabajo_de_Campo_y_Diploma.Controladora.Seguridad
{
    public class Grupo
    {
        private static Grupo grupo;

        public static Grupo Obtener_instancia()
        {
            if (grupo == null)
            {
                grupo = new Grupo();
            }
            return grupo;
        }
        private Grupo() { }

        public List<Modelo.Grupos> getGrupos()
        {
            var grupos = from grupo in Modelo.Contexto.Obtener_instancia().Grupos.AsNoTracking()
                         select grupo;
            return grupos.ToList();
        }

        public List<Modelo.Grupos> getGrupoId(int id)
        {
            var grupos = from grupo in Modelo.Contexto.Obtener_instancia().Grupos.AsNoTracking()
                         where grupo.id_grupo == id
                         select grupo;
            return grupos.ToList();
        }

        public List<Modelo.Grupos> getGruposUsuarios(int id)
        {
            // Se consulta siempre la base: el grupo pudo cambiarse desde otra pantalla.
            return Modelo.Contexto.Obtener_instancia().Grupos.AsNoTracking()
                .Where(g => g.estado == true && g.Usuarios.Any(u => u.id_usuario == id))
                .ToList();
        }


        // Crea (idGrupo = 0) o modifica un grupo y devuelve su id. Los permisos se
        // reciben por id y se buscan en este mismo contexto: asignar objetos leídos en
        // otro contexto los duplicaba o daba error. Con permisoIds = null no se tocan.
        public int GuardarGrupo(int idGrupo, string nombre, bool estado, List<int> permisoIds)
        {
            using (var ctx = new Modelo.Contexto())
            {
                Modelo.Grupos grupo;
                if (idGrupo == 0)
                {
                    grupo = new Modelo.Grupos();
                    ctx.Grupos.Add(grupo);
                }
                else
                {
                    grupo = ctx.Grupos.Include(g => g.Permisos).FirstOrDefault(g => g.id_grupo == idGrupo);
                    if (grupo == null) throw new Exception("El grupo ya no existe.");
                }

                grupo.grupo_nombre = nombre;
                grupo.estado = estado;

                if (permisoIds != null)
                {
                    grupo.Permisos.Clear();
                    foreach (var permiso in ctx.Permisos.Where(p => permisoIds.Contains(p.id_permiso)).ToList())
                        grupo.Permisos.Add(permiso);
                }

                ctx.SaveChanges();
                return grupo.id_grupo;
            }
        }

        // Baja lógica: el grupo queda inactivo.
        public void eliminarGrupo(Modelo.Grupos grupo)
        {
            GuardarGrupo(grupo.id_grupo, grupo.grupo_nombre, false, null);
        }

        // Usuarios que pertenecen al grupo.
        public List<Modelo.Usuarios> getUsuariosDeGrupo(int idGrupo)
        {
            using (var ctx = new Modelo.Contexto())
            {
                var grupo = ctx.Grupos.Include(g => g.Usuarios).FirstOrDefault(g => g.id_grupo == idGrupo);
                if (grupo == null) return new List<Modelo.Usuarios>();
                return grupo.Usuarios.Where(u => u.estado == true).ToList();
            }
        }

        // Usuarios activos que NO están en este grupo (disponibles para agregar).
        public List<Modelo.Usuarios> getUsuariosFueraDeGrupo(int idGrupo)
        {
            using (var ctx = new Modelo.Contexto())
            {
                return ctx.Usuarios
                    .Where(u => u.estado == true && !u.Grupos.Any(g => g.id_grupo == idGrupo))
                    .ToList();
            }
        }

        // Asigna el usuario al grupo. Regla: un único grupo por usuario,
        // por lo que primero se lo quita de cualquier otro grupo.
        public void AsignarUsuarioAGrupo(int idUsuario, int idGrupo)
        {
            using (var ctx = new Modelo.Contexto())
            {
                var usuario = ctx.Usuarios.Include(u => u.Grupos).FirstOrDefault(u => u.id_usuario == idUsuario);
                var grupo = ctx.Grupos.FirstOrDefault(g => g.id_grupo == idGrupo);
                if (usuario == null || grupo == null) return;

                usuario.Grupos.Clear();      // un solo grupo por usuario
                usuario.Grupos.Add(grupo);
                ctx.SaveChanges();
            }
        }

        // Fija el ÚNICO grupo de un usuario (o ninguno si idGrupo es null).
        // Reemplaza cualquier grupo anterior, garantizando un solo grupo por usuario.
        public void SetGrupoUnicoUsuario(int idUsuario, int? idGrupo)
        {
            using (var ctx = new Modelo.Contexto())
            {
                var usuario = ctx.Usuarios.Include(u => u.Grupos).FirstOrDefault(u => u.id_usuario == idUsuario);
                if (usuario == null) return;

                usuario.Grupos.Clear();
                if (idGrupo.HasValue)
                {
                    var grupo = ctx.Grupos.FirstOrDefault(g => g.id_grupo == idGrupo.Value);
                    if (grupo != null)
                        usuario.Grupos.Add(grupo);
                }
                ctx.SaveChanges();
            }
        }

        // Quita el usuario del grupo.
        public void QuitarUsuarioDeGrupo(int idUsuario, int idGrupo)
        {
            using (var ctx = new Modelo.Contexto())
            {
                var usuario = ctx.Usuarios.Include(u => u.Grupos).FirstOrDefault(u => u.id_usuario == idUsuario);
                if (usuario == null) return;

                var grupo = usuario.Grupos.FirstOrDefault(g => g.id_grupo == idGrupo);
                if (grupo != null)
                {
                    usuario.Grupos.Remove(grupo);
                    ctx.SaveChanges();
                }
            }
        }
    }
}
