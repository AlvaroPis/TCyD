using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Trabajo_de_Campo_y_Diploma.Vista.Seguridad.grupo
{
    public partial class Gestionar_grupos : Form
    {
        private static Gestionar_grupos instancia;
        Controladora.Seguridad.Grupo cGrupo = Controladora.Seguridad.Grupo.Obtener_instancia();
        Controladora.Seguridad_composite.PermisoGrupo cPermisoGrupo = Controladora.Seguridad_composite.PermisoGrupo.Obtener_instancia();
        private List<Modelo.Grupos> grupos;
        private List<Modelo.Grupos> gruposFiltrados;
        private Modelo.Grupos grupo;
        private int id_grupo;
        private int index;

        public static Gestionar_grupos Obtener_instancia()
        {
            if (instancia == null)
            {
                instancia = new Gestionar_grupos();
            }
            if (instancia.IsDisposed)
            {
                instancia = new Gestionar_grupos();
            }
            instancia.BringToFront();
            return instancia;
        }
        private Gestionar_grupos()
        {
            InitializeComponent();
            grupos = cGrupo.getGrupos();
            ConfigurarPermisosBotones();
            filtrar();
            comboBoxfiltro.Items.Add("Nombre");
            comboBoxfiltro.SelectedIndex = 0;
            checkBoxSoloHabilitados.Checked = true;
            buttonAgregar.Enabled = true;
            buttonEliminar.Enabled = false;
            buttonModificar.Enabled = false;
            checkBoxSoloHabilitados.Checked = true;
            dataClientes.Columns[0].Visible = false;
            dataClientes.Columns[3].Visible = false;
            dataClientes.Columns[4].Visible = false;
        }

        private void ConfigurarPermisosBotones()
        {
            buttonAgregar.Visible = cPermisoGrupo.valiPermiso("Agregar grupo");
            buttonModificar.Visible = cPermisoGrupo.valiPermiso("Modificar grupo");
            buttonEliminar.Visible = cPermisoGrupo.valiPermiso("Eliminar grupo");
        }

        private void Gestionar_grupos_Load(object sender, EventArgs e)
        {

        }

        private void buttonAgregar_Click(object sender, EventArgs e)
        {
            using (Form grupo = detalle_grupo.Obtener_instancia(0))
                grupo.ShowDialog();
            refrescar();
        }

        private void buttonEliminar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Está seguro que desea eliminar el grupo?", "Eliminar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                gruposFiltrados = grupos;
                grupo = new Modelo.Grupos();
                grupo = gruposFiltrados.Where(grupo => grupo.id_grupo == id_grupo).FirstOrDefault();
                cGrupo.eliminarGrupo(grupo);
                filtrar();
            }
        }

        private void dataClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ActualizarSeleccion();
        }

        private void dataClientes_SelectionChanged(object sender, EventArgs e)
        {
            ActualizarSeleccion();
        }

        // Activa los botones y guarda el id del grupo de la fila seleccionada.
        private void ActualizarSeleccion()
        {
            var fila = dataClientes.CurrentRow;
            bool hayFila = fila != null && fila.Cells[0].Value != null;

            buttonEliminar.Enabled = hayFila;
            buttonModificar.Enabled = hayFila;

            if (hayFila)
            {
                index = fila.Index;
                id_grupo = Convert.ToInt32(fila.Cells[0].Value);
            }
        }

        private void textBoxNombre_TextChanged(object sender, EventArgs e)
        {
            filtrar();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            textBoxNombre.Text = "";
            filtrar();
        }

        private void checkBoxSoloHabilitados_CheckedChanged(object sender, EventArgs e)
        {
            filtrar();
        }

        private void filtrar()
        {
            gruposFiltrados = cGrupo.getGrupos();
            if (comboBoxfiltro.Text == "Nombre" && textBoxNombre.Text != "")
            {
                gruposFiltrados = gruposFiltrados.Where(grupo => (grupo.grupo_nombre ?? "").ToLower().Contains(textBoxNombre.Text.ToLower()) && grupo.estado == checkBoxSoloHabilitados.Checked).ToList();
            }
            else
            {
                gruposFiltrados = gruposFiltrados.Where(grupo => grupo.estado == checkBoxSoloHabilitados.Checked).ToList();
            }
            dataClientes.DataSource = gruposFiltrados;
        }

        private void refrescar()
        {
            grupos = cGrupo.getGrupos();
            filtrar();
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonModificar_Click(object sender, EventArgs e)
        {
            using (Form grupo = detalle_grupo.Obtener_instancia(id_grupo))
                grupo.ShowDialog();
            refrescar();
        }
    }
}
