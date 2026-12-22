using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Trabajo_de_Campo_y_Diploma.Vista.Seguridad.Usuarios
{
    public partial class Gestionar_usuarios : Form
    {
        private static Gestionar_usuarios instancia;
        Controladora.Usuario cUsuario = Controladora.Usuario.Obtener_instancia();
        private List<Modelo.Usuarios> Usuarios;
        private List<Modelo.Usuarios> UsuariosFiltrados;
        private Modelo.Usuarios Usuario;
        private int id_usuario;
        private int index;
        Controladora.Seguridad.FachadaSeguridad cSeguridad = Controladora.Seguridad.FachadaSeguridad.Obtener_instancia();

        public static Gestionar_usuarios Obtener_instancia()
        {
            if (instancia == null)
            {
                instancia = new Gestionar_usuarios();
            }
            if (instancia.IsDisposed)
            {
                instancia = new Gestionar_usuarios();
            }
            instancia.BringToFront();
            return instancia;
        }
        private Gestionar_usuarios()
        {
            InitializeComponent();
            ConfigurarPermisosBotones();
            Usuarios = cUsuario.getUsuarios();
            filtrar();
            comboBoxfiltro.Items.Add("DNI");
            comboBoxfiltro.Items.Add("Nombre");
            comboBoxfiltro.SelectedIndex = 0;
            buttonEliminar.Enabled = false;
            buttonModificar.Enabled = false;
            buttonClave.Enabled = false;
            checkBoxSoloHabilitados.Checked = true;
            dataUsuarios.Columns[0].Visible = false;
            dataUsuarios.Columns[8].Visible = false;
            dataUsuarios.Columns[9].Visible = false;
        }

        private void ConfigurarPermisosBotones()
        {
            buttonAgregar.Visible = cSeguridad.TienePermiso("Agregar usuario");
            buttonModificar.Visible = cSeguridad.TienePermiso("Modificar usuario");
            buttonEliminar.Visible = cSeguridad.TienePermiso("Eliminar usuario");
            buttonClave.Visible = cSeguridad.TienePermiso("Resetear clave");
        }

        private void Gestionar_usuarios_Load(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void Eliminar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Está seguro que desea eliminar el usuario?", "Eliminar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                UsuariosFiltrados = Usuarios;
                Usuario = new Modelo.Usuarios();
                Usuario = UsuariosFiltrados.Where(cliente => cliente.id_usuario == id_usuario).FirstOrDefault();
                cUsuario.eliminarUsuario(Usuario);
                Usuarios = cUsuario.getUsuarios();
                filtrar();
            }
        }

        private void buttonAgregar_Click(object sender, EventArgs e)
        {
            using (Form ventas = detalle_usuario.Obtener_instancia(0))
                ventas.ShowDialog();
            Usuarios = cUsuario.getUsuarios();
            filtrar();
        }

        private void buttonModificar_Click(object sender, EventArgs e)
        {
            using (Form form = detalle_usuario.Obtener_instancia(id_usuario))
                form.ShowDialog();
            Usuarios = cUsuario.getUsuarios();
            filtrar();
        }

        private void dataUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            ActualizarSeleccion();
        }

        private void dataUsuarios_SelectionChanged(object sender, EventArgs e)
        {
            ActualizarSeleccion();
        }

        // Activa los botones y guarda el id del usuario de la fila seleccionada.
        private void ActualizarSeleccion()
        {
            var fila = dataUsuarios.CurrentRow;
            bool hayFila = fila != null && fila.Cells[0].Value != null;

            buttonEliminar.Enabled = hayFila;
            buttonModificar.Enabled = hayFila;
            buttonClave.Enabled = hayFila;

            if (hayFila)
            {
                index = fila.Index;
                id_usuario = Convert.ToInt32(fila.Cells[0].Value);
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
            if (checkBoxSoloHabilitados.Checked)
            {
                filtrar();
            }
            else
            {
                filtrar();
            }
        }

        public void filtrar()
        {
            UsuariosFiltrados = cUsuario.getUsuarios();
            if (comboBoxfiltro.Text == "Nombre" && !string.IsNullOrWhiteSpace(textBoxNombre.Text))
            {
                UsuariosFiltrados = UsuariosFiltrados.Where(cliente => (cliente.nombre ?? "").ToLower().Contains(textBoxNombre.Text.ToLower()) && cliente.estado == checkBoxSoloHabilitados.Checked).ToList();
                dataUsuarios.DataSource = UsuariosFiltrados;
            }
            else if (comboBoxfiltro.Text == "DNI" && !string.IsNullOrWhiteSpace(textBoxNombre.Text))
            {
                string busquedaDni = textBoxNombre.Text.Trim().ToLower();

                UsuariosFiltrados = UsuariosFiltrados
                    .Where(cliente =>
                    {
                        if (cliente.dni == null)
                            return false;

                        // Eliminar puntos/guiones para comparar solo números
                        string dniLimpio = cliente.dni.ToString().ToLower()
                            .Replace(".", "")
                            .Replace("-", "");

                        string busquedaLimpia = busquedaDni
                            .Replace(".", "")
                            .Replace("-", "");

                        return dniLimpio.Contains(busquedaLimpia) &&
                               cliente.estado == checkBoxSoloHabilitados.Checked;
                    })
                    .ToList();

                dataUsuarios.DataSource = UsuariosFiltrados;
            }
            else
            {
                dataUsuarios.DataSource = UsuariosFiltrados.Where(cliente => cliente.estado == checkBoxSoloHabilitados.Checked).ToList();
            }

        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonClave_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Está seguro que desea resetear la clave del usuario?", "Modificar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                UsuariosFiltrados = Usuarios;
                Usuario = new Modelo.Usuarios();
                Usuario = UsuariosFiltrados.Where(cliente => cliente.id_usuario == id_usuario).FirstOrDefault();
                string clave = cUsuario.AsignarClaveProvisoria(Usuario);
                cUsuario.modificarUsuario(Usuario);
                MessageBox.Show("Clave provisoria de '" + Usuario.usuario + "': " + clave +
                    "\r\n\r\nInfórmesela al usuario: la va a necesitar para entrar y elegir su contraseña.",
                    "Clave reseteada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Usuarios = cUsuario.getUsuarios();
                filtrar();
            }
        }
    }
}
