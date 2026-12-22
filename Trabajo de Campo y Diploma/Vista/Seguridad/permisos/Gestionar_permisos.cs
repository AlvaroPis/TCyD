using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Trabajo_de_Campo_y_Diploma.Vista.Seguridad.permisos
{
    public partial class Gestionar_permisos : Form
    {
        private static Gestionar_permisos instancia;
        Controladora.Seguridad.Permiso cPermisos = Controladora.Seguridad.Permiso.Obtener_instancia();
        private List<Modelo.Permisos> Permisos;
        private List<Modelo.Permisos> PermisosFiltrados;
        private Modelo.Permisos Usuario;
        private int id_permiso;
        private int index;
        Controladora.Seguridad_composite.PermisoGrupo cPermisoGrupo = Controladora.Seguridad_composite.PermisoGrupo.Obtener_instancia();
        // Controladores para el panel de permisos por usuario
        Controladora.Usuario cUsuario = Controladora.Usuario.Obtener_instancia();
        Controladora.Seguridad.Modulo cModulo = Controladora.Seguridad.Modulo.Obtener_instancia();
        Controladora.Seguridad.Formulario cFormulario = Controladora.Seguridad.Formulario.Obtener_instancia();
        private List<Modelo.Permisos> listpermisos;
        // Permisos que el usuario hereda de su grupo (para calcular denegados al guardar)
        private HashSet<int> permisosDeGrupoActual = new HashSet<int>();

        public static Gestionar_permisos Obtener_instancia()
        {
            if (instancia == null)
            {
                instancia = new Gestionar_permisos();
            }
            if (instancia.IsDisposed)
            {
                instancia = new Gestionar_permisos();
            }
            instancia.BringToFront();
            return instancia;
        }
        private Gestionar_permisos()
        {
            InitializeComponent();
            Permisos = cPermisos.getPermisos();
            ConfigurarPermisosBotones();
            filtrar();
            comboBoxfiltro.Items.Add("Nombre");
            comboBoxfiltro.SelectedIndex = 0;
            buttonEliminar.Enabled = false;
            buttonModificar.Enabled = false;
            checkBoxSoloHabilitados.Checked = true;
            dataUsuarios.Columns[0].Visible = false;
            dataUsuarios.Columns[2].Visible = false;
            dataUsuarios.Columns[4].Visible = false;
            dataUsuarios.Columns[5].Visible = false;
            dataUsuarios.Columns[6].Visible = false;
            ConfigurarPanelUsuario();
        }

        // ====== PANEL: asignar permisos a un usuario (solo Admin) ======
        private void ConfigurarPanelUsuario()
        {
            bool esAdmin = cPermisoGrupo.valiPermiso("Administrar permisos de usuario");
            groupBoxUsuario.Visible = esAdmin;
            if (!esAdmin) return;

            CargarArbolPermisos();
            CargarUsuariosCombo();

            // Al reactivar la ventana, refresca la lista de usuarios por si se
            // agregó uno nuevo desde otra pantalla.
            this.Activated += (s, e) => RefrescarComboUsuarios();
        }

        // Recarga el combo de usuarios solo si cambió la lista, conservando la
        // selección actual y sin re-marcar el árbol si el usuario sigue siendo el mismo.
        private void RefrescarComboUsuarios()
        {
            if (!groupBoxUsuario.Visible) return;

            var actuales = cUsuario.getUsuarios()
                .Where(u => u.estado == true)
                .OrderBy(u => u.usuario)
                .ToList();

            var idsNuevos = actuales.Select(u => u.id_usuario).OrderBy(i => i).ToList();
            var idsViejos = comboUsuario.Items.Cast<Modelo.Usuarios>()
                .Select(u => u.id_usuario).OrderBy(i => i).ToList();

            if (idsNuevos.SequenceEqual(idsViejos)) return; // sin cambios

            int selId = (comboUsuario.SelectedItem as Modelo.Usuarios)?.id_usuario ?? -1;

            comboUsuario.SelectedIndexChanged -= comboUsuario_SelectedIndexChanged;
            comboUsuario.DataSource = actuales;
            comboUsuario.DisplayMember = "usuario";
            comboUsuario.ValueMember = "id_usuario";

            int idx = actuales.FindIndex(u => u.id_usuario == selId);
            comboUsuario.SelectedIndex = idx >= 0 ? idx : (actuales.Count > 0 ? 0 : -1);
            comboUsuario.SelectedIndexChanged += comboUsuario_SelectedIndexChanged;

            // Re-marca el árbol solo si el usuario seleccionado cambió.
            var nuevoSel = comboUsuario.SelectedItem as Modelo.Usuarios;
            if (nuevoSel != null && nuevoSel.id_usuario != selId)
                MarcarUsuario(nuevoSel.id_usuario);
        }

        private void CargarUsuariosCombo()
        {
            var usuarios = cUsuario.getUsuarios()
                .Where(u => u.estado == true)
                .OrderBy(u => u.usuario)
                .ToList();

            comboUsuario.DataSource = usuarios;
            comboUsuario.DisplayMember = "usuario";
            comboUsuario.ValueMember = "id_usuario";
            comboUsuario.SelectedIndex = usuarios.Count > 0 ? 0 : -1;
        }

        // Arma el árbol Módulo > Formulario > Permiso, guardando el id del permiso en Tag.
        private void CargarArbolPermisos()
        {
            treeViewPermisosUsuario.Nodes.Clear();
            var listmodulos = cModulo.getModulos();
            var listformularios = cFormulario.getFormularios();
            listpermisos = cPermisos.getPermisos().Where(p => p.estado == true).ToList();

            foreach (var modulo in listmodulos)
            {
                var moduloNode = new TreeNode(modulo.nombre);
                foreach (var formulario in listformularios.Where(f => f.id_modulo == modulo.id_modulo))
                {
                    var formularioNode = new TreeNode(formulario.nombre);
                    foreach (var permiso in listpermisos.Where(p => p.id_formulario == formulario.id_formulario))
                    {
                        var permisoNode = new TreeNode(permiso.nombre_permiso);
                        permisoNode.Name = permiso.nombre_permiso; // nombre base (sin sufijos)
                        permisoNode.Tag = permiso.id_permiso;      // identifica el permiso
                        formularioNode.Nodes.Add(permisoNode);
                    }
                    moduloNode.Nodes.Add(formularioNode);
                }
                treeViewPermisosUsuario.Nodes.Add(moduloNode);
            }
        }

        private void comboUsuario_SelectedIndexChanged(object sender, EventArgs e)
        {
            var usuario = comboUsuario.SelectedItem as Modelo.Usuarios;
            if (usuario == null) return;
            MarcarUsuario(usuario.id_usuario);
        }

        // Marca en el árbol lo que el usuario tiene disponible actualmente:
        // (permisos directos ∪ de grupo) menos los denegados. Todos son editables.
        private void MarcarUsuario(int idUsuario)
        {
            var directos = new HashSet<int>(cUsuario.getPermisoIdsUsuario(idUsuario));
            permisosDeGrupoActual = new HashSet<int>(
                cPermisoGrupo.GetPermisosGrupo(idUsuario).Select(p => p.id_permiso));
            var denegados = new HashSet<int>(cUsuario.getPermisoIdsDenegados(idUsuario));

            MarcarArbol(treeViewPermisosUsuario.Nodes, directos, permisosDeGrupoActual, denegados);

            // Expande las ramas que contienen permisos tildados para que sean visibles.
            treeViewPermisosUsuario.BeginUpdate();
            foreach (TreeNode n in treeViewPermisosUsuario.Nodes)
                ExpandirConChecks(n);
            if (treeViewPermisosUsuario.Nodes.Count > 0)
                treeViewPermisosUsuario.Nodes[0].EnsureVisible();
            treeViewPermisosUsuario.EndUpdate();
        }

        // Expande un nodo si alguno de sus descendientes está tildado. Devuelve true si lo hay.
        private bool ExpandirConChecks(TreeNode node)
        {
            if (node.Nodes.Count == 0)
                return node.Checked;

            bool algunoChecked = false;
            foreach (TreeNode child in node.Nodes)
                algunoChecked |= ExpandirConChecks(child);

            if (algunoChecked) node.Expand();
            else node.Collapse();

            return algunoChecked;
        }

        private void MarcarArbol(TreeNodeCollection nodes, HashSet<int> directos, HashSet<int> deGrupo, HashSet<int> denegados)
        {
            foreach (TreeNode node in nodes)
            {
                if (node.Nodes.Count == 0 && node.Tag is int)
                {
                    int id = (int)node.Tag;
                    bool esGrupo = deGrupo.Contains(id);

                    // Disponible = (directo o de grupo) y NO denegado.
                    node.Checked = (directos.Contains(id) || esGrupo) && !denegados.Contains(id);

                    // Indicador de origen: los de grupo se muestran en azul con "(grupo)".
                    node.Text = esGrupo ? node.Name + "  (grupo)" : node.Name;
                    node.ForeColor = esGrupo ? System.Drawing.Color.RoyalBlue : System.Drawing.Color.Black;
                }
                else
                {
                    MarcarArbol(node.Nodes, directos, deGrupo, denegados);
                }
            }
        }

        private void RecolectarChecked(TreeNodeCollection nodes, List<int> ids)
        {
            foreach (TreeNode node in nodes)
            {
                if (node.Nodes.Count == 0 && node.Tag is int && node.Checked)
                    ids.Add((int)node.Tag);
                RecolectarChecked(node.Nodes, ids);
            }
        }

        private void btnGuardarPermisosUsuario_Click(object sender, EventArgs e)
        {
            var usuario = comboUsuario.SelectedItem as Modelo.Usuarios;
            if (usuario == null)
            {
                MessageBox.Show("Seleccione un usuario.", "Permisos de usuario",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var tildados = new List<int>();
            RecolectarChecked(treeViewPermisosUsuario.Nodes, tildados);
            var tildadosSet = new HashSet<int>(tildados);

            // Directos = tildados que NO provienen del grupo.
            var directo = tildados.Where(id => !permisosDeGrupoActual.Contains(id)).ToList();
            // Denegados = permisos de grupo que quedaron destildados (se anulan para el usuario).
            var denegado = permisosDeGrupoActual.Where(id => !tildadosSet.Contains(id)).ToList();

            try
            {
                cUsuario.GuardarPermisosUsuarioAutoritativo(usuario.id_usuario, directo, denegado);
                MessageBox.Show($"Permisos de '{usuario.usuario}' guardados correctamente.", "Éxito",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarPermisosBotones()
        {
            buttonAgregar.Visible = cPermisoGrupo.valiPermiso("Agregar permiso");
            buttonModificar.Visible = cPermisoGrupo.valiPermiso("Modificar permiso");
            buttonEliminar.Visible = cPermisoGrupo.valiPermiso("Eliminar permiso");
        }

        public void filtrar()
        {
            try
            {
                // 1. Obtener todos los permisos sin filtrar
                var todosPermisos = cPermisos.getPermisos();

                // Debug: Mostrar conteo en consola
                Debug.WriteLine($"Permisos obtenidos: {todosPermisos?.Count ?? 0}");

                // 2. Aplicar filtros solo si es necesario
                IEnumerable<Modelo.Permisos> resultados = todosPermisos;

                // Filtro por estado (si el checkbox está marcado)
                if (checkBoxSoloHabilitados.Checked)
                {
                    resultados = resultados.Where(p => p.estado == true || p.estado == null);
                    Debug.WriteLine($"Después de filtrar por estado: {resultados.Count()}");
                }

                // Filtro por texto (si hay búsqueda)
                if (!string.IsNullOrEmpty(textBoxNombre.Text))
                {
                    string filtro = textBoxNombre.Text.ToLower();
                    resultados = resultados.Where(p =>
                        p.nombre_permiso != null &&
                        p.nombre_permiso.ToLower().Contains(filtro));
                    Debug.WriteLine($"Después de filtrar por texto: {resultados.Count()}");
                }

                // 3. Convertir a lista y asignar
                PermisosFiltrados = resultados.ToList();
                dataUsuarios.DataSource = PermisosFiltrados;

                // 4. Debug adicional
                foreach (var p in PermisosFiltrados.Take(5))
                {
                    Debug.WriteLine($"Muestra: {p.id_permiso} - {p.nombre_permiso}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al filtrar: {ex.Message}");
                Debug.WriteLine($"ERROR: {ex.ToString()}");
            }
        }
        // Vuelve a armar el árbol del panel después de un alta, cambio o baja.
        private void RefrescarArbol()
        {
            var usuario = comboUsuario.SelectedItem as Modelo.Usuarios;
            if (!cPermisoGrupo.valiPermiso("Administrar permisos de usuario") || usuario == null) return;
            CargarArbolPermisos();
            MarcarUsuario(usuario.id_usuario);
        }

        private void Gestionar_permisos_Load(object sender, EventArgs e)
        {

        }

        private void buttonAgregar_Click(object sender, EventArgs e)
        {
            using (Form ventas = detalle_permisos.Obtener_instancia(0))
                ventas.ShowDialog();
            Permisos = cPermisos.getPermisos();
            filtrar();
            RefrescarArbol();
        }

        private void buttonModificar_Click(object sender, EventArgs e)
        {
            using (Form form = detalle_permisos.Obtener_instancia(id_permiso))
                form.ShowDialog();
            Permisos = cPermisos.getPermisos();
            filtrar();
            RefrescarArbol();
        }

        private void buttonEliminar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("¿Está seguro que desea eliminar el permiso seleccionado?", "Eliminar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                // Obtener el permiso (sin crear una nueva instancia innecesaria)
                Modelo.Permisos Permiso = Permisos.FirstOrDefault(p => p.id_permiso == id_permiso);

                // Validar si el permiso existe
                if (Permiso == null)
                {
                    MessageBox.Show("El permiso no existe o ya fue eliminado.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Marcar como inactivo y guardar
                Permiso.estado = false;
                cPermisos.eliminarPermiso(Permiso); // Asegúrate de que este método actualice en BD
                filtrar();
                RefrescarArbol();

                MessageBox.Show("Permiso deshabilitado correctamente.");
            }
        }

        private void dataUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ActualizarSeleccion();
        }

        private void dataUsuarios_SelectionChanged(object sender, EventArgs e)
        {
            ActualizarSeleccion();
        }

        // Activa los botones y guarda el id del permiso de la fila seleccionada.
        private void ActualizarSeleccion()
        {
            var fila = dataUsuarios.CurrentRow;
            bool hayFila = fila != null && fila.Cells[0].Value != null;

            buttonEliminar.Enabled = hayFila;
            buttonModificar.Enabled = hayFila;

            if (hayFila)
            {
                index = fila.Index;
                id_permiso = Convert.ToInt32(fila.Cells[0].Value);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            textBoxNombre.Text = "";
            filtrar();
        }

        private void textBoxNombre_TextChanged(object sender, EventArgs e)
        {
            filtrar();
        }

        private void checkBoxSoloHabilitados_CheckedChanged(object sender, EventArgs e)
        {
            filtrar();
        }

        private void btnsalir_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
