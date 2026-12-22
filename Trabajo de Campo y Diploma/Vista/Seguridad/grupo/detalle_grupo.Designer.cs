namespace Trabajo_de_Campo_y_Diploma.Vista.Seguridad.grupo
{
    partial class detalle_grupo
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.label1 = new System.Windows.Forms.Label();
            this.checkEstado = new System.Windows.Forms.CheckBox();
            this.txtnombre = new System.Windows.Forms.TextBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.treeViewPermisos = new System.Windows.Forms.TreeView();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.lblDisponibles = new System.Windows.Forms.Label();
            this.dataUsuariosDisponibles = new System.Windows.Forms.DataGridView();
            this.colDispUsuario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDispNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDispApellido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnAgregarUsuario = new System.Windows.Forms.Button();
            this.btnQuitarUsuario = new System.Windows.Forms.Button();
            this.lblMiembros = new System.Windows.Forms.Label();
            this.dataUsuariosGrupo = new System.Windows.Forms.DataGridView();
            this.colMiemUsuario = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMiemNombre = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMiemApellido = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblNota = new System.Windows.Forms.Label();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnsalir = new System.Windows.Forms.Button();
            this.panel2.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataUsuariosDisponibles)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataUsuariosGrupo)).BeginInit();
            this.SuspendLayout();
            //
            // panel1
            //
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(959, 68);
            this.panel1.TabIndex = 0;
            //
            // panel2
            //
            this.panel2.Controls.Add(this.btnsalir);
            this.panel2.Controls.Add(this.btnGuardar);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panel2.Location = new System.Drawing.Point(0, 425);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(959, 74);
            this.panel2.TabIndex = 1;
            //
            // tabControl1
            //
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(0, 68);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(959, 357);
            this.tabControl1.TabIndex = 2;
            //
            // tabPage1
            //
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.checkEstado);
            this.tabPage1.Controls.Add(this.txtnombre);
            this.tabPage1.Location = new System.Drawing.Point(4, 25);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(951, 328);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Datos Generales";
            this.tabPage1.UseVisualStyleBackColor = true;
            //
            // tabPage2
            //
            this.tabPage2.Controls.Add(this.treeViewPermisos);
            this.tabPage2.Location = new System.Drawing.Point(4, 25);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(951, 328);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Permisos";
            this.tabPage2.UseVisualStyleBackColor = true;
            //
            // treeViewPermisos
            //
            this.treeViewPermisos.CheckBoxes = true;
            this.treeViewPermisos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeViewPermisos.Location = new System.Drawing.Point(3, 3);
            this.treeViewPermisos.Name = "treeViewPermisos";
            this.treeViewPermisos.Size = new System.Drawing.Size(945, 322);
            this.treeViewPermisos.TabIndex = 0;
            this.treeViewPermisos.AfterCheck += new System.Windows.Forms.TreeViewEventHandler(this.treeViewPermisos_AfterCheck);
            //
            // tabPage3
            //
            this.tabPage3.Controls.Add(this.lblNota);
            this.tabPage3.Controls.Add(this.lblDisponibles);
            this.tabPage3.Controls.Add(this.dataUsuariosDisponibles);
            this.tabPage3.Controls.Add(this.btnAgregarUsuario);
            this.tabPage3.Controls.Add(this.btnQuitarUsuario);
            this.tabPage3.Controls.Add(this.lblMiembros);
            this.tabPage3.Controls.Add(this.dataUsuariosGrupo);
            this.tabPage3.Location = new System.Drawing.Point(4, 25);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(951, 328);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Usuarios";
            this.tabPage3.UseVisualStyleBackColor = true;
            //
            // lblDisponibles
            //
            this.lblDisponibles.AutoSize = true;
            this.lblDisponibles.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblDisponibles.Location = new System.Drawing.Point(16, 12);
            this.lblDisponibles.Name = "lblDisponibles";
            this.lblDisponibles.Size = new System.Drawing.Size(153, 17);
            this.lblDisponibles.TabIndex = 0;
            this.lblDisponibles.Text = "Usuarios disponibles";
            //
            // dataUsuariosDisponibles
            //
            this.dataUsuariosDisponibles.AllowUserToAddRows = false;
            this.dataUsuariosDisponibles.AllowUserToDeleteRows = false;
            this.dataUsuariosDisponibles.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataUsuariosDisponibles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataUsuariosDisponibles.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDispUsuario,
            this.colDispNombre,
            this.colDispApellido});
            this.dataUsuariosDisponibles.Location = new System.Drawing.Point(16, 34);
            this.dataUsuariosDisponibles.MultiSelect = false;
            this.dataUsuariosDisponibles.Name = "dataUsuariosDisponibles";
            this.dataUsuariosDisponibles.ReadOnly = true;
            this.dataUsuariosDisponibles.RowHeadersVisible = false;
            this.dataUsuariosDisponibles.RowTemplate.Height = 24;
            this.dataUsuariosDisponibles.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataUsuariosDisponibles.Size = new System.Drawing.Size(360, 250);
            this.dataUsuariosDisponibles.TabIndex = 1;
            //
            // colDispUsuario
            //
            this.colDispUsuario.DataPropertyName = "usuario";
            this.colDispUsuario.HeaderText = "Usuario";
            this.colDispUsuario.Name = "colDispUsuario";
            this.colDispUsuario.ReadOnly = true;
            //
            // colDispNombre
            //
            this.colDispNombre.DataPropertyName = "nombre";
            this.colDispNombre.HeaderText = "Nombre";
            this.colDispNombre.Name = "colDispNombre";
            this.colDispNombre.ReadOnly = true;
            //
            // colDispApellido
            //
            this.colDispApellido.DataPropertyName = "apellido";
            this.colDispApellido.HeaderText = "Apellido";
            this.colDispApellido.Name = "colDispApellido";
            this.colDispApellido.ReadOnly = true;
            //
            // btnAgregarUsuario
            //
            this.btnAgregarUsuario.BackColor = System.Drawing.Color.SeaGreen;
            this.btnAgregarUsuario.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregarUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnAgregarUsuario.ForeColor = System.Drawing.Color.White;
            this.btnAgregarUsuario.Location = new System.Drawing.Point(390, 110);
            this.btnAgregarUsuario.Name = "btnAgregarUsuario";
            this.btnAgregarUsuario.Size = new System.Drawing.Size(150, 38);
            this.btnAgregarUsuario.TabIndex = 2;
            this.btnAgregarUsuario.Text = "Agregar  >>";
            this.btnAgregarUsuario.UseVisualStyleBackColor = false;
            this.btnAgregarUsuario.Click += new System.EventHandler(this.btnAgregarUsuario_Click);
            //
            // btnQuitarUsuario
            //
            this.btnQuitarUsuario.BackColor = System.Drawing.Color.OrangeRed;
            this.btnQuitarUsuario.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuitarUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.btnQuitarUsuario.ForeColor = System.Drawing.Color.White;
            this.btnQuitarUsuario.Location = new System.Drawing.Point(390, 170);
            this.btnQuitarUsuario.Name = "btnQuitarUsuario";
            this.btnQuitarUsuario.Size = new System.Drawing.Size(150, 38);
            this.btnQuitarUsuario.TabIndex = 3;
            this.btnQuitarUsuario.Text = "<<  Quitar";
            this.btnQuitarUsuario.UseVisualStyleBackColor = false;
            this.btnQuitarUsuario.Click += new System.EventHandler(this.btnQuitarUsuario_Click);
            //
            // lblMiembros
            //
            this.lblMiembros.AutoSize = true;
            this.lblMiembros.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblMiembros.Location = new System.Drawing.Point(556, 12);
            this.lblMiembros.Name = "lblMiembros";
            this.lblMiembros.Size = new System.Drawing.Size(148, 17);
            this.lblMiembros.TabIndex = 4;
            this.lblMiembros.Text = "Miembros del grupo";
            //
            // dataUsuariosGrupo
            //
            this.dataUsuariosGrupo.AllowUserToAddRows = false;
            this.dataUsuariosGrupo.AllowUserToDeleteRows = false;
            this.dataUsuariosGrupo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataUsuariosGrupo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataUsuariosGrupo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMiemUsuario,
            this.colMiemNombre,
            this.colMiemApellido});
            this.dataUsuariosGrupo.Location = new System.Drawing.Point(556, 34);
            this.dataUsuariosGrupo.MultiSelect = false;
            this.dataUsuariosGrupo.Name = "dataUsuariosGrupo";
            this.dataUsuariosGrupo.ReadOnly = true;
            this.dataUsuariosGrupo.RowHeadersVisible = false;
            this.dataUsuariosGrupo.RowTemplate.Height = 24;
            this.dataUsuariosGrupo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataUsuariosGrupo.Size = new System.Drawing.Size(360, 250);
            this.dataUsuariosGrupo.TabIndex = 5;
            //
            // colMiemUsuario
            //
            this.colMiemUsuario.DataPropertyName = "usuario";
            this.colMiemUsuario.HeaderText = "Usuario";
            this.colMiemUsuario.Name = "colMiemUsuario";
            this.colMiemUsuario.ReadOnly = true;
            //
            // colMiemNombre
            //
            this.colMiemNombre.DataPropertyName = "nombre";
            this.colMiemNombre.HeaderText = "Nombre";
            this.colMiemNombre.Name = "colMiemNombre";
            this.colMiemNombre.ReadOnly = true;
            //
            // colMiemApellido
            //
            this.colMiemApellido.DataPropertyName = "apellido";
            this.colMiemApellido.HeaderText = "Apellido";
            this.colMiemApellido.Name = "colMiemApellido";
            this.colMiemApellido.ReadOnly = true;
            //
            // lblNota
            //
            this.lblNota.AutoSize = true;
            this.lblNota.ForeColor = System.Drawing.Color.DimGray;
            this.lblNota.Location = new System.Drawing.Point(16, 296);
            this.lblNota.Name = "lblNota";
            this.lblNota.Size = new System.Drawing.Size(520, 16);
            this.lblNota.TabIndex = 6;
            this.lblNota.Text = "Nota: un usuario puede pertenecer a un solo grupo; al agregarlo se lo quita de cualquier otro grupo.";
            //
            // txtnombre
            //
            this.txtnombre.Location = new System.Drawing.Point(329, 86);
            this.txtnombre.Name = "txtnombre";
            this.txtnombre.Size = new System.Drawing.Size(265, 22);
            this.txtnombre.TabIndex = 0;
            //
            // checkEstado
            //
            this.checkEstado.AutoSize = true;
            this.checkEstado.Location = new System.Drawing.Point(379, 151);
            this.checkEstado.Name = "checkEstado";
            this.checkEstado.Size = new System.Drawing.Size(66, 20);
            this.checkEstado.TabIndex = 1;
            this.checkEstado.Text = "Activo";
            this.checkEstado.UseVisualStyleBackColor = true;
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(245, 86);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Nombre";
            //
            // btnGuardar
            //
            this.btnGuardar.Location = new System.Drawing.Point(213, 21);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(236, 41);
            this.btnGuardar.TabIndex = 0;
            this.btnGuardar.Text = "Guardar Cambios";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            //
            // btnsalir
            //
            this.btnsalir.Location = new System.Drawing.Point(482, 21);
            this.btnsalir.Name = "btnsalir";
            this.btnsalir.Size = new System.Drawing.Size(236, 41);
            this.btnsalir.TabIndex = 1;
            this.btnsalir.Text = "Cancelar";
            this.btnsalir.UseVisualStyleBackColor = true;
            this.btnsalir.Click += new System.EventHandler(this.btnsalir_Click);
            //
            // detalle_grupo
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(959, 499);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Name = "detalle_grupo";
            this.Text = "Detalle de Grupos";
            this.Load += new System.EventHandler(this.detalle_grupo_Load);
            this.panel2.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataUsuariosDisponibles)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataUsuariosGrupo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TreeView treeViewPermisos;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox checkEstado;
        private System.Windows.Forms.TextBox txtnombre;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnsalir;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.Label lblDisponibles;
        private System.Windows.Forms.DataGridView dataUsuariosDisponibles;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDispUsuario;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDispNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDispApellido;
        private System.Windows.Forms.Button btnAgregarUsuario;
        private System.Windows.Forms.Button btnQuitarUsuario;
        private System.Windows.Forms.Label lblMiembros;
        private System.Windows.Forms.DataGridView dataUsuariosGrupo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMiemUsuario;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMiemNombre;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMiemApellido;
        private System.Windows.Forms.Label lblNota;
    }
}
