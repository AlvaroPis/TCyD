using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ModeloPresupuesto = Trabajo_de_Campo_y_Diploma.Modelo.Presupuestos;
using ModeloLineaPresupuesto = Trabajo_de_Campo_y_Diploma.Modelo.Linea_Presupuestos;
using ModeloProducto = Trabajo_de_Campo_y_Diploma.Modelo.Productos;

namespace Trabajo_de_Campo_y_Diploma.Vista.Presupuestos
{
    public partial class Generar_presupuestos : Form
    {
        private static Generar_presupuestos instancia;
        private Controladora.Presupuesto cPresupuesto = Controladora.Presupuesto.Obtener_instancia();
        private Controladora.Seguridad.FachadaSeguridad cSeguridad =
            Controladora.Seguridad.FachadaSeguridad.Obtener_instancia();
        private Controladora.Cliente cCliente = Controladora.Cliente.Obtener_instancia();
        private List<ModeloProducto> productos = new List<ModeloProducto>();
        private decimal total = 0;

        public static Generar_presupuestos Obtener_instancia()
        {
            if (instancia == null || instancia.IsDisposed)
            {
                instancia = new Generar_presupuestos();
            }
            instancia.BringToFront();
            return instancia;
        }

        public Generar_presupuestos()
        {
            InitializeComponent();
        }

        private void Generar_presupuestos_Load(object sender, EventArgs e)
        {
            CargarClientes();
            CargarProductos();
        }

        // Carga el combo con los clientes activos.
        private void CargarClientes()
        {
            var clientes = cCliente.getClientes()
                .Cast<Trabajo_de_Campo_y_Diploma.Modelo.Clientes>()
                .Where(c => c.estado == true)
                .OrderBy(c => c.nombre)
                .ToList();

            comboCliente.DataSource = clientes;
            comboCliente.DisplayMember = "nombre";
            comboCliente.ValueMember = "id_cliente";
            comboCliente.SelectedIndex = clientes.Count > 0 ? 0 : -1;
        }

        // Carga la grilla izquierda con los productos disponibles.
        private void CargarProductos()
        {
            productos = cPresupuesto.ObtenerTodosLosProductos();

            dataProductos.Rows.Clear();
            foreach (var producto in productos)
            {
                dataProductos.Rows.Add(
                    producto.ProductoId,
                    producto.descripcion,
                    producto.costo_producto ?? 0);
            }
        }

        // ======================= AGREGAR =======================
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (dataProductos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto de la lista.",
                    "Agregar producto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int cantidad = (int)numCantidad.Value;
            if (cantidad <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor a cero.",
                    "Agregar producto", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int productoId = Convert.ToInt32(dataProductos.CurrentRow.Cells[colProdCodigo.Index].Value);
            string descripcion = Convert.ToString(dataProductos.CurrentRow.Cells[colProdDescripcion.Index].Value);
            decimal costo;
            decimal.TryParse(Convert.ToString(dataProductos.CurrentRow.Cells[colProdCosto.Index].Value), out costo);

            // Si el producto ya está en el presupuesto, se acumula la cantidad.
            DataGridViewRow existente = null;
            foreach (DataGridViewRow fila in dataPresupuesto.Rows)
            {
                if (Convert.ToInt32(fila.Cells[colCodigo.Index].Value) == productoId)
                {
                    existente = fila;
                    break;
                }
            }

            if (existente != null)
            {
                int cantActual = Convert.ToInt32(existente.Cells[colCantidad.Index].Value);
                int nuevaCant = cantActual + cantidad;
                existente.Cells[colCantidad.Index].Value = nuevaCant;
                existente.Cells[colSubtotal.Index].Value = costo * nuevaCant;
            }
            else
            {
                dataPresupuesto.Rows.Add(
                    productoId,
                    descripcion,
                    cantidad,
                    costo,
                    costo * cantidad);
            }

            CalcularTotal();
            numCantidad.Value = 1;
        }

        // Doble clic en una fila del presupuesto: la quita.
        private void dataPresupuesto_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string desc = Convert.ToString(dataPresupuesto.Rows[e.RowIndex].Cells[colDescripcion.Index].Value);
            if (MessageBox.Show($"¿Quitar \"{desc}\" del presupuesto?", "Quitar producto",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dataPresupuesto.Rows.RemoveAt(e.RowIndex);
                CalcularTotal();
            }
        }

        private void CalcularTotal()
        {
            total = 0;
            foreach (DataGridViewRow fila in dataPresupuesto.Rows)
            {
                decimal subtotal;
                if (decimal.TryParse(Convert.ToString(fila.Cells[colSubtotal.Index].Value), out subtotal))
                    total += subtotal;
            }
            lblTotal.Text = total.ToString("C2");
        }

        // Devuelve las filas del presupuesto como líneas.
        private List<ModeloLineaPresupuesto> ObtenerItems()
        {
            var items = new List<ModeloLineaPresupuesto>();
            foreach (DataGridViewRow fila in dataPresupuesto.Rows)
            {
                int cantidad = Convert.ToInt32(fila.Cells[colCantidad.Index].Value);
                if (cantidad <= 0) continue;

                int productoId = Convert.ToInt32(fila.Cells[colCodigo.Index].Value);
                decimal costo;
                decimal.TryParse(Convert.ToString(fila.Cells[colCosto.Index].Value), out costo);

                items.Add(new ModeloLineaPresupuesto
                {
                    ProductoId = productoId,
                    Cantidad = cantidad,
                    PrecioUnitario = costo,
                    PrecioTotal = costo * cantidad
                });
            }
            return items;
        }

        // ======================= GUARDAR =======================
        private void btnGuardarPresupuesto_Click(object sender, EventArgs e)
        {
            var items = ObtenerItems();
            if (items.Count == 0)
            {
                MessageBox.Show("Agregue al menos un producto al presupuesto.",
                    "Presupuesto vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboCliente.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un cliente para el presupuesto.",
                    "Cliente requerido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int? usuarioId = cSeguridad.IdUsuarioActual;
            if (usuarioId == null)
            {
                MessageBox.Show("Debe iniciar sesión para guardar un presupuesto.",
                    "Sesión requerida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int clienteId = Convert.ToInt32(comboCliente.SelectedValue);

            try
            {
                var nuevoPresupuesto = new ModeloPresupuesto
                {
                    Fecha = DateTime.Now,
                    ClienteId = clienteId,
                    UsuarioId = usuarioId.Value,
                    Total = total,
                    Linea_Presupuestos = new HashSet<ModeloLineaPresupuesto>(items)
                };

                var presupuestoId = cPresupuesto.GuardarPresupuesto(nuevoPresupuesto);
                MessageBox.Show($"Presupuesto #{presupuestoId} guardado con éxito.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                dataPresupuesto.Rows.Clear();
                CalcularTotal();
                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ============== VER PRESUPUESTOS GUARDADOS ==============
        private void btnVerPresupuestos_Click(object sender, EventArgs e)
        {
            using (var form = Gestionar_presupuestos.Obtener_instancia())
                form.ShowDialog();
            CargarProductos();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
