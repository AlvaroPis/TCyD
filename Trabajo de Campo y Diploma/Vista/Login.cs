using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Trabajo_de_Campo_y_Diploma.Vista
{
    public partial class Login : Form
    {
        private static Login instancia;
        Modelo.Usuarios usuario = new Modelo.Usuarios();
        Controladora.Usuario cUsuario = Controladora.Usuario.Obtener_instancia();

        public static Login Obtener_instancia(Modelo.Usuarios usuario)
        {
            // Siempre se crea de nuevo: si se reutilizara la ventana, la clave se
            // guardaría en el usuario que la abrió la primera vez.
            if (instancia != null && !instancia.IsDisposed)
                instancia.Dispose();

            instancia = new Login(usuario);
            instancia.BringToFront();
            return instancia;
        }
        private Login(Modelo.Usuarios usuario)
        {
            InitializeComponent();
            this.usuario = usuario;
            txtPass1.UseSystemPasswordChar = true;
            txtPass2.UseSystemPasswordChar = true;
        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!Comun.MetodosComunes.ValidacionPASSWORD(txtPass1.Text))
            {
                MessageBox.Show("La contraseña debe tener entre 6 y 15 caracteres e incluir al menos una letra y un número",
                    "Información", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPass1.Focus();
                return;
            }

            if (txtPass1.Text == txtPass2.Text)
            {
                cUsuario.CambiarClave(usuario.id_usuario, txtPass2.Text);
                MessageBox.Show("Contraseña guardada correctamente", "Información", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Las contraseñas no coinciden", "Información", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
