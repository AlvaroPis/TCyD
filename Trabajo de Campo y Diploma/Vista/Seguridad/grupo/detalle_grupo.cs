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
    public partial class detalle_grupo : Form
    {
        private int idGrupo;
        private List<Modelo.Permisos> permisosGrupo = new List<Modelo.Permisos>();
        //Grupo
        private Controladora.Seguridad.Grupo cGrupo = Controladora.Seguridad.Grupo.Obtener_instancia();
        private Modelo.Grupos grupo;
        private Controladora.Seguridad.FachadaSeguridad cSeguridad =
            Controladora.Seguridad.FachadaSeguridad.Obtener_instancia();
        //Permiso
        private Controladora.Seguridad.Permiso cPermiso = Controladora.Seguridad.Permiso.Obtener_instancia();
        List<Modelo.Permisos> listpermisos;
        //Modulo
        private Controladora.Seguridad.Modulo cModulo = Controladora.Seguridad.Modulo.Obtener_instancia();
        //Formulario
        private Controladora.Seguridad.Formulario cFormulario = Controladora.Seguridad.Formulario.Obtener_instancia();
        private static detalle_grupo instancia;

        public static detalle_grupo Obtener_instancia(int id)
        {
            if (instancia == null)
                instancia = new detalle_grupo(id);

            if (instancia.IsDisposed)
                instancia = new detalle_grupo(id);

            instancia.BringToFront();
            return instancia;
        }
        private detalle_grupo(int id)
        {
            InitializeComponent();
            CargarPermisos();
            checkEstado.Checked = true;
            txtnombre.MaxLength = 60; // largo de la columna en la base
            dataUsuariosGrupo.AutoGenerateColumns = false;
            dataUsuariosDisponibles.AutoGenerateColumns = false;
            if (id != 0)
            {
                this.idGrupo = id;
                permisosGrupo = cPermiso.getPermisosGrupo(id);
                grupo = cGrupo.getGrupoId(id).FirstOrDefault();
                checkEstado.Checked = grupo.estado == true;
                txtnombre.Text = grupo.grupo_nombre;
                MarcarPermisos(treeViewPermisos.Nodes, permisosGrupo);
                CargarUsuariosTab();
            }
            else
            {
                // Grupo nuevo todavía sin id: no se pueden asignar usuarios hasta guardarlo.
                btnAgregarUsuario.Enabled = false;
                btnQuitarUsuario.Enabled = false;
                lblNota.Text = "Guarde el grupo primero para poder agregar usuarios.";
            }

            // Solo el administrador puede cambiar los permisos y los usuarios del grupo.
            if (!cSeguridad.PuedeAsignarPermisos())
            {
                tabControl1.TabPages.Remove(tabPage2);
                tabControl1.TabPages.Remove(tabPage3);
            }
        }

        // Carga las grillas de miembros y disponibles del grupo.
        private void CargarUsuariosTab()
        {
            dataUsuariosGrupo.DataSource = cGrupo.getUsuariosDeGrupo(idGrupo);
            dataUsuariosDisponibles.DataSource = cGrupo.getUsuariosFueraDeGrupo(idGrupo);
        }

        private void btnAgregarUsuario_Click(object sender, EventArgs e)
        {
            if (idGrupo == 0 || !cSeguridad.PuedeAsignarPermisos()) return;

            var fila = dataUsuariosDisponibles.CurrentRow;
            if (fila == null)
            {
                MessageBox.Show("Seleccione un usuario disponible.", "Agregar al grupo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var usuario = fila.DataBoundItem as Modelo.Usuarios;
            if (usuario == null) return;

            cGrupo.AsignarUsuarioAGrupo(usuario.id_usuario, idGrupo);
            CargarUsuariosTab();
        }

        private void btnQuitarUsuario_Click(object sender, EventArgs e)
        {
            if (idGrupo == 0 || !cSeguridad.PuedeAsignarPermisos()) return;

            var fila = dataUsuariosGrupo.CurrentRow;
            if (fila == null)
            {
                MessageBox.Show("Seleccione un miembro del grupo.", "Quitar del grupo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var usuario = fila.DataBoundItem as Modelo.Usuarios;
            if (usuario == null) return;

            cGrupo.QuitarUsuarioDeGrupo(usuario.id_usuario, idGrupo);
            CargarUsuariosTab();
        }

        private void MarcarPermisos(TreeNodeCollection nodes, List<Modelo.Permisos> permisosGrupos)
        {
            foreach (TreeNode node in nodes)
            {
                // Verificar si el nombre del permiso del nodo está en la lista de permisos del usuario
                if (permisosGrupos.Any(permiso => permiso.nombre_permiso == node.Text))
                {
                    node.Checked = true; // Marcar el checkbox del nodo
                }
                // Llamar recursivamente a la función para los nodos hijos
                MarcarPermisos(node.Nodes, permisosGrupos);
            }
        }

        private void CargarPermisos()
        {
            try
            {
                // Limpiar nodos previos
                treeViewPermisos.Nodes.Clear();

                // Obtener todos los módulos, formularios y permisos
                List<Modelo.Modulos> listmodulos = cModulo.getModulos();
                List<Modelo.Formularios> listformularios = cFormulario.getFormularios();
                listpermisos = cPermiso.getPermisos().Where(p => p.estado == true).ToList();

                // Iterar sobre cada módulo
                foreach (Modelo.Modulos modulo in listmodulos)
                {
                    // Crear nodo de módulo
                    TreeNode moduloNode = new TreeNode(modulo.nombre);
                    moduloNode.Tag = modulo.id_modulo;

                    // Iterar sobre cada formulario
                    foreach (Modelo.Formularios formulario in listformularios)
                    {
                        // Verificar si el formulario pertenece al módulo actual
                        if (formulario.id_modulo == modulo.id_modulo)
                        {
                            // Crear nodo de formulario
                            TreeNode formularioNode = new TreeNode(formulario.nombre);

                            // Iterar sobre cada permiso
                            foreach (Modelo.Permisos permiso in listpermisos)
                            {
                                // Verificar si el permiso pertenece al formulario actual
                                if (permiso.id_formulario == formulario.id_formulario)
                                {
                                    // Agregar nodo de permiso al nodo de formulario
                                    formularioNode.Nodes.Add(new TreeNode(permiso.nombre_permiso));
                                }
                            }

                            // Agregar nodo de formulario al nodo de módulo
                            moduloNode.Nodes.Add(formularioNode);
                        }
                    }


                    // Agregar nodo de módulo al TreeView
                    treeViewPermisos.Nodes.Add(moduloNode);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void detalle_grupo_Load(object sender, EventArgs e)
        {

        }

        private void treeViewPermisos_AfterCheck(object sender, TreeViewEventArgs e)
        {
            Modelo.Permisos permiso = listpermisos.Where(p => p.nombre_permiso == e.Node.Text).FirstOrDefault();

            if (permiso != null)
            {
                if (e.Node.Checked)
                {
                    if (!permisosGrupo.Any(p => p.id_permiso == permiso.id_permiso))
                    {
                        permisosGrupo.Add(permiso);
                    }
                }
                else
                {
                    permisosGrupo.RemoveAll(p => p.id_permiso == permiso.id_permiso);
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtnombre.Text))
            {
                MessageBox.Show("Escriba el nombre del grupo.", "Grupo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtnombre.Focus();
                return;
            }

            try
            {
                // Los permisos se guardan por id. Si no es administrador, no se tocan.
                List<int> permisoIds = cSeguridad.PuedeAsignarPermisos()
                    ? permisosGrupo.Select(p => p.id_permiso).Distinct().ToList()
                    : null;
                cGrupo.GuardarGrupo(idGrupo, txtnombre.Text.Trim(), checkEstado.Checked, permisoIds);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo guardar el grupo.\r\n\r\n" + ex.GetBaseException().Message,
                    "Grupo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show("Grupo guardado correctamente.");
            this.Close();
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
