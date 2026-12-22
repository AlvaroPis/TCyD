using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Trabajo_de_Campo_y_Diploma.Controladora.Seguridad;
using System.Data.Entity;
using Trabajo_de_Campo_y_Diploma.Modelo;


namespace  Trabajo_de_Campo_y_Diploma.Controladora
{
    public class Usuario
    {
        private static Usuario usuario;

        public static Usuario Obtener_instancia()
        {
            if (usuario == null)
            {
                usuario = new Usuario();
            }
            return usuario;
        }
        private Usuario() { }

        public List<Modelo.Usuarios> getUsuarios()
        {
            var usuarios = from usuario in Modelo.Contexto.Obtener_instancia().Usuarios.AsNoTracking()
                           select usuario;
            return usuarios.ToList();
        }

        public List<Modelo.Usuarios> getUsuarioId(int id)
        {
            var usuarios = from usuario in Modelo.Contexto.Obtener_instancia().Usuarios.AsNoTracking()
                           where usuario.id_usuario == id
                           select usuario;
            return usuarios.ToList();
        }

        public Modelo.Usuarios getUsuarioNombreUsuario(string usuario)
        {
            var user = from usuarios in Modelo.Contexto.Obtener_instancia().Usuarios.AsNoTracking()
                       where usuarios.usuario == usuario
                       select usuarios;
            return user.FirstOrDefault();
        }

        // Cada guardado usa su propio contexto: si falla, el dato inválido no queda
        // pendiente en el contexto compartido bloqueando los guardados siguientes.
        public void agregarUsuario(Modelo.Usuarios usuario)
        {
            using (var ctx = new Modelo.Contexto())
            {
                ctx.Usuarios.Add(usuario);
                ctx.SaveChanges();
            }
        }

        // Guarda los datos del usuario. Los grupos y permisos se guardan aparte.
        public void modificarUsuario(Modelo.Usuarios usuario)
        {
            using (var ctx = new Modelo.Contexto())
            {
                var existente = ctx.Usuarios.Find(usuario.id_usuario);
                if (existente == null) return;
                ctx.Entry(existente).CurrentValues.SetValues(usuario);
                ctx.SaveChanges();
            }
        }

        // Baja lógica: el usuario queda inactivo.
        public void eliminarUsuario(Modelo.Usuarios usuario)
        {
            usuario.estado = false;
            modificarUsuario(usuario);
        }

        // ===== Claves =====
        // Una clave provisoria se guarda con este prefijo: solo sirve para entrar
        // una vez y elegir la definitiva.
        public const string PrefijoProvisoria = "*";

        // Le pone al usuario una clave provisoria al azar y la devuelve para
        // informarla. No guarda: hay que llamar después a agregar o modificar.
        public string AsignarClaveProvisoria(Modelo.Usuarios usuario)
        {
            const string letras = "abcdefghjkmnpqrstuvwxyz";
            const string numeros = "23456789";
            var azar = new byte[8];
            using (var rng = System.Security.Cryptography.RandomNumberGenerator.Create())
                rng.GetBytes(azar);

            var clave = new StringBuilder();
            for (int i = 0; i < azar.Length; i++)
            {
                string origen = i < 4 ? letras : numeros;
                clave.Append(origen[azar[i] % origen.Length]);
            }
            usuario.clave = PrefijoProvisoria + Comun.MetodosComunes.Encriptar(clave.ToString());
            return clave.ToString();
        }

        // Guarda la clave definitiva elegida por el usuario.
        public void CambiarClave(int idUsuario, string clave)
        {
            using (var ctx = new Modelo.Contexto())
            {
                var usuario = ctx.Usuarios.Find(idUsuario);
                if (usuario == null) return;
                usuario.clave = Comun.MetodosComunes.Encriptar(clave);
                ctx.SaveChanges();
            }
        }

        // Reemplaza los permisos DIRECTOS de un usuario (independientes del grupo).
        public void GuardarPermisosUsuario(int idUsuario, List<int> permisoIds)
        {
            using (var ctx = new Modelo.Contexto())
            {
                var usuario = ctx.Usuarios
                    .Include(u => u.Permisos)
                    .FirstOrDefault(u => u.id_usuario == idUsuario);
                if (usuario == null) return;

                usuario.Permisos.Clear();

                if (permisoIds != null && permisoIds.Count > 0)
                {
                    var permisos = ctx.Permisos
                        .Where(p => permisoIds.Contains(p.id_permiso))
                        .ToList();
                    foreach (var p in permisos)
                        usuario.Permisos.Add(p);
                }

                ctx.SaveChanges();
            }
        }

        // Ids de permisos DENEGADOS a un usuario (excepciones que anulan al grupo).
        public List<int> getPermisoIdsDenegados(int idUsuario)
        {
            using (var ctx = new Modelo.Contexto())
            {
                return ctx.Database.SqlQuery<int>(
                    "SELECT Permisos_id_permiso FROM UsuariosPermisosDenegados WHERE Usuario_id_usuario = @p0",
                    idUsuario).ToList();
            }
        }

        // Guarda el estado del panel: lo tildado queda disponible, lo destildado no.
        // directoIds   = permisos tildados que NO vienen del grupo (se otorgan directo).
        // denegadoIds  = permisos del grupo que quedaron destildados (se anulan por usuario).
        public void GuardarPermisosUsuarioAutoritativo(int idUsuario, List<int> directoIds, List<int> denegadoIds)
        {
            using (var ctx = new Modelo.Contexto())
            {
                // 1) Permisos directos
                var usuario = ctx.Usuarios
                    .Include(u => u.Permisos)
                    .FirstOrDefault(u => u.id_usuario == idUsuario);
                if (usuario == null) return;

                usuario.Permisos.Clear();
                if (directoIds != null && directoIds.Count > 0)
                {
                    var permisos = ctx.Permisos
                        .Where(p => directoIds.Contains(p.id_permiso))
                        .ToList();
                    foreach (var p in permisos)
                        usuario.Permisos.Add(p);
                }
                ctx.SaveChanges();

                // 2) Permisos denegados (excepciones sobre el grupo)
                ctx.Database.ExecuteSqlCommand(
                    "DELETE FROM UsuariosPermisosDenegados WHERE Usuario_id_usuario = @p0", idUsuario);

                if (denegadoIds != null)
                {
                    foreach (var pid in denegadoIds.Distinct())
                    {
                        ctx.Database.ExecuteSqlCommand(
                            "INSERT INTO UsuariosPermisosDenegados (Usuario_id_usuario, Permisos_id_permiso) VALUES (@p0, @p1)",
                            idUsuario, pid);
                    }
                }
            }
        }

        // Devuelve los ids de los permisos directos de un usuario.
        public List<int> getPermisoIdsUsuario(int idUsuario)
        {
            using (var ctx = new Modelo.Contexto())
            {
                var usuario = ctx.Usuarios
                    .Include(u => u.Permisos)
                    .FirstOrDefault(u => u.id_usuario == idUsuario);
                if (usuario == null) return new List<int>();
                return usuario.Permisos.Select(p => p.id_permiso).ToList();
            }
        }
    }
}
