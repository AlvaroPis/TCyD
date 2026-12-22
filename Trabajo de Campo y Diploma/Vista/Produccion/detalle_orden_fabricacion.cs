using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using ModeloProducto = Trabajo_de_Campo_y_Diploma.Modelo.Productos;
using ModeloOrden = Trabajo_de_Campo_y_Diploma.Modelo.Orden_de_Fabricaciones;
using ModeloLinea = Trabajo_de_Campo_y_Diploma.Modelo.Linea_Orden_de_Fabricaciones;

namespace Trabajo_de_Campo_y_Diploma.Vista.Produccion
{
    public partial class detalle_orden_fabricacion : Form
    {
        private Controladora.OrdenFabricacion cOrden = Controladora.OrdenFabricacion.Obtener_instancia();
        private Controladora.Presupuesto cPresupuesto = Controladora.Presupuesto.Obtener_instancia();
        private Controladora.Cliente cCliente = Controladora.Cliente.Obtener_instancia();
        private Modelo.Usuarios usuarioActual;
        private List<ModeloProducto> productos = new List<ModeloProducto>();

        public detalle_orden_fabricacion(Modelo.Usuarios usuarioActual)
        {
            InitializeComponent();
            this.usuarioActual = usuarioActual;
        }

        private void detalle_orden_fabricacion_Load(object sender, EventArgs e)
        {
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            CargarClientes();
            CargarEstados();
            CargarProductos();
        }

        private void CargarClientes()
        {
            var clientes = cCliente.getClientes()
                .Cast<Modelo.Clientes>()
                .Where(c => c.estado == true)
                .OrderBy(c => c.nombre)
                .ToList();
            comboCliente.DataSource = clientes;
            comboCliente.DisplayMember = "nombre";
            comboCliente.ValueMember = "id_cliente";
            comboCliente.SelectedIndex = clientes.Count > 0 ? 0 : -1;
        }

        private void CargarEstados()
        {
            // Toda orden nace Pendiente; el estado se cambia después desde el listado.
            comboEstado.DataSource = new List<string> { new Controladora.Produccion.EstadoPendiente().Nombre };
            comboEstado.SelectedIndex = 0;
            comboEstado.Enabled = false;
        }

        private void CargarProductos()
        {
            productos = cPresupuesto.ObtenerTodosLosProductos();
            dataProductos.Rows.Clear();
            foreach (var p in productos)
                dataProductos.Rows.Add(p.ProductoId, p.descripcion);
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (dataProductos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto.", "Agregar",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int cantidad = (int)numCantidad.Value;
            if (cantidad <= 0) return;

            int productoId = Convert.ToInt32(dataProductos.CurrentRow.Cells[colProdCodigo.Index].Value);
            string descripcion = Convert.ToString(dataProductos.CurrentRow.Cells[colProdDescripcion.Index].Value);

            // Si ya está, acumula la cantidad.
            foreach (DataGridViewRow fila in dataItems.Rows)
            {
                if (Convert.ToInt32(fila.Cells[colItemCodigo.Index].Value) == productoId)
                {
                    fila.Cells[colItemCantidad.Index].Value =
                        Convert.ToInt32(fila.Cells[colItemCantidad.Index].Value) + cantidad;
                    numCantidad.Value = 1;
                    return;
                }
            }

            dataItems.Rows.Add(productoId, descripcion, cantidad);
            numCantidad.Value = 1;
        }

        // Doble clic sobre un item lo quita.
        private void dataItems_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            dataItems.Rows.RemoveAt(e.RowIndex);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (comboCliente.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un cliente.", "Falta cliente",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dataItems.Rows.Count == 0)
            {
                MessageBox.Show("Agregue al menos un producto a fabricar.", "Sin productos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var lineas = new List<ModeloLinea>();
            foreach (DataGridViewRow fila in dataItems.Rows)
            {
                lineas.Add(new ModeloLinea
                {
                    ProductoId = Convert.ToInt32(fila.Cells[colItemCodigo.Index].Value),
                    Cantidad = Convert.ToInt32(fila.Cells[colItemCantidad.Index].Value)
                });
            }

            try
            {
                var orden = new ModeloOrden
                {
                    Fecha = DateTime.Now,
                    ClienteId = Convert.ToInt32(comboCliente.SelectedValue),
                    UsuarioId = usuarioActual != null ? usuarioActual.id_usuario : 1,
                    descripcion = txtDescripcion.Text,
                    estado = Convert.ToString(comboEstado.SelectedItem),
                    Linea_Orden_de_Fabricaciones = new HashSet<ModeloLinea>(lineas)
                };

                int id = cOrden.GuardarOrden(orden);
                MessageBox.Show($"Orden de fabricación #{id} creada.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
