using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Windows.Forms;
using ModeloPresupuesto = Trabajo_de_Campo_y_Diploma.Modelo.Presupuestos;
using ModeloLineaPresupuesto = Trabajo_de_Campo_y_Diploma.Modelo.Linea_Presupuestos;

namespace Trabajo_de_Campo_y_Diploma.Vista.Presupuestos
{
    public partial class Gestionar_presupuestos : Form
    {
        private static Gestionar_presupuestos instancia;
        private Controladora.Presupuesto cPresupuesto = Controladora.Presupuesto.Obtener_instancia();

        // Presupuesto cargado para imprimir
        private ModeloPresupuesto presupuestoImpresion;
        private int lineaImpresion = 0;

        public static Gestionar_presupuestos Obtener_instancia()
        {
            if (instancia == null || instancia.IsDisposed)
            {
                instancia = new Gestionar_presupuestos();
            }
            instancia.BringToFront();
            return instancia;
        }

        public Gestionar_presupuestos()
        {
            InitializeComponent();
        }

        private void Gestionar_presupuestos_Load(object sender, EventArgs e)
        {
            CargarPresupuestos();
        }

        private void CargarPresupuestos()
        {
            dataPresupuestos.Rows.Clear();
            dataDetalle.Rows.Clear();

            var presupuestos = cPresupuesto.ObtenerPresupuestos();
            foreach (var p in presupuestos)
            {
                string cliente = p.Cliente != null ? p.Cliente.nombre : "(sin cliente)";
                dataPresupuestos.Rows.Add(
                    p.PresupuestoId,
                    p.Fecha.ToString("dd/MM/yyyy HH:mm"),
                    cliente,
                    p.Total);
            }

            ActualizarBotones();
        }

        private void ActualizarBotones()
        {
            bool hay = dataPresupuestos.CurrentRow != null && dataPresupuestos.Rows.Count > 0;
            btnImprimir.Enabled = hay;
            btnBorrar.Enabled = hay;
        }

        private int? PresupuestoSeleccionadoId()
        {
            if (dataPresupuestos.CurrentRow == null) return null;
            var valor = dataPresupuestos.CurrentRow.Cells[colPresId.Index].Value;
            if (valor == null) return null;
            return Convert.ToInt32(valor);
        }

        // Al cambiar de presupuesto seleccionado, carga su detalle.
        private void dataPresupuestos_SelectionChanged(object sender, EventArgs e)
        {
            int? id = PresupuestoSeleccionadoId();
            dataDetalle.Rows.Clear();

            if (id.HasValue)
            {
                var presupuesto = cPresupuesto.ObtenerPresupuestoConLineas(id.Value);
                if (presupuesto != null && presupuesto.Linea_Presupuestos != null)
                {
                    foreach (var linea in presupuesto.Linea_Presupuestos)
                    {
                        string desc = linea.Producto != null ? linea.Producto.descripcion : "";
                        dataDetalle.Rows.Add(
                            linea.ProductoId,
                            desc,
                            linea.Cantidad,
                            linea.PrecioUnitario,
                            linea.PrecioTotal);
                    }
                }
            }

            ActualizarBotones();
        }

        // ======================= IMPRIMIR =======================
        private void btnImprimir_Click(object sender, EventArgs e)
        {
            int? id = PresupuestoSeleccionadoId();
            if (!id.HasValue)
            {
                MessageBox.Show("Seleccione un presupuesto para imprimir.",
                    "Imprimir", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            presupuestoImpresion = cPresupuesto.ObtenerPresupuestoConLineas(id.Value);
            if (presupuestoImpresion == null)
            {
                MessageBox.Show("No se pudo cargar el presupuesto.",
                    "Imprimir", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var doc = new PrintDocument();
            doc.DocumentName = "Presupuesto " + id.Value;
            // Se reinicia en cada impresión: también al imprimir desde la vista previa.
            doc.BeginPrint += (s, a) => lineaImpresion = 0;
            doc.PrintPage += Documento_PrintPage;

            using (var preview = new PrintPreviewDialog())
            {
                preview.Document = doc;
                preview.Width = 800;
                preview.Height = 600;
                preview.ShowDialog();
            }
        }

        private void Documento_PrintPage(object sender, PrintPageEventArgs e)
        {
            var items = presupuestoImpresion.Linea_Presupuestos.ToList();

            Font fuenteTitulo = new Font("Arial", 18, FontStyle.Bold);
            Font fuenteNormal = new Font("Arial", 10, FontStyle.Regular);
            Font fuenteCabecera = new Font("Arial", 10, FontStyle.Bold);
            Brush pincel = Brushes.Black;

            int izquierda = e.MarginBounds.Left;
            int derecha = e.MarginBounds.Right;
            float y = e.MarginBounds.Top;

            // Encabezado (solo en la primera página)
            if (lineaImpresion == 0)
            {
                e.Graphics.DrawString("PRESUPUESTO N° " + presupuestoImpresion.PresupuestoId, fuenteTitulo, pincel, izquierda, y);
                y += 40;
                e.Graphics.DrawString("Fecha: " + presupuestoImpresion.Fecha.ToString("dd/MM/yyyy HH:mm"), fuenteNormal, pincel, izquierda, y);
                y += 22;
                string cliente = presupuestoImpresion.Cliente != null ? presupuestoImpresion.Cliente.nombre : "(sin cliente)";
                e.Graphics.DrawString("Cliente: " + cliente, fuenteNormal, pincel, izquierda, y);
                y += 28;
                e.Graphics.DrawLine(Pens.Black, izquierda, y, derecha, y);
                y += 6;
            }

            // Posiciones de columnas
            int xCodigo = izquierda;
            int xDesc = izquierda + 70;
            int xCant = izquierda + 300;
            int xCosto = izquierda + 380;
            int xSub = izquierda + 480;

            // Cabecera de columnas
            e.Graphics.DrawString("Código", fuenteCabecera, pincel, xCodigo, y);
            e.Graphics.DrawString("Descripción", fuenteCabecera, pincel, xDesc, y);
            e.Graphics.DrawString("Cant.", fuenteCabecera, pincel, xCant, y);
            e.Graphics.DrawString("Costo", fuenteCabecera, pincel, xCosto, y);
            e.Graphics.DrawString("Subtotal", fuenteCabecera, pincel, xSub, y);
            y += 24;

            // Filas
            while (lineaImpresion < items.Count)
            {
                var item = items[lineaImpresion];
                string descripcion = item.Producto != null ? item.Producto.descripcion : "";

                e.Graphics.DrawString(item.ProductoId.ToString(), fuenteNormal, pincel, xCodigo, y);
                e.Graphics.DrawString(descripcion, fuenteNormal, pincel, xDesc, y);
                e.Graphics.DrawString(item.Cantidad.ToString(), fuenteNormal, pincel, xCant, y);
                e.Graphics.DrawString(item.PrecioUnitario.ToString("C2"), fuenteNormal, pincel, xCosto, y);
                e.Graphics.DrawString(item.PrecioTotal.ToString("C2"), fuenteNormal, pincel, xSub, y);
                y += 22;
                lineaImpresion++;

                if (y > e.MarginBounds.Bottom - 40)
                {
                    e.HasMorePages = true;
                    return;
                }
            }

            // Total (última página)
            y += 10;
            e.Graphics.DrawLine(Pens.Black, izquierda, y, derecha, y);
            y += 8;
            e.Graphics.DrawString("TOTAL: " + presupuestoImpresion.Total.ToString("C2"), fuenteCabecera, pincel, xCosto, y);

            e.HasMorePages = false;
        }

        // ======================= BORRAR =======================
        private void btnBorrar_Click(object sender, EventArgs e)
        {
            int? id = PresupuestoSeleccionadoId();
            if (!id.HasValue)
            {
                MessageBox.Show("Seleccione un presupuesto para borrar.",
                    "Borrar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show($"¿Está seguro que desea borrar el presupuesto N° {id.Value}?",
                "Borrar presupuesto", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                cPresupuesto.EliminarPresupuesto(id.Value);
                MessageBox.Show("Presupuesto borrado.", "Borrar",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                CargarPresupuestos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
