using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Trabajo_de_Campo_y_Diploma.Controladora;
using Trabajo_de_Campo_y_Diploma.Controladora.Seguridad;
using Trabajo_de_Campo_y_Diploma.Controladora.Seguridad_composite;
using Trabajo_de_Campo_y_Diploma.Modelo;
using Trabajo_de_Campo_y_Diploma.Vista;
using Trabajo_de_Campo_y_Diploma.Vista.Clientes;
using Trabajo_de_Campo_y_Diploma.Vista.Presupuestos;
using Trabajo_de_Campo_y_Diploma.Vista.Seguridad.grupo;
using Trabajo_de_Campo_y_Diploma.Vista.Seguridad.permisos;
using Trabajo_de_Campo_y_Diploma.Vista.Seguridad.Usuarios;

namespace Trabajo_de_Campo_y_Diploma.Vista 
{
    public partial class Menu : Form
    {
        private static Menu instancia;
        private Modelo.Usuarios usuario;
        private List<Modelo.Formularios> formularios = new List<Modelo.Formularios>();
        private List<Modelo.Modulos> modulos = new List<Modelo.Modulos>();
        Controladora.Seguridad.FachadaSeguridad cSeguridad = Controladora.Seguridad.FachadaSeguridad.Obtener_instancia();
        public static Menu Obtener_instancia(Modelo.Usuarios usuario)
        {
            // Siempre se reconstruye con el usuario que inicia sesión, para que los
            // menús reflejen SUS permisos (y no los del usuario anterior).
            if (instancia != null && !instancia.IsDisposed)
                instancia.Dispose();

            instancia = new Menu(usuario);
            instancia.BringToFront();
            return instancia;
        }
        private Menu(Trabajo_de_Campo_y_Diploma.Modelo.Usuarios usuario)
        {
            InitializeComponent();
            this.usuario = usuario;
            cSeguridad.CargarPermisos(usuario.id_usuario);
            formularios = cSeguridad.FormulariosDelUsuario(usuario.id_usuario);
            modulos = cSeguridad.ModulosDelUsuario(usuario.id_usuario);
            ConfigurarModulos();
            ConfigurarFormularios();
        }

        private void ConfigurarFormularios()
        {
            //Seguridad
            formularioUsuarios.Visible = formularios.Any(f => f.nombre == "Usuarios");
            formularioGrupos.Visible = formularios.Any(f => f.nombre == "Grupos");
            formularioPermiso.Visible = formularios.Any(f => f.nombre == "Permisos");
            //Ventas
            formularioGenerarPresupuesto.Visible = formularios.Any(f => f.nombre == "Generar presupuesto");
            formularioGestionarClientes.Visible = formularios.Any(f => f.nombre == "Gestionar clientes");
            formularioOrdenFabricacion.Visible = formularios.Any(f => f.nombre == "Gestionar Orden de Fabricacion");
            //Reportes
            formularioReportePresupuestos.Visible = formularios.Any(f => f.nombre == "Gestionar Reportes");
            formularioAuditoria.Visible = formularios.Any(f => f.nombre == "Gestionar Auditoria");
        }

        private void ConfigurarModulos()
        {
            moduloSeguridad.Visible = modulos.Any(m => m.nombre == "Seguridad");
            moduloVentas.Visible = modulos.Any(m => m.nombre == "Ventas");
            moduloReportes.Visible = modulos.Any(m => m.nombre == "Reportes");
            moduloBackup.Visible = modulos.Any(m => m.nombre == "Backup");
        }
        // Cada pantalla se abre como diálogo y se libera al cerrarla (using), para que
        // no quede abierta ni conserve los permisos del usuario al cerrar la sesión.
        private void usuariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (Form form = Trabajo_de_Campo_y_Diploma.Vista.Seguridad.Usuarios.Gestionar_usuarios.Obtener_instancia())
                form.ShowDialog();
        }

        private void gestionarClientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (Form form = Gestionar_clientes.Obtener_instancia())
                form.ShowDialog();
        }

        private void gruposToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (Form form = Trabajo_de_Campo_y_Diploma.Vista.Seguridad.grupo.Gestionar_grupos.Obtener_instancia())
                form.ShowDialog();
        }

        private void permisoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (Form form = Trabajo_de_Campo_y_Diploma.Vista.Seguridad.permisos.Gestionar_permisos.Obtener_instancia())
                form.ShowDialog();
        }

        private void Menu_Load(object sender, EventArgs e)
        {
            AcomodarPortada();
        }

        // Centra el bloque logo + texto y, si hace falta, ensancha la ventana
        // para que el nombre no se corte (p. ej. por el escalado de pantalla).
        private void AcomodarPortada()
        {
            int gap = 28;
            Size mSize = TextRenderer.MeasureText(lblMarca.Text, lblMarca.Font);
            Size sSize = TextRenderer.MeasureText(lblSub.Text, lblSub.Font);
            int textW = Math.Max(mSize.Width, sSize.Width);
            int bloqueW = pbLogo.Width + gap + textW;

            // Asegura ancho suficiente (con márgenes).
            int margen = 70;
            int necesario = bloqueW + margen * 2;
            if (this.ClientSize.Width < necesario)
                this.ClientSize = new Size(necesario, this.ClientSize.Height);

            int top = menuStrip2.Bottom;
            int areaH = this.ClientSize.Height - top;
            int startX = (this.ClientSize.Width - bloqueW) / 2;

            // Logo centrado verticalmente en el área.
            pbLogo.Left = startX;
            pbLogo.Top = top + (areaH - pbLogo.Height) / 2;

            // Bloque de texto (marca + subtítulo) centrado verticalmente.
            int textBlockH = mSize.Height + 6 + sSize.Height;
            int textX = startX + pbLogo.Width + gap;
            int textBlockY = top + (areaH - textBlockH) / 2;
            lblMarca.Left = textX;
            lblMarca.Top = textBlockY;
            lblSub.Left = textX + 4;
            lblSub.Top = lblMarca.Bottom + 2;

            // Recentrar la ventana por si cambió el tamaño.
            var wa = Screen.FromControl(this).WorkingArea;
            this.Location = new System.Drawing.Point(
                wa.X + (wa.Width - this.Width) / 2,
                wa.Y + (wa.Height - this.Height) / 2);
        }

        private void menuStrip2_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void formularioUsuarios_Click(object sender, EventArgs e)
        {
            using (Form form = Gestionar_usuarios.Obtener_instancia())
                form.ShowDialog();
        }

        private void formularioGrupos_Click(object sender, EventArgs e)
        {
            using (Form form = Gestionar_grupos.Obtener_instancia())
                form.ShowDialog();
        }

        private void formularioPermiso_Click(object sender, EventArgs e)
        {
            using (Form form = Gestionar_permisos.Obtener_instancia())
                form.ShowDialog();
        }

        private void formularioGestionarClientes_Click(object sender, EventArgs e)
        {
            using (Form form = Gestionar_clientes.Obtener_instancia())
                form.ShowDialog();
        }

        private void generarPresupuestoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (Form form = Generar_presupuestos.Obtener_instancia())
                form.ShowDialog();
        }

        private void formularioOrdenFabricacion_Click(object sender, EventArgs e)
        {
            using (Form form = Trabajo_de_Campo_y_Diploma.Vista.Produccion.Gestionar_Orden_de_Fabricacion.Obtener_instancia(usuario))
                form.ShowDialog();
        }

        private void formularioReportePresupuestos_Click(object sender, EventArgs e)
        {
            using (Form form = Trabajo_de_Campo_y_Diploma.Vista.Reportes.Gestionar_reportes.Obtener_instancia())
                form.ShowDialog();
        }

        private void formularioAuditoria_Click(object sender, EventArgs e)
        {
            using (Form form = Trabajo_de_Campo_y_Diploma.Vista.Auditoria.Gestionar_auditoria.Obtener_instancia())
                form.ShowDialog();
        }

        private void formularioBackup_Click(object sender, EventArgs e)
        {
            using (Form form = Trabajo_de_Campo_y_Diploma.Vista.Backup.Gestionar_backup.Obtener_instancia())
                form.ShowDialog();
        }

        // Dibuja un logo minimalista de carpintería (serrucho sobre un tablón de madera).
        private void pbLogo_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int W = pbLogo.Width, H = pbLogo.Height;

            Color maderaClara = Color.FromArgb(198, 158, 110);
            Color maderaOsc = Color.FromArgb(140, 100, 62);
            Color metal = Color.FromArgb(99, 104, 112);
            Color metalBorde = Color.FromArgb(70, 74, 82);
            Color mango = Color.FromArgb(150, 95, 55);

            // Aro de fondo
            using (var p = new Pen(Color.FromArgb(222, 208, 188), 4f))
                g.DrawEllipse(p, 5, 5, W - 11, H - 11);

            // Tablón de madera (abajo)
            var plank = new RectangleF(W * 0.15f, H * 0.60f, W * 0.70f, H * 0.16f);
            using (var b = new SolidBrush(maderaClara))
                RellenarRedondeado(g, b, plank, 6f);
            using (var p = new Pen(maderaOsc, 1.4f))
            {
                float my = plank.Top + plank.Height / 2f;
                g.DrawLine(p, plank.Left + 8, my, plank.Right - 8, my);
            }

            // Hoja del serrucho + dientes
            float bx = W * 0.15f, by = H * 0.33f, bw = W * 0.50f, bh = H * 0.10f;
            using (var path = new GraphicsPath())
            {
                path.AddLine(bx, by, bx + bw, by);
                path.AddLine(bx + bw, by, bx + bw, by + bh);
                float teethY = by + bh;
                float step = bw / 8f;
                for (float x = bx + bw; x > bx + 0.5f; x -= step)
                {
                    path.AddLine(x, teethY, x - step / 2f, teethY + 7f);
                    path.AddLine(x - step / 2f, teethY + 7f, x - step, teethY);
                }
                path.CloseFigure();
                using (var b = new SolidBrush(metal)) g.FillPath(b, path);
                using (var p = new Pen(metalBorde, 1.2f)) g.DrawPath(p, path);
            }

            // Mango del serrucho (a la derecha)
            var mangoRect = new RectangleF(bx + bw - 3, by - 6, W * 0.22f, bh + 14);
            using (var b = new SolidBrush(mango)) RellenarRedondeado(g, b, mangoRect, 9f);
            using (var b = new SolidBrush(Color.White))
                g.FillEllipse(b, mangoRect.X + mangoRect.Width * 0.42f, mangoRect.Y + mangoRect.Height * 0.30f, 13, 15);
        }

        private void RellenarRedondeado(Graphics g, Brush b, RectangleF r, float radio)
        {
            using (var path = new GraphicsPath())
            {
                float d = radio * 2f;
                path.AddArc(r.X, r.Y, d, d, 180, 90);
                path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
                path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
                path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
                path.CloseFigure();
                g.FillPath(b, path);
            }
        }

        private void moduloSeguridad_Click(object sender, EventArgs e)
        {

        }
    }
}
