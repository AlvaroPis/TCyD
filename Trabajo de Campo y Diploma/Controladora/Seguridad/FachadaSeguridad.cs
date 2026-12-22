using System.Collections.Generic;
using Trabajo_de_Campo_y_Diploma.Modelo;

namespace Trabajo_de_Campo_y_Diploma.Controladora.Seguridad
{
    // Patrón Facade: ofrece una interfaz única y simple sobre el subsistema de
    // seguridad (login + permisos). Las vistas hablan solo con esta fachada,
    // sin conocer SesionManager, PermisoGrupo ni el árbol Composite por separado.
    public class FachadaSeguridad
    {
        private static FachadaSeguridad instancia;

        private readonly SesionManager cSesion = SesionManager.Obtener_instancia();
        private readonly Seguridad_composite.PermisoGrupo cPermisos =
            Seguridad_composite.PermisoGrupo.Obtener_instancia();
        private readonly Auditoria cAuditoria = Auditoria.Obtener_instancia();

        public static FachadaSeguridad Obtener_instancia()
        {
            if (instancia == null)
                instancia = new FachadaSeguridad();
            return instancia;
        }
        private FachadaSeguridad() { }

        // ===== Login =====
        public bool IniciarSesion(string usuario, string clave)
        {
            return cSesion.LoginUser(usuario, clave);
        }

        // True si entró con una clave provisoria y debe elegir la definitiva.
        public bool DebeCambiarClave(string usuario, string clave)
        {
            return cSesion.DebeCambiarClave(usuario, clave);
        }

        // Id del usuario que inició sesión (null si no hay ninguno).
        public int? IdUsuarioActual
        {
            get { return cAuditoria.IdUsuarioActual; }
        }

        public Usuarios ObtenerUsuario(string usuario)
        {
            return cSesion.GetUsuario(usuario);
        }

        // ===== Auditoría de sesión =====
        public void RegistrarInicioSesion(Usuarios usuario)
        {
            cAuditoria.RegistrarInicioSesion(usuario);
        }

        public void RegistrarCierreSesion()
        {
            cPermisos.Limpiar();
            cAuditoria.RegistrarCierreSesion();
        }

        // ===== Permisos del usuario =====
        // Carga (y arma el árbol de) los permisos efectivos del usuario.
        public void CargarPermisos(int idUsuario)
        {
            cPermisos.GetPermisosLogin(idUsuario);
        }

        // Verifica si el usuario logueado tiene un permiso.
        public bool TienePermiso(string nombrePermiso)
        {
            return cPermisos.valiPermiso(nombrePermiso);
        }

        // Solo el administrador puede asignar grupos y permisos a un usuario.
        // Sin sesión iniciada (alta desde el login) siempre devuelve false.
        public bool PuedeAsignarPermisos()
        {
            return TienePermiso("Administrar permisos de usuario");
        }

        public List<Formularios> FormulariosDelUsuario(int idUsuario)
        {
            return cPermisos.GetFormulariosUsuario(idUsuario);
        }

        public List<Modulos> ModulosDelUsuario(int idUsuario)
        {
            return cPermisos.GetModulosUsuario(idUsuario);
        }
    }
}
