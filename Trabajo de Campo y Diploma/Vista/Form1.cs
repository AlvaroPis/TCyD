using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Trabajo_de_Campo_y_Diploma.Modelo;
using Trabajo_de_Campo_y_Diploma.Vista;

namespace Trabajo_de_Campo_y_Diploma
{
    public partial class Form1 : Form
    {

        private static Form1 instancia;
        Modelo.Usuarios usuario = new Modelo.Usuarios();
        Controladora.Seguridad.FachadaSeguridad cSeguridad = Controladora.Seguridad.FachadaSeguridad.Obtener_instancia();

        public static Form1 Obtener_instancia()
        {
            if (instancia == null)
                instancia = new Form1();

            if (instancia.IsDisposed)
                instancia = new Form1();

            instancia.BringToFront();
            return instancia;
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Sin datos ingresados: abrir el formulario de alta de usuario
            if (string.IsNullOrWhiteSpace(user.Text) && string.IsNullOrWhiteSpace(password.Text))
            {
                this.Hide();
                using (Form alta = Vista.Seguridad.Usuarios.detalle_usuario.Obtener_instancia(0))
                    alta.ShowDialog();
                this.Show();
                user.Focus();
                return;
            }

            bool ingresa;
            try
            {
                // Clave provisoria (usuario nuevo o clave reseteada): tiene que elegir
                // la definitiva antes de entrar.
                if (cSeguridad.DebeCambiarClave(user.Text, password.Text))
                {
                    this.Hide();
                    using (Form form = Vista.Login.Obtener_instancia(cSeguridad.ObtenerUsuario(user.Text)))
                        form.ShowDialog();
                    this.Show();
                    password.Text = "";
                    password.Focus();
                    return;
                }

                ingresa = cSeguridad.IniciarSesion(user.Text, password.Text);
                if (ingresa)
                    usuario = cSeguridad.ObtenerUsuario(user.Text);
            }
            catch (Exception ex)
            {
                this.Show();
                MessageBox.Show("No se pudo consultar la base de datos.\r\n\r\n" + ex.GetBaseException().Message,
                    "LogIn", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (ingresa)
            {
                // Sin registro de auditoría no se permite el ingreso.
                try
                {
                    cSeguridad.RegistrarInicioSesion(usuario);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo registrar el inicio de sesión.\r\n" +
                        "Verifique que se haya ejecutado el script BaseDeDatos\\Auditoria.sql.\r\n\r\n" +
                        ex.GetBaseException().Message, "Auditoría", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                this.Hide();
                try
                {
                    using (Form form = Vista.Menu.Obtener_instancia(usuario))
                        form.ShowDialog();
                }
                finally
                {
                    // El menú se cerró: termina la sesión.
                    try
                    {
                        cSeguridad.RegistrarCierreSesion();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("No se pudo registrar el cierre de sesión.\r\n\r\n" +
                            ex.GetBaseException().Message, "Auditoría", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    this.Show();
                }
                this.Focus();

                user.Text = "";
                password.Text = "";
                user.Focus();
            }
            else
            {
                MessageBox.Show("Usuario y/o contraseña incorrecto", "LogIn", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
