using System;
using System.Configuration;
using System.Data.SqlClient;

namespace Trabajo_de_Campo_y_Diploma.Controladora
{
    // Genera y restaura respaldos completos de la base (todas las tablas y registros)
    // usando BACKUP DATABASE / RESTORE DATABASE de SQL Server.
    public class Backup
    {
        private static Backup instancia;

        public static Backup Obtener_instancia()
        {
            if (instancia == null)
                instancia = new Backup();
            return instancia;
        }
        private Backup() { }

        // Cadena de conexión de la aplicación (a MiBaseDeDatos).
        private string CadenaApp()
        {
            return ConfigurationManager.ConnectionStrings["Contexto"].ConnectionString;
        }

        private string NombreBase()
        {
            return new SqlConnectionStringBuilder(CadenaApp()).InitialCatalog;
        }

        // Conexión a 'master' (necesaria para backup/restore).
        private string CadenaMaster()
        {
            var b = new SqlConnectionStringBuilder(CadenaApp());
            b.InitialCatalog = "master";
            return b.ConnectionString;
        }

        // Crea un archivo .bak con TODO el contenido de la base y comprueba que sirva.
        public void GenerarBackup(string ruta)
        {
            string db = NombreBase();
            using (var cn = new SqlConnection(CadenaMaster()))
            {
                cn.Open();
                using (var cmd = new SqlCommand(
                    "BACKUP DATABASE [" + db + "] TO DISK = @ruta WITH INIT, FORMAT, CHECKSUM", cn))
                {
                    cmd.Parameters.AddWithValue("@ruta", ruta);
                    cmd.CommandTimeout = 300;
                    cmd.ExecuteNonQuery();
                }
            }
            VerificarBackup(ruta);
        }

        // Comprueba que el archivo esté completo y se pueda leer, sin restaurarlo.
        // Si está dañado, SQL Server devuelve un error y se lanza una excepción.
        public void VerificarBackup(string ruta)
        {
            using (var cn = new SqlConnection(CadenaMaster()))
            {
                cn.Open();
                using (var cmd = new SqlCommand("RESTORE VERIFYONLY FROM DISK = @ruta", cn))
                {
                    cmd.Parameters.AddWithValue("@ruta", ruta);
                    cmd.CommandTimeout = 300;
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Restaura la base desde un archivo .bak, reemplazando los datos actuales.
        public void RestaurarBackup(string ruta)
        {
            string db = NombreBase();

            // Si el archivo está dañado, falla acá y la base actual no se toca.
            VerificarBackup(ruta);

            // Libera las conexiones que la app tenga abiertas contra la base.
            SqlConnection.ClearAllPools();

            using (var cn = new SqlConnection(CadenaMaster()))
            {
                cn.Open();

                // Deja la base en modo exclusivo (cierra otras conexiones).
                using (var cmd = new SqlCommand(
                    "ALTER DATABASE [" + db + "] SET SINGLE_USER WITH ROLLBACK IMMEDIATE", cn))
                {
                    cmd.CommandTimeout = 120;
                    cmd.ExecuteNonQuery();
                }

                try
                {
                    using (var cmd = new SqlCommand(
                        "RESTORE DATABASE [" + db + "] FROM DISK = @ruta WITH REPLACE", cn))
                    {
                        cmd.Parameters.AddWithValue("@ruta", ruta);
                        cmd.CommandTimeout = 300;
                        cmd.ExecuteNonQuery();
                    }
                }
                finally
                {
                    // Vuelve a dejar la base accesible para todos, pase lo que pase.
                    using (var cmd = new SqlCommand(
                        "ALTER DATABASE [" + db + "] SET MULTI_USER", cn))
                    {
                        cmd.CommandTimeout = 120;
                        try { cmd.ExecuteNonQuery(); } catch { }
                    }
                }
            }

            // El contexto en memoria quedó desactualizado tras el restore.
            Modelo.Contexto.Reset();
            SqlConnection.ClearAllPools();
        }
    }
}
