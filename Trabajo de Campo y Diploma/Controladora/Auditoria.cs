using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using Trabajo_de_Campo_y_Diploma.Modelo;

namespace Trabajo_de_Campo_y_Diploma.Controladora
{
    // Una fila del reporte de inicios y cierres de sesión.
    public class FilaAuditoriaSesion
    {
        public DateTime fecha_hora { get; set; }
        public string usuario { get; set; }
        public string tipo_evento { get; set; }
        public string equipo { get; set; }
    }

    // Una fila del reporte de trazabilidad: un campo que cambió.
    public class FilaAuditoriaOrden
    {
        public DateTime fecha_hora { get; set; }
        public string usuario { get; set; }
        public int OrdenFabricacionId { get; set; }
        public string accion { get; set; }
        public string tabla { get; set; }
        public int id_registro { get; set; }
        public string campo { get; set; }
        public string valor_anterior { get; set; }
        public string valor_nuevo { get; set; }
    }

    // Auditoría del sistema: sesiones y trazabilidad de órdenes de fabricación.
    // Los cambios de las órdenes los registran los triggers de la base
    // (ver BaseDeDatos/Auditoria.sql); acá se les informa quién está operando.
    public class Auditoria
    {
        private static Auditoria instancia;
        private Usuarios usuarioActual;

        public static Auditoria Obtener_instancia()
        {
            if (instancia == null)
                instancia = new Auditoria();
            return instancia;
        }
        private Auditoria() { }

        // Id del usuario que inició sesión (null si no hay ninguno).
        public int? IdUsuarioActual
        {
            get { return usuarioActual != null ? usuarioActual.id_usuario : (int?)null; }
        }

        // Registra el inicio de sesión y recuerda quién está operando.
        public void RegistrarInicioSesion(Usuarios usuario)
        {
            RegistrarSesion(usuario.id_usuario, "LOGIN");
            usuarioActual = usuario;
        }

        // Registra el cierre de la sesión actual (si hay una abierta).
        public void RegistrarCierreSesion()
        {
            if (usuarioActual == null) return;
            int id = usuarioActual.id_usuario;
            usuarioActual = null;
            RegistrarSesion(id, "LOGOUT");
        }

        private void RegistrarSesion(int idUsuario, string evento)
        {
            using (var ctx = new Contexto())
            {
                ctx.Database.ExecuteSqlCommand(
                    "EXEC dbo.usp_RegistrarSesion @id_usuario, @tipo_evento",
                    new SqlParameter("@id_usuario", idUsuario),
                    new SqlParameter("@tipo_evento", evento));
            }
        }

        // Abre un contexto cuya conexión ya sabe qué usuario está operando.
        // La conexión queda abierta hasta el Dispose: si se cerrara antes,
        // SQL Server olvidaría el usuario y el trigger no podría registrarlo.
        public Contexto CrearContextoAuditado()
        {
            var ctx = new Contexto();
            try
            {
                ctx.Database.Connection.Open();
                ctx.Database.ExecuteSqlCommand(
                    "EXEC dbo.usp_EstablecerUsuarioAuditoria @id_usuario",
                    ParametroEntero("@id_usuario", usuarioActual != null ? usuarioActual.id_usuario : (int?)null));
                return ctx;
            }
            catch
            {
                ctx.Dispose();
                throw;
            }
        }

        public List<FilaAuditoriaSesion> ReporteSesiones(DateTime desde, DateTime hasta, int? idUsuario)
        {
            using (var ctx = new Contexto())
            {
                return ctx.Database.SqlQuery<FilaAuditoriaSesion>(
                    "EXEC dbo.usp_ReporteSesiones @desde, @hasta, @id_usuario",
                    new SqlParameter("@desde", desde.Date),
                    new SqlParameter("@hasta", hasta.Date),
                    ParametroEntero("@id_usuario", idUsuario)).ToList();
            }
        }

        public List<FilaAuditoriaOrden> ReporteOrdenes(DateTime desde, DateTime hasta, int? idOrden, int? idUsuario)
        {
            using (var ctx = new Contexto())
            {
                return ctx.Database.SqlQuery<FilaAuditoriaOrden>(
                    "EXEC dbo.usp_ReporteOrdenes @desde, @hasta, @id_orden, @id_usuario",
                    new SqlParameter("@desde", desde.Date),
                    new SqlParameter("@hasta", hasta.Date),
                    ParametroEntero("@id_orden", idOrden),
                    ParametroEntero("@id_usuario", idUsuario)).ToList();
            }
        }

        // Usuarios para el filtro del reporte.
        public List<Usuarios> ObtenerUsuarios()
        {
            using (var ctx = new Contexto())
            {
                return ctx.Usuarios.AsNoTracking().OrderBy(u => u.usuario).ToList();
            }
        }

        private static SqlParameter ParametroEntero(string nombre, int? valor)
        {
            return new SqlParameter(nombre, SqlDbType.Int) { Value = (object)valor ?? DBNull.Value };
        }
    }
}
