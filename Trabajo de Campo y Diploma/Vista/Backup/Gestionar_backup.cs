using System;
using System.IO;
using System.Windows.Forms;

namespace Trabajo_de_Campo_y_Diploma.Vista.Backup
{
    public partial class Gestionar_backup : Form
    {
        private static Gestionar_backup instancia;
        private Controladora.Backup cBackup = Controladora.Backup.Obtener_instancia();
        private Controladora.Seguridad.FachadaSeguridad cSeguridad =
            Controladora.Seguridad.FachadaSeguridad.Obtener_instancia();

        public static Gestionar_backup Obtener_instancia()
        {
            if (instancia == null || instancia.IsDisposed)
                instancia = new Gestionar_backup();
            instancia.BringToFront();
            return instancia;
        }

        public Gestionar_backup()
        {
            InitializeComponent();
        }

        // Carpeta donde se guardan/leen los respaldos. Debe tener permiso de escritura
        // para el servicio de SQL Server; se usa una subcarpeta propia dentro de
        // Documentos públicos (no la biblioteca "Documents", que el diálogo redirige).
        private string CarpetaBackups()
        {
            string dir = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.CommonDocuments),
                "Backups Sistema");
            try { Directory.CreateDirectory(dir); } catch { }
            return dir;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Seguridad adicional: solo admin (con el permiso) puede operar.
            bool permitido = cSeguridad.TienePermiso("Acceso Gestionar Backup");
            btnGenerar.Enabled = permitido;
            btnRestaurar.Enabled = permitido;
            if (!permitido)
                lblEstado.Text = "No tiene permiso para generar o restaurar respaldos.";
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            using (var sfd = new SaveFileDialog())
            {
                sfd.Title = "Guardar respaldo";
                sfd.Filter = "Respaldo SQL (*.bak)|*.bak";
                sfd.DefaultExt = "bak";
                sfd.InitialDirectory = CarpetaBackups();
                sfd.RestoreDirectory = true;
                sfd.FileName = "MiBaseDeDatos_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".bak";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                try
                {
                    Cursor = Cursors.WaitCursor;
                    cBackup.GenerarBackup(sfd.FileName);
                    lblEstado.Text = "Respaldo generado y verificado en:\r\n" + sfd.FileName;
                    MessageBox.Show("Respaldo generado y verificado correctamente.", "Backup",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    lblEstado.Text = "Error al generar el respaldo.";
                    MessageBox.Show("No se pudo generar el respaldo.\r\n\r\n" + ex.Message +
                        "\r\n\r\nSugerencia: elija una carpeta donde el servicio de SQL Server tenga permiso de escritura " +
                        "(por ejemplo, Documentos públicos).",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    Cursor = Cursors.Default;
                }
            }
        }

        private void btnRestaurar_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Seleccionar respaldo a restaurar";
                ofd.Filter = "Respaldo SQL (*.bak)|*.bak";
                ofd.InitialDirectory = CarpetaBackups();
                ofd.RestoreDirectory = true;

                if (ofd.ShowDialog() != DialogResult.OK) return;

                if (!File.Exists(ofd.FileName))
                {
                    MessageBox.Show("El archivo no existe.", "Restaurar",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var r = MessageBox.Show(
                    "Restaurar REEMPLAZA todos los datos actuales por los del respaldo.\r\n" +
                    "Esta acción no se puede deshacer.\r\n\r\n¿Desea continuar?",
                    "Confirmar restauración", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (r != DialogResult.Yes) return;

                try
                {
                    Cursor = Cursors.WaitCursor;
                    cBackup.RestaurarBackup(ofd.FileName);
                    lblEstado.Text = "Base restaurada desde:\r\n" + ofd.FileName;
                    MessageBox.Show(
                        "Base restaurada correctamente.\r\n\r\n" +
                        "Se recomienda cerrar y volver a abrir la aplicación para refrescar todos los datos.",
                        "Restaurar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    lblEstado.Text = "Error al restaurar.";
                    MessageBox.Show("No se pudo restaurar el respaldo.\r\n\r\n" + ex.Message,
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    Cursor = Cursors.Default;
                }
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
