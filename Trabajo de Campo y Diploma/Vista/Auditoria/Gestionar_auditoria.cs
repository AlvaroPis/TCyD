using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace Trabajo_de_Campo_y_Diploma.Vista.Auditoria
{
    public partial class Gestionar_auditoria : Form
    {
        private static Gestionar_auditoria instancia;
        private Controladora.Auditoria cAuditoria = Controladora.Auditoria.Obtener_instancia();
        private Controladora.Seguridad.FachadaSeguridad cSeguridad =
            Controladora.Seguridad.FachadaSeguridad.Obtener_instancia();

        private int filaImpresion = 0;
        private string encabezado = "";

        public static Gestionar_auditoria Obtener_instancia()
        {
            if (instancia == null || instancia.IsDisposed)
                instancia = new Gestionar_auditoria();
            instancia.BringToFront();
            return instancia;
        }

        public Gestionar_auditoria()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            // Seguridad adicional: solo quien tiene el permiso puede consultar.
            if (!cSeguridad.TienePermiso("Acceso Gestionar Auditoria"))
            {
                btnGenerar.Enabled = false;
                btnImprimir.Enabled = false;
                lblCantidad.Text = "No tiene permiso para consultar la auditoría.";
                return;
            }

            dtpDesde.Value = DateTime.Today.AddMonths(-1);
            dtpHasta.Value = DateTime.Today;

            try
            {
                var usuarios = new List<Modelo.Usuarios> { new Modelo.Usuarios { id_usuario = 0, usuario = "(Todos)" } };
                usuarios.AddRange(cAuditoria.ObtenerUsuarios());
                comboUsuario.DisplayMember = "usuario";
                comboUsuario.ValueMember = "id_usuario";
                comboUsuario.DataSource = usuarios;
            }
            catch (Exception ex)
            {
                MostrarError(ex);
                return;
            }

            comboReporte.Items.Clear();
            comboReporte.Items.Add("Trazabilidad de órdenes");
            comboReporte.Items.Add("Inicios y cierres de sesión");
            comboReporte.SelectedIndex = 0; // genera el primer reporte
        }

        private void comboReporte_SelectedIndexChanged(object sender, EventArgs e)
        {
            // El número de orden solo filtra la trazabilidad.
            txtOrden.Enabled = comboReporte.SelectedIndex == 0;
            GenerarReporte();
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            GenerarReporte();
        }

        private void GenerarReporte()
        {
            if (dtpDesde.Value.Date > dtpHasta.Value.Date)
            {
                MessageBox.Show("La fecha 'Desde' no puede ser posterior a 'Hasta'.", "Fechas",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool trazabilidad = comboReporte.SelectedIndex == 0;
            int? idOrden = null;
            if (trazabilidad && txtOrden.Text.Trim() != "")
            {
                int numero;
                if (!int.TryParse(txtOrden.Text.Trim(), out numero))
                {
                    MessageBox.Show("El número de orden debe ser un número entero.", "N° de orden",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                idOrden = numero;
            }

            int seleccionado = Convert.ToInt32(comboUsuario.SelectedValue);
            int? idUsuario = seleccionado == 0 ? (int?)null : seleccionado;

            try
            {
                if (trazabilidad)
                {
                    dataAuditoria.DataSource = cAuditoria.ReporteOrdenes(dtpDesde.Value, dtpHasta.Value, idOrden, idUsuario);
                    Titulo("OrdenFabricacionId", "Orden", 50);
                    Titulo("accion", "Acción", 95);
                    Titulo("tabla", "Parte", 50);
                    Titulo("id_registro", "Registro", 60);
                    Titulo("campo", "Dato", 80);
                    Titulo("valor_anterior", "Valor anterior", 130);
                    Titulo("valor_nuevo", "Valor nuevo", 130);
                }
                else
                {
                    dataAuditoria.DataSource = cAuditoria.ReporteSesiones(dtpDesde.Value, dtpHasta.Value, idUsuario);
                    Titulo("tipo_evento", "Evento", 80);
                    Titulo("equipo", "Equipo", 120);
                }
                Titulo("fecha_hora", "Fecha y hora", 150);
                Titulo("usuario", "Usuario", 90);
                dataAuditoria.Columns["fecha_hora"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
            }
            catch (Exception ex)
            {
                MostrarError(ex);
                return;
            }

            lblCantidad.Text = "Registros encontrados: " + dataAuditoria.Rows.Count;

            // Se guarda junto con los datos: si después se tocan los filtros sin
            // volver a generar, lo impreso sigue describiendo lo que muestra la grilla.
            encabezado = comboReporte.Text + "\nPeríodo: " + dtpDesde.Value.ToString("dd/MM/yyyy") +
                         " a " + dtpHasta.Value.ToString("dd/MM/yyyy") + "   Usuario: " + comboUsuario.Text +
                         (idOrden != null ? "   Orden: " + idOrden : "");
        }

        private void Titulo(string columna, string texto, int peso)
        {
            dataAuditoria.Columns[columna].HeaderText = texto;
            dataAuditoria.Columns[columna].FillWeight = peso;
        }

        private void MostrarError(Exception ex)
        {
            MessageBox.Show("No se pudo consultar la auditoría.\r\n\r\n" + ex.GetBaseException().Message,
                "Auditoría", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // ============== IMPRIMIR ==============
        private void btnImprimir_Click(object sender, EventArgs e)
        {
            if (dataAuditoria.Rows.Count == 0)
            {
                MessageBox.Show("Genere un reporte con datos antes de imprimir.", "Imprimir",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (var doc = new PrintDocument())
            using (var preview = new PrintPreviewDialog())
            {
                doc.DocumentName = "Auditoria";
                doc.DefaultPageSettings.Landscape = true;
                // BeginPrint reinicia también al imprimir desde la vista previa.
                doc.BeginPrint += (s, a) => filaImpresion = 0;
                doc.PrintPage += Documento_PrintPage;
                preview.Document = doc;
                preview.Width = 1000;
                preview.Height = 700;
                preview.ShowDialog();
            }
        }

        private void Documento_PrintPage(object sender, PrintPageEventArgs e)
        {
            using (var fTitulo = new Font("Arial", 14, FontStyle.Bold))
            using (var fNormal = new Font("Arial", 8))
            using (var fCab = new Font("Arial", 8, FontStyle.Bold))
            {
                var g = e.Graphics;
                float izq = e.MarginBounds.Left;
                float y = e.MarginBounds.Top;
                float ancho = e.MarginBounds.Width;

                if (filaImpresion == 0)
                {
                    g.DrawString("REPORTE DE AUDITORÍA", fTitulo, Brushes.Black, izq, y);
                    y += 28;
                    g.DrawString(encabezado, fNormal, Brushes.Black, izq, y);
                    y += 34;
                }

                float pesoTotal = 0;
                foreach (DataGridViewColumn col in dataAuditoria.Columns) pesoTotal += col.FillWeight;

                y += DibujarFila(g, fCab, izq, y, ancho, pesoTotal, c => c.HeaderText);
                g.DrawLine(Pens.Black, izq, y, izq + ancho, y);
                y += 4;

                bool primera = true;
                while (filaImpresion < dataAuditoria.Rows.Count)
                {
                    var fila = dataAuditoria.Rows[filaImpresion];
                    Func<DataGridViewColumn, string> texto = c => Convert.ToString(fila.Cells[c.Index].FormattedValue);

                    // Si la fila no entra completa, sigue en la próxima página.
                    if (!primera && y + AltoFila(g, fNormal, ancho, pesoTotal, texto) > e.MarginBounds.Bottom)
                    {
                        e.HasMorePages = true;
                        return;
                    }
                    y += DibujarFila(g, fNormal, izq, y, ancho, pesoTotal, texto);
                    filaImpresion++;
                    primera = false;
                }
                e.HasMorePages = false;
            }
        }

        private float AltoFila(Graphics g, Font fuente, float ancho, float pesoTotal, Func<DataGridViewColumn, string> texto)
        {
            float alto = fuente.GetHeight(g);
            foreach (DataGridViewColumn col in dataAuditoria.Columns)
            {
                int anchoCol = (int)(ancho * col.FillWeight / pesoTotal) - 4;
                alto = Math.Max(alto, g.MeasureString(texto(col), fuente, anchoCol).Height);
            }
            return alto + 3;
        }

        private float DibujarFila(Graphics g, Font fuente, float x, float y, float ancho, float pesoTotal,
            Func<DataGridViewColumn, string> texto)
        {
            float alto = AltoFila(g, fuente, ancho, pesoTotal, texto);
            foreach (DataGridViewColumn col in dataAuditoria.Columns)
            {
                float anchoCol = ancho * col.FillWeight / pesoTotal;
                g.DrawString(texto(col), fuente, Brushes.Black, new RectangleF(x, y, (int)anchoCol - 4, alto));
                x += anchoCol;
            }
            return alto;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
