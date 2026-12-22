using System;
using System.Linq;
using System.Windows.Forms;

namespace Trabajo_de_Campo_y_Diploma.Vista.Produccion
{
    public partial class Gestionar_Orden_de_Fabricacion : Form
    {
        private static Gestionar_Orden_de_Fabricacion instancia;
        private Controladora.OrdenFabricacion cOrden = Controladora.OrdenFabricacion.Obtener_instancia();
        private Controladora.Seguridad.FachadaSeguridad cSeguridad =
            Controladora.Seguridad.FachadaSeguridad.Obtener_instancia();
        private Modelo.Usuarios usuarioActual;

        // Permisos del usuario sobre esta pantalla
        private bool puedeCrear;
        private bool puedeEliminar;
        private bool puedeCambiarEstado;

        // Patrón State: estado de la orden seleccionada (define transiciones válidas).
        private Controladora.Produccion.ContextoEstadoOrden estadoContexto;

        public static Gestionar_Orden_de_Fabricacion Obtener_instancia(Modelo.Usuarios usuarioActual)
        {
            if (instancia == null || instancia.IsDisposed)
                instancia = new Gestionar_Orden_de_Fabricacion(usuarioActual);
            instancia.usuarioActual = usuarioActual;
            instancia.BringToFront();
            return instancia;
        }

        private Gestionar_Orden_de_Fabricacion(Modelo.Usuarios usuarioActual)
        {
            InitializeComponent();
            this.usuarioActual = usuarioActual;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            ConfigurarPermisos();
            // El combo de estados se llena según las transiciones válidas de la orden
            // seleccionada (patrón State), no con todos los estados.
            CargarOrdenes();
        }

        // Muestra cada acción según el permiso del usuario. Por ejemplo, "Mano de Obra"
        // solo puede cambiar el estado: no ve Nueva Orden ni Eliminar.
        private void ConfigurarPermisos()
        {
            puedeCrear = cSeguridad.TienePermiso("Crear orden de fabricacion");
            puedeEliminar = cSeguridad.TienePermiso("Eliminar orden de fabricacion");
            puedeCambiarEstado = cSeguridad.TienePermiso("Cambiar estado orden de fabricacion");

            btnNueva.Visible = puedeCrear;
            btnEliminar.Visible = puedeEliminar;
            lblEstadoNuevo.Visible = puedeCambiarEstado;
            comboEstado.Visible = puedeCambiarEstado;
            btnCambiarEstado.Visible = puedeCambiarEstado;
        }

        private void CargarOrdenes()
        {
            dataOrdenes.Rows.Clear();
            dataDetalle.Rows.Clear();

            var ordenes = cOrden.ObtenerOrdenes();
            foreach (var o in ordenes)
            {
                string usuario = o.Usuario != null ? o.Usuario.usuario : "(s/d)";
                string cliente = o.Cliente != null ? o.Cliente.nombre : "(s/d)";
                dataOrdenes.Rows.Add(o.OrdenFabricacionId, usuario, cliente, o.descripcion, o.estado);
            }

            ActualizarBotones();
        }

        private void ActualizarBotones()
        {
            bool hay = dataOrdenes.CurrentRow != null && dataOrdenes.Rows.Count > 0;
            bool hayTransiciones = estadoContexto != null && estadoContexto.Transiciones().Count > 0;

            // El estado manda: una orden Completada no se puede eliminar ni transicionar.
            btnEliminar.Enabled = hay && (estadoContexto == null || estadoContexto.PuedeEliminar());
            btnCambiarEstado.Enabled = hay && hayTransiciones;
        }

        private int? OrdenSeleccionadaId()
        {
            if (dataOrdenes.CurrentRow == null) return null;
            var v = dataOrdenes.CurrentRow.Cells[colCodigo.Index].Value;
            if (v == null) return null;
            return Convert.ToInt32(v);
        }

        private void dataOrdenes_SelectionChanged(object sender, EventArgs e)
        {
            int? id = OrdenSeleccionadaId();
            dataDetalle.Rows.Clear();
            estadoContexto = null;

            if (id.HasValue)
            {
                var orden = cOrden.ObtenerOrdenConLineas(id.Value);
                if (orden != null)
                {
                    if (orden.Linea_Orden_de_Fabricaciones != null)
                    {
                        foreach (var linea in orden.Linea_Orden_de_Fabricaciones)
                        {
                            string desc = linea.Producto != null ? linea.Producto.descripcion : "";
                            dataDetalle.Rows.Add(linea.ProductoId, desc, linea.Cantidad);
                        }
                    }

                    // Patrón State: el combo ofrece SOLO las transiciones válidas
                    // desde el estado actual de esta orden.
                    estadoContexto = new Controladora.Produccion.ContextoEstadoOrden(orden.estado);
                    comboEstado.DataSource = estadoContexto.Transiciones();
                }
            }
            else
            {
                comboEstado.DataSource = new System.Collections.Generic.List<string>();
            }

            ActualizarBotones();
        }

        private void btnNueva_Click(object sender, EventArgs e)
        {
            using (var form = new detalle_orden_fabricacion(usuarioActual))
            {
                form.ShowDialog();
            }
            CargarOrdenes();
        }

        private void btnCambiarEstado_Click(object sender, EventArgs e)
        {
            int? id = OrdenSeleccionadaId();
            if (!id.HasValue)
            {
                MessageBox.Show("Seleccione una orden.", "Cambiar estado",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string destino = Convert.ToString(comboEstado.SelectedItem);
            if (string.IsNullOrEmpty(destino))
            {
                MessageBox.Show("No hay transiciones de estado disponibles para esta orden.",
                    "Cambiar estado", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                // La controladora valida la transición (lanza si no está permitida).
                cOrden.CambiarEstado(id.Value, destino);
                CargarOrdenes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "No se pudo cambiar el estado",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CargarOrdenes();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int? id = OrdenSeleccionadaId();
            if (!id.HasValue)
            {
                MessageBox.Show("Seleccione una orden.", "Eliminar",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show($"¿Eliminar la orden de fabricación N° {id.Value}?", "Eliminar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                cOrden.EliminarOrden(id.Value);
                CargarOrdenes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
