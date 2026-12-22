using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Trabajo_de_Campo_y_Diploma.Vista.Seguridad.permisos;

namespace Trabajo_de_Campo_y_Diploma.Vista.Seguridad.permisos
{
    public partial class detalle_permisos : Form
    {
        private static detalle_permisos instancia;
        //Permiso
        private Controladora.Seguridad.Permiso cPermiso = Controladora.Seguridad.Permiso.Obtener_instancia();
        private Modelo.Permisos permiso;
        //Formulario
        private Controladora.Seguridad.Formulario cFormulario = Controladora.Seguridad.Formulario.Obtener_instancia();

        private int id_permiso;

        public static detalle_permisos Obtener_instancia(int id_permiso)
        {
            if (instancia == null)
                instancia = new detalle_permisos(id_permiso);

            if (instancia.IsDisposed)
                instancia = new detalle_permisos(id_permiso);

            instancia.BringToFront();
            return instancia;
        }
        private detalle_permisos(int id_permiso)
        {
            InitializeComponent();
            drpFormulario.DataSource = cFormulario.getFormularios();
            drpFormulario.DisplayMember = "nombre"; // Nombre del campo a mostrar
            drpFormulario.ValueMember = "id_formulario";       // Nombre del campo que representa el valor
            this.id_permiso = id_permiso;
            if (id_permiso != 0)
            {
                permiso = cPermiso.getPermiso(id_permiso).FirstOrDefault();
                txtnombre.Text = permiso.nombre_permiso;
                if (permiso.id_formulario != null)
                    drpFormulario.SelectedValue = permiso.id_formulario;
                checkEstado.Checked = permiso.estado != false;
            }
            else
            {
                checkEstado.Checked = true;
            }
            txtnombre.MaxLength = 50; // largo de la columna en la base
        }

        private void detalle_permisos_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nombre = txtnombre.Text.Trim();
            if (nombre == "" || drpFormulario.SelectedValue == null)
            {
                MessageBox.Show("Complete el nombre y el formulario.", "Permiso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Los permisos se controlan por nombre: no puede haber dos iguales.
            if (cPermiso.getPermisos().Any(p => p.id_permiso != id_permiso &&
                string.Equals(p.nombre_permiso, nombre, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Ya existe un permiso con ese nombre.", "Permiso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (id_permiso == 0)
            {
                permiso = new Modelo.Permisos();
                permiso.nombre_permiso = nombre;
                permiso.estado = checkEstado.Checked;
                permiso.id_formulario = (int)drpFormulario.SelectedValue;
                cPermiso.agregarPermiso(permiso);
            }
            else
            {
                permiso.nombre_permiso = nombre;
                permiso.estado = checkEstado.Checked;
                permiso.id_formulario = (int)drpFormulario.SelectedValue;
                cPermiso.modificarPermiso(permiso);
            }
            MessageBox.Show("Permiso guardado con exito");
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void drpFormulario_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
