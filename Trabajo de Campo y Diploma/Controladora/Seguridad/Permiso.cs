using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Trabajo_de_Campo_y_Diploma.Controladora.Seguridad
{
    public class Permiso
    {
        private static Permiso permiso;

        public static Permiso Obtener_instancia()
        {
            if (permiso == null)
            {
                permiso = new Permiso();
            }
            return permiso;
        }
        private Permiso() { }

        public List<Modelo.Permisos> getPermisos()
        {
            return Modelo.Contexto.Obtener_instancia().Permisos
           .AsNoTracking()
           .Include(p => p.Formularios) // Incluye relación si existe
           .ToList();
        }

        public List<Modelo.Permisos> getPermiso(int id)
        {
            return Modelo.Contexto.Obtener_instancia().Permisos
                           .AsNoTracking()
                           .Where(p => p.id_permiso == id)
                           .ToList();
        }

        public List<Modelo.Permisos> getPermisosGrupo(int id)
        {
            var grupo = Modelo.Contexto.Obtener_instancia().Grupos.AsNoTracking().Include(g => g.Permisos).FirstOrDefault(g => g.id_grupo == id);
            if (grupo == null)
            {
                // Si no existe el grupo, devolver una lista vacía
                return new List<Modelo.Permisos>();
            }

            // Devolver los permisos asociados al grupo
            return grupo.Permisos.ToList();
        }

        public List<Modelo.Permisos> getPermisosUsuario(int id)
        {
            var grupo = Modelo.Contexto.Obtener_instancia().Usuarios.AsNoTracking().Include(g => g.Permisos).FirstOrDefault(g => g.id_usuario == id);
            if (grupo == null)
            {
                // Si no existe el grupo, devolver una lista vacía
                return new List<Modelo.Permisos>();
            }

            // Devolver los permisos asociados al grupo
            return grupo.Permisos.ToList();
        }

        public void agregarPermiso(Modelo.Permisos permiso)
        {
            using (var ctx = new Modelo.Contexto())
            {
                ctx.Permisos.Add(permiso);
                ctx.SaveChanges();
            }
        }

        public void modificarPermiso(Modelo.Permisos permiso)
        {
            using (var ctx = new Modelo.Contexto())
            {
                var permisoExistente = ctx.Permisos.Find(permiso.id_permiso);
                if (permisoExistente == null) return;
                ctx.Entry(permisoExistente).CurrentValues.SetValues(permiso);
                ctx.SaveChanges();
            }
        }

        public void eliminarPermiso(Modelo.Permisos permiso)
        {
            permiso.estado = false; // Cambia el estado a inactivo
            modificarPermiso(permiso); // Reutiliza el método existente
        }
    }
}
