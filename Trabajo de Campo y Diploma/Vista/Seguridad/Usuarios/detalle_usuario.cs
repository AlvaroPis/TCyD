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
    public partial class detalle_usuario : Form
    {
        private static detalle_usuario instancia;
        private Controladora.Usuario cUsuario = Controladora.Usuario.Obtener_instancia();
        private Modelo.Usuarios usuario;
        private int id_usuario;

        private List<Modelo.Permisos> listpermisos;
        private List<Modelo.Permisos> permisosUsuario;
        //grupo usuario
        private List<Modelo.Grupos> gruposUsuarioInicial = new List<Modelo.Grupos>();
        private BindingList<Modelo.Grupos> gruposDisponibles;
        private BindingList<Modelo.Grupos> gruposUsuario;
        //Grupo
        private Controladora.Seguridad.Grupo cGrupo = Controladora.Seguridad.Grupo.Obtener_instancia();
        //Permiso
        private Controladora.Seguridad.Permiso cPermiso = Controladora.Seguridad.Permiso.Obtener_instancia();
        //Modulo
        private Controladora.Seguridad.Modulo cModulo = Controladora.Seguridad.Modulo.Obtener_instancia();
        //Formulario
        private Controladora.Seguridad.Formulario cFormulario = Controladora.Seguridad.Formulario.Obtener_instancia();

        private Controladora.Seguridad.FachadaSeguridad cSeguridad =
            Controladora.Seguridad.FachadaSeguridad.Obtener_instancia();

        public static detalle_usuario Obtener_instancia(int id_usuario)
        {
            if (instancia == null)
                instancia = new detalle_usuario(id_usuario);

            if (instancia.IsDisposed)
                instancia = new detalle_usuario(id_usuario);

            instancia.BringToFront();
            return instancia;
        }
        private detalle_usuario(int id_usuario)
        {
            InitializeComponent();
            CargarPermisos();
            // Largos máximos de las columnas de la base.
            foreach (TextBox campo in new[] { txtnombre, txtape, txtUsuario, txtemail })
                campo.MaxLength = 60;
            this.id_usuario = id_usuario;
            if (id_usuario != 0)
            {
                List<int> idsPermisos = cUsuario.getPermisoIdsUsuario(id_usuario);
                permisosUsuario = cPermiso.getPermisos().Where(p => idsPermisos.Contains(p.id_permiso)).ToList();
                //lista de grupos del usuario
                gruposUsuario = new BindingList<Modelo.Grupos>(cGrupo.getGruposUsuarios(id_usuario));
                //lista de grupos disponibles
                //(sin los que ya tiene el usuario)
                gruposDisponibles = new BindingList<Modelo.Grupos>(cGrupo.getGrupos()
                    .Where(g => g.estado == true && !gruposUsuario.Any(x => x.id_grupo == g.id_grupo)).ToList());
                dataGruposDisponibles.DataSource = gruposDisponibles;
                estilosDataGrid(dataGruposDisponibles);

                dataGruposMiembro.DataSource = gruposUsuario;
                estilosDataGrid(dataGruposMiembro);

                usuario = cUsuario.getUsuarioId(id_usuario).FirstOrDefault();
                txtnombre.Text = usuario.nombre;
                txtUsuario.Text = usuario.usuario;
                txtemail.Text = usuario.email;
                txtape.Text = usuario.apellido;
                txtdni.Text = usuario.dni;
                checkEstado.Checked = usuario.estado == true;
                MarcarPermisos(treeViewPermisos.Nodes, permisosUsuario);
            }
            else
            {
                checkEstado.Checked = true; // un usuario nuevo nace activo
                permisosUsuario = new List<Modelo.Permisos>();
                gruposUsuario = new BindingList<Modelo.Grupos>();
                gruposDisponibles = new BindingList<Modelo.Grupos>(cGrupo.getGrupos().Where(g => g.estado == true).ToList());
                dataGruposDisponibles.DataSource = gruposDisponibles;
                estilosDataGrid(dataGruposDisponibles);
                dataGruposMiembro.DataSource = gruposUsuario;
                estilosDataGrid(dataGruposMiembro);
            }

            // Solo el administrador ve las solapas para asignar grupos y permisos.
            if (!cSeguridad.PuedeAsignarPermisos())
            {
                tabControl1.TabPages.Remove(tabPage2);
                tabControl1.TabPages.Remove(tabPage3);
            }
        }

        private void estilosDataGrid(DataGridView data)
        {
            data.Columns[0].Visible = false;
            data.Columns[3].Visible = false;
            data.Columns[4].Visible = false;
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

        private bool ValidarCampos()
        {
            if (txtnombre.Text == "" || txtemail.Text == "" || txtape.Text == "" || txtdni.Text == "" || txtUsuario.Text == "")
            {
                MessageBox.Show("Complete todos los campos", "Error ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!Comun.MetodosComunes.ValidaDNI(txtdni.Text))
            {
                MessageBox.Show("DNI ingresado incorrecto", "Error DNI", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtdni.Focus();
                return false;
            }

            if (!Comun.MetodosComunes.ValidacionEMAIL(txtemail.Text))
            {
                MessageBox.Show("Email ingresado incorrecto", "Error email", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtemail.Focus();
                return false;
            }

            Modelo.Usuarios usuarioValidar = new Modelo.Usuarios();
            usuarioValidar = cUsuario.getUsuarioNombreUsuario(txtUsuario.Text);

            //aca valida cuando se esta creando un usuario que no este duplicado ya que se utiliza para iniciar sesion
            if (id_usuario == 0 && usuarioValidar != null)
            {
                MessageBox.Show("Nombre de usuario duplicado en la base", "Error Usuario", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtUsuario.Focus();
                return false;
            }

            //aca valida cuando se esta modificando un usuario que no este duplicado ya que se utiliza para iniciar sesion
            if (id_usuario != 0 && usuarioValidar != null && usuarioValidar.id_usuario != id_usuario)
            {
                MessageBox.Show("Nombre de usuario duplicado en la base", "Error Usuario", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.txtUsuario.Focus();
                return false;
            }

            return true;
        }


        private void detalle_usuario_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos())
            {
                return;
            }

            // Se vuelve a verificar al guardar. Si no es administrador, los grupos y
            // permisos no se tocan: un usuario nuevo queda sin ninguno y uno existente
            // conserva los que tenía.
            bool puedeAsignar = cSeguridad.PuedeAsignarPermisos();
            bool esNuevo = id_usuario == 0;
            string claveProvisoria = null;

            if (esNuevo)
            {
                usuario = new Modelo.Usuarios();
                usuario.nombre = txtnombre.Text;
                usuario.email = txtemail.Text;
                usuario.apellido = txtape.Text;
                usuario.dni = txtdni.Text;
                usuario.usuario = txtUsuario.Text;
                usuario.estado = checkEstado.Checked;
                claveProvisoria = cUsuario.AsignarClaveProvisoria(usuario);
                cUsuario.agregarUsuario(usuario);
            }
            else
            {
                usuario.id_usuario = id_usuario;
                usuario.nombre = txtnombre.Text;
                usuario.email = txtemail.Text;
                usuario.apellido = txtape.Text;
                usuario.usuario = txtUsuario.Text;
                usuario.dni = txtdni.Text;
                usuario.estado = checkEstado.Checked;
                cUsuario.modificarUsuario(usuario);
            }

            // Fuerza un único grupo por usuario (o ninguno).
            if (puedeAsignar)
            {
                int? grupoUnicoId = gruposUsuario.Count > 0 ? (int?)gruposUsuario[0].id_grupo : null;
                cGrupo.SetGrupoUnicoUsuario(usuario.id_usuario, grupoUnicoId);

                // Los permisos se guardan por id: si se asignaran los objetos del árbol,
                // Entity Framework los tomaría como nuevos y los duplicaría.
                cUsuario.GuardarPermisosUsuario(usuario.id_usuario,
                    permisosUsuario.Select(p => p.id_permiso).Distinct().ToList());
            }

            string mensaje = "Usuario guardado con exito";
            if (esNuevo)
                mensaje += ".\r\n\r\nClave provisoria: " + claveProvisoria +
                    "\r\nAnótela: hace falta para entrar por primera vez y elegir la contraseña.";
            if (esNuevo && !puedeAsignar)
                mensaje += "\r\n\r\nUn administrador debe asignarle los permisos.";
            MessageBox.Show(mensaje);
            this.Close();
        }

        private void treeViewPermisos_AfterSelect(object sender, TreeViewEventArgs e)
        {

        }

        private void treeViewPermisos_AfterCheck(object sender, TreeViewEventArgs e)
        {
            Modelo.Permisos permiso = listpermisos.Where(p => p.nombre_permiso == e.Node.Text).FirstOrDefault();

            if (permiso != null)
            {
                if (e.Node.Checked)
                {
                    if (!permisosUsuario.Any(p => p.id_permiso == permiso.id_permiso))
                    {
                        permisosUsuario.Add(permiso);
                    }
                }
                else
                {
                    permisosUsuario.RemoveAll(p => p.id_permiso == permiso.id_permiso);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (dataGruposDisponibles.SelectedRows.Count > 0)
            {
                var currentRow = dataGruposDisponibles.CurrentRow;
                if (currentRow != null)
                {
                    Modelo.Grupos grupo = (Modelo.Grupos)currentRow.DataBoundItem;

                    // Regla: un único grupo por usuario. Se devuelven a disponibles
                    // los grupos que ya estuvieran asignados antes de agregar el nuevo.
                    for (int i = gruposUsuario.Count - 1; i >= 0; i--)
                    {
                        gruposDisponibles.Add(gruposUsuario[i]);
                        gruposUsuario.RemoveAt(i);
                    }

                    gruposDisponibles.Remove(grupo);
                    gruposUsuario.Add(grupo);
                }
            }

            estilosDataGrid(dataGruposDisponibles);
            estilosDataGrid(dataGruposMiembro);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGruposMiembro.SelectedRows.Count > 0)
            {
                var currentRow = dataGruposMiembro.CurrentRow;
                if (currentRow != null)
                {
                    Modelo.Grupos grupo = (Modelo.Grupos)currentRow.DataBoundItem;
                    gruposUsuario.Remove(grupo);
                    gruposDisponibles.Add(grupo);
                }
            }
            estilosDataGrid(dataGruposDisponibles);
            estilosDataGrid(dataGruposMiembro);
        }

        private void txtnombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            e = Comun.MetodosComunes.KeyPressSoloLetras(e, txtnombre.Text);
        }

        private void txtape_KeyPress(object sender, KeyPressEventArgs e)
        {
            e = Comun.MetodosComunes.KeyPressSoloLetras(e, txtnombre.Text);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
