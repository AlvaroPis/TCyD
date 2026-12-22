using System;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace Trabajo_de_Campo_y_Diploma.Vista.Reportes
{
    public partial class Gestionar_reportes : Form
    {
        private static Gestionar_reportes instancia;
        private Controladora.Reporte cReporte = Controladora.Reporte.Obtener_instancia();

        private string tituloReporte = "";
        private string resumenTexto = "";
        private int filaImpresion = 0;

        public static Gestionar_reportes Obtener_instancia()
        {
            if (instancia == null || instancia.IsDisposed)
                instancia = new Gestionar_reportes();
            instancia.BringToFront();
            return instancia;
        }

        public Gestionar_reportes()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            comboReporte.Items.Clear();
            comboReporte.Items.Add("Producción por estado y producto");
            comboReporte.Items.Add("Conversión de presupuestos por cliente");
            comboReporte.SelectedIndex = 0;

            dtpDesde.Value = DateTime.Today.AddMonths(-12);
            dtpHasta.Value = DateTime.Today;

            ConfigurarChart();
            GenerarReporte();
        }

        private void ConfigurarChart()
        {
            chart1.ChartAreas.Clear();
            chart1.Series.Clear();
            chart1.Titles.Clear();
            chart1.Legends.Clear();

            chart1.ChartAreas.Add(new ChartArea("area"));
            chart1.Legends.Add(new Legend("leyenda") { Docking = Docking.Bottom });

            var serie = new Series("datos")
            {
                ChartType = SeriesChartType.Pie,
                Legend = "leyenda",
                IsValueShownAsLabel = false
            };
            // Muestra el porcentaje sobre cada porción.
            serie.Label = "#PERCENT{P0}";
            serie["PieLabelStyle"] = "Outside";
            chart1.Series.Add(serie);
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

            var serie = chart1.Series["datos"];
            serie.Points.Clear();

            if (comboReporte.SelectedIndex == 0)
            {
                tituloReporte = "Producción por estado y producto";
                var res = cReporte.ReporteProduccion(dtpDesde.Value, dtpHasta.Value);

                dataReporte.DataSource = res.Filas;
                FormatearGrillaProduccion();

                // Pizza: unidades por estado
                foreach (var kv in res.PorEstado.Where(k => k.Value > 0))
                {
                    int idx = serie.Points.AddXY(kv.Key, kv.Value);
                    var pt = serie.Points[idx];
                    pt.LegendText = kv.Key;
                    pt.ToolTip = kv.Key + ": " + kv.Value + " unidades (#PERCENT{P1})";
                }
                chart1.Titles.Clear();
                chart1.Titles.Add("Unidades a fabricar por estado");

                resumenTexto = ResumenProduccion(res);
                txtResumen.Text = resumenTexto;
            }
            else
            {
                tituloReporte = "Conversión de presupuestos por cliente";
                var res = cReporte.ReporteConversion(dtpDesde.Value, dtpHasta.Value);

                dataReporte.DataSource = res.Filas;
                FormatearGrillaConversion();

                // Pizza: monto presupuestado por cliente
                foreach (var kv in res.MontoPorCliente.Where(k => k.Value > 0))
                {
                    int idx = serie.Points.AddXY(kv.Key, (double)kv.Value);
                    var pt = serie.Points[idx];
                    pt.LegendText = kv.Key;
                    pt.ToolTip = kv.Key + ": " + kv.Value.ToString("C2") + " (#PERCENT{P1})";
                }
                chart1.Titles.Clear();
                chart1.Titles.Add("Monto presupuestado por cliente");

                resumenTexto = ResumenConversion(res);
                txtResumen.Text = resumenTexto;
            }
        }

        private string Porcentaje(int parte, int total)
        {
            if (total == 0) return "0%";
            return ((double)parte / total).ToString("P1");
        }

        // Conclusiones del reporte de producción.
        private string ResumenProduccion(Controladora.ResultadoProduccion res)
        {
            int pend = res.PorEstado.ContainsKey("Pendiente") ? res.PorEstado["Pendiente"] : 0;
            int comp = res.PorEstado.ContainsKey("Completado") ? res.PorEstado["Completado"] : 0;
            int susp = res.PorEstado.ContainsKey("Suspendido") ? res.PorEstado["Suspendido"] : 0;
            int total = pend + comp + susp;

            if (total == 0)
                return "No hay órdenes de fabricación en el período seleccionado.";

            var sb = new StringBuilder();
            sb.AppendLine("Total de unidades a fabricar: " + total + ".");
            sb.AppendLine("• Pendiente: " + pend + " (" + Porcentaje(pend, total) + ")");
            sb.AppendLine("• Completado: " + comp + " (" + Porcentaje(comp, total) + ")");
            sb.AppendLine("• Suspendido: " + susp + " (" + Porcentaje(susp, total) + ")");

            var masPend = res.Filas.Where(f => f.Pendiente > 0)
                                   .OrderByDescending(f => f.Pendiente).FirstOrDefault();
            if (masPend != null)
                sb.AppendLine("Producto con más unidades pendientes: " + masPend.Producto +
                              " (" + masPend.Pendiente + ").");

            if (susp > 0)
                sb.AppendLine("Atención: hay " + susp + " unidades suspendidas que requieren revisión.");

            return sb.ToString();
        }

        // Conclusiones del reporte de conversión.
        private string ResumenConversion(Controladora.ResultadoConversion res)
        {
            int totalPres = res.Filas.Sum(f => f.Presupuestos);
            decimal totalMonto = res.Filas.Sum(f => f.Monto);
            int totalOrd = res.Filas.Sum(f => f.Ordenes);

            if (totalPres == 0)
                return "No hay presupuestos en el período seleccionado. Órdenes de fabricación generadas: " + totalOrd + ".";

            var sb = new StringBuilder();
            sb.AppendLine("Presupuestos emitidos: " + totalPres + " por un total de " + totalMonto.ToString("C2") + ".");
            sb.AppendLine("Órdenes de fabricación generadas: " + totalOrd + ".");
            // Las órdenes de clientes sin presupuestos no cuentan como conversión.
            double convGlobal = (double)res.Filas.Where(f => f.Presupuestos > 0).Sum(f => f.Ordenes) / totalPres;
            sb.AppendLine("Conversión global: " + convGlobal.ToString("P0") + " (órdenes / presupuestos).");

            var mayorMonto = res.Filas.OrderByDescending(f => f.Monto).FirstOrDefault();
            if (mayorMonto != null)
                sb.AppendLine("Cliente con mayor monto presupuestado: " + mayorMonto.Cliente +
                              " (" + mayorMonto.Monto.ToString("C2") + ").");

            var mejor = res.Filas.Where(f => f.Presupuestos > 0)
                                 .OrderByDescending(f => f.Conversion).FirstOrDefault();
            if (mejor != null)
                sb.AppendLine("Mejor conversión: " + mejor.Cliente + " (" + mejor.Conversion.ToString("P0") + ").");

            var sinConcretar = res.Filas.Where(f => f.Presupuestos > 0 && f.Ordenes == 0).ToList();
            if (sinConcretar.Count > 0)
                sb.AppendLine("Clientes sin concretar (0%): " +
                              string.Join(", ", sinConcretar.Select(f => f.Cliente)) +
                              ". Posible foco comercial.");

            var sinPresupuesto = res.Filas.Where(f => f.Presupuestos == 0).ToList();
            if (sinPresupuesto.Count > 0)
                sb.AppendLine("Clientes con órdenes pero sin presupuestos: " +
                              string.Join(", ", sinPresupuesto.Select(f => f.Cliente)) + ".");

            return sb.ToString();
        }

        private void FormatearGrillaProduccion()
        {
            dataReporte.Columns[0].FillWeight = 180;
            if (dataReporte.Columns.Contains("Producto")) dataReporte.Columns["Producto"].HeaderText = "Producto";
            if (dataReporte.Columns.Contains("Pendiente")) dataReporte.Columns["Pendiente"].HeaderText = "Pendiente";
            if (dataReporte.Columns.Contains("Completado")) dataReporte.Columns["Completado"].HeaderText = "Completado";
            if (dataReporte.Columns.Contains("Suspendido")) dataReporte.Columns["Suspendido"].HeaderText = "Suspendido";
            if (dataReporte.Columns.Contains("Total")) dataReporte.Columns["Total"].HeaderText = "Total";
        }

        private void FormatearGrillaConversion()
        {
            dataReporte.Columns[0].FillWeight = 120;
            if (dataReporte.Columns.Contains("Cliente")) dataReporte.Columns["Cliente"].HeaderText = "Cliente";
            if (dataReporte.Columns.Contains("Presupuestos")) dataReporte.Columns["Presupuestos"].HeaderText = "Presup.";
            if (dataReporte.Columns.Contains("Monto"))
            {
                dataReporte.Columns["Monto"].HeaderText = "Monto ($)";
                dataReporte.Columns["Monto"].DefaultCellStyle.Format = "C2";
            }
            if (dataReporte.Columns.Contains("Ordenes")) dataReporte.Columns["Ordenes"].HeaderText = "Órdenes";
            if (dataReporte.Columns.Contains("Conversion"))
            {
                dataReporte.Columns["Conversion"].HeaderText = "Conversión";
                dataReporte.Columns["Conversion"].DefaultCellStyle.Format = "P0";
            }
        }

        // ============== IMPRIMIR ==============
        private void btnImprimir_Click(object sender, EventArgs e)
        {
            if (dataReporte.Rows.Count == 0)
            {
                MessageBox.Show("Genere un reporte con datos antes de imprimir.", "Imprimir",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var doc = new PrintDocument();
            doc.DocumentName = "Reporte";
            // Se reinicia en cada impresión: también al imprimir desde la vista previa.
            doc.BeginPrint += (s, a) => filaImpresion = 0;
            doc.PrintPage += Documento_PrintPage;

            using (var preview = new PrintPreviewDialog())
            {
                preview.Document = doc;
                preview.Width = 820;
                preview.Height = 640;
                preview.ShowDialog();
            }
        }

        private void Documento_PrintPage(object sender, PrintPageEventArgs e)
        {
            Font fTitulo = new Font("Arial", 16, FontStyle.Bold);
            Font fNormal = new Font("Arial", 9, FontStyle.Regular);
            Font fCab = new Font("Arial", 9, FontStyle.Bold);
            Brush pincel = Brushes.Black;

            int izq = e.MarginBounds.Left;
            int der = e.MarginBounds.Right;
            float y = e.MarginBounds.Top;

            // Encabezado
            if (filaImpresion == 0)
            {
                e.Graphics.DrawString("REPORTE: " + tituloReporte, fTitulo, pincel, izq, y);
                y += 30;
                e.Graphics.DrawString("Período: " + dtpDesde.Value.ToString("dd/MM/yyyy") +
                                      " a " + dtpHasta.Value.ToString("dd/MM/yyyy"), fNormal, pincel, izq, y);
                y += 24;
                e.Graphics.DrawLine(Pens.Black, izq, y, der, y);
                y += 6;
            }

            // Columnas de la grilla
            int cols = dataReporte.Columns.Count;
            // La primera (producto o cliente) es el doble de ancha para que entren los nombres.
            float anchoCol = (der - izq) / (float)(cols + 1);
            Func<int, RectangleF> celda = c => new RectangleF(
                izq + (c == 0 ? 0 : (c + 1) * anchoCol), y, (c == 0 ? 2 : 1) * anchoCol - 4, 18);
            var unaLinea = new StringFormat(StringFormatFlags.NoWrap) { Trimming = StringTrimming.EllipsisCharacter };

            // Cabecera
            for (int c = 0; c < cols; c++)
                e.Graphics.DrawString(dataReporte.Columns[c].HeaderText, fCab, pincel, celda(c), unaLinea);
            y += 20;

            // Filas
            while (filaImpresion < dataReporte.Rows.Count)
            {
                var row = dataReporte.Rows[filaImpresion];
                for (int c = 0; c < cols; c++)
                {
                    string texto = row.Cells[c].FormattedValue != null ? row.Cells[c].FormattedValue.ToString() : "";
                    e.Graphics.DrawString(texto, fNormal, pincel, celda(c), unaLinea);
                }
                y += 18;
                filaImpresion++;

                if (y > e.MarginBounds.Bottom - 260)
                {
                    e.HasMorePages = true;
                    return;
                }
            }

            // Gráfico de pizza debajo de la tabla (última página)
            y += 14;
            e.Graphics.DrawLine(Pens.Black, izq, y, der, y);
            y += 10;

            int anchoGrafico = Math.Min(der - izq, 420);
            // Se dibuja completo y se achica en proporción, con un alto máximo de 230.
            float escala = Math.Min(anchoGrafico / (float)chart1.Width, 230f / chart1.Height);
            float altoGrafico = chart1.Height * escala;
            using (var bmp = new System.Drawing.Bitmap(chart1.Width, chart1.Height))
            {
                chart1.DrawToBitmap(bmp, new Rectangle(0, 0, chart1.Width, chart1.Height));
                e.Graphics.DrawImage(bmp, izq, y, chart1.Width * escala, altoGrafico);
            }
            y += altoGrafico + 16;

            // Conclusiones del reporte (texto)
            e.Graphics.DrawString("Conclusiones:", fCab, pincel, izq, y);
            y += 20;
            var rectResumen = new RectangleF(izq, y, der - izq, e.MarginBounds.Bottom - y);
            e.Graphics.DrawString(resumenTexto, fNormal, pincel, rectResumen);

            e.HasMorePages = false;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
