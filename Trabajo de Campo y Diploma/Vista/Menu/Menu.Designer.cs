namespace Trabajo_de_Campo_y_Diploma.Vista
{
    partial class Menu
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
            this.menuStrip2 = new System.Windows.Forms.MenuStrip();
            this.moduloSeguridad = new System.Windows.Forms.ToolStripMenuItem();
            this.formularioUsuarios = new System.Windows.Forms.ToolStripMenuItem();
            this.formularioGrupos = new System.Windows.Forms.ToolStripMenuItem();
            this.formularioPermiso = new System.Windows.Forms.ToolStripMenuItem();
            this.moduloVentas = new System.Windows.Forms.ToolStripMenuItem();
            this.formularioGestionarClientes = new System.Windows.Forms.ToolStripMenuItem();
            this.formularioGenerarPresupuesto = new System.Windows.Forms.ToolStripMenuItem();
            this.formularioOrdenFabricacion = new System.Windows.Forms.ToolStripMenuItem();
            this.moduloReportes = new System.Windows.Forms.ToolStripMenuItem();
            this.formularioReportePresupuestos = new System.Windows.Forms.ToolStripMenuItem();
            this.formularioAuditoria = new System.Windows.Forms.ToolStripMenuItem();
            this.moduloBackup = new System.Windows.Forms.ToolStripMenuItem();
            this.formularioBackup = new System.Windows.Forms.ToolStripMenuItem();
            this.pbLogo = new System.Windows.Forms.PictureBox();
            this.lblMarca = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.menuStrip2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip2
            // 
            this.menuStrip2.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip2.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.moduloSeguridad,
            this.moduloVentas,
            this.moduloReportes,
            this.moduloBackup});
            this.menuStrip2.Location = new System.Drawing.Point(0, 0);
            this.menuStrip2.Name = "menuStrip2";
            this.menuStrip2.Size = new System.Drawing.Size(800, 28);
            this.menuStrip2.TabIndex = 0;
            this.menuStrip2.Text = "menuStrip2";
            this.menuStrip2.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip2_ItemClicked);
            // 
            // moduloSeguridad
            // 
            this.moduloSeguridad.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.formularioUsuarios,
            this.formularioGrupos,
            this.formularioPermiso});
            this.moduloSeguridad.Name = "moduloSeguridad";
            this.moduloSeguridad.Size = new System.Drawing.Size(91, 24);
            this.moduloSeguridad.Text = "Seguridad";
            this.moduloSeguridad.Click += new System.EventHandler(this.moduloSeguridad_Click);
            // 
            // formularioUsuarios
            // 
            this.formularioUsuarios.Name = "formularioUsuarios";
            this.formularioUsuarios.Size = new System.Drawing.Size(224, 26);
            this.formularioUsuarios.Text = "Usuarios";
            this.formularioUsuarios.Click += new System.EventHandler(this.formularioUsuarios_Click);
            // 
            // formularioGrupos
            // 
            this.formularioGrupos.Name = "formularioGrupos";
            this.formularioGrupos.Size = new System.Drawing.Size(224, 26);
            this.formularioGrupos.Text = "Grupos";
            this.formularioGrupos.Click += new System.EventHandler(this.formularioGrupos_Click);
            // 
            // formularioPermiso
            // 
            this.formularioPermiso.Name = "formularioPermiso";
            this.formularioPermiso.Size = new System.Drawing.Size(224, 26);
            this.formularioPermiso.Text = "Permisos";
            this.formularioPermiso.Click += new System.EventHandler(this.formularioPermiso_Click);
            // 
            // moduloVentas
            // 
            this.moduloVentas.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.formularioGestionarClientes,
            this.formularioGenerarPresupuesto,
            this.formularioOrdenFabricacion});
            this.moduloVentas.Name = "moduloVentas";
            this.moduloVentas.Size = new System.Drawing.Size(66, 24);
            this.moduloVentas.Text = "Ventas";
            // 
            // formularioGestionarClientes
            // 
            this.formularioGestionarClientes.Name = "formularioGestionarClientes";
            this.formularioGestionarClientes.Size = new System.Drawing.Size(228, 26);
            this.formularioGestionarClientes.Text = "Gestionar Clientes";
            this.formularioGestionarClientes.Click += new System.EventHandler(this.formularioGestionarClientes_Click);
            // 
            // formularioGenerarPresupuesto
            // 
            this.formularioGenerarPresupuesto.Name = "formularioGenerarPresupuesto";
            this.formularioGenerarPresupuesto.Size = new System.Drawing.Size(228, 26);
            this.formularioGenerarPresupuesto.Text = "Generar Presupuesto";
            this.formularioGenerarPresupuesto.Click += new System.EventHandler(this.generarPresupuestoToolStripMenuItem_Click);
            //
            // formularioOrdenFabricacion
            //
            this.formularioOrdenFabricacion.Name = "formularioOrdenFabricacion";
            this.formularioOrdenFabricacion.Size = new System.Drawing.Size(228, 26);
            this.formularioOrdenFabricacion.Text = "Gestionar Orden de Fabricación";
            this.formularioOrdenFabricacion.Click += new System.EventHandler(this.formularioOrdenFabricacion_Click);
            // 
            // moduloReportes
            // 
            this.moduloReportes.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.formularioReportePresupuestos,
            this.formularioAuditoria});
            this.moduloReportes.Name = "moduloReportes";
            this.moduloReportes.Size = new System.Drawing.Size(82, 24);
            this.moduloReportes.Text = "Reportes";
            // 
            // formularioReportePresupuestos
            // 
            this.formularioReportePresupuestos.Name = "formularioReportePresupuestos";
            this.formularioReportePresupuestos.Size = new System.Drawing.Size(218, 26);
            this.formularioReportePresupuestos.Text = "Gestionar Reportes";
            this.formularioReportePresupuestos.Click += new System.EventHandler(this.formularioReportePresupuestos_Click);
            //
            // formularioAuditoria
            //
            this.formularioAuditoria.Name = "formularioAuditoria";
            this.formularioAuditoria.Size = new System.Drawing.Size(218, 26);
            this.formularioAuditoria.Text = "Gestionar Auditoría";
            this.formularioAuditoria.Click += new System.EventHandler(this.formularioAuditoria_Click);
            //
            // moduloBackup
            //
            this.moduloBackup.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.formularioBackup});
            this.moduloBackup.Name = "moduloBackup";
            this.moduloBackup.Size = new System.Drawing.Size(74, 24);
            this.moduloBackup.Text = "Backup";
            //
            // formularioBackup
            //
            this.formularioBackup.Name = "formularioBackup";
            this.formularioBackup.Size = new System.Drawing.Size(218, 26);
            this.formularioBackup.Text = "Gestionar Backup";
            this.formularioBackup.Click += new System.EventHandler(this.formularioBackup_Click);
            //
            // pbLogo
            //
            this.pbLogo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pbLogo.BackColor = System.Drawing.Color.Transparent;
            this.pbLogo.Location = new System.Drawing.Point(140, 170);
            this.pbLogo.Name = "pbLogo";
            this.pbLogo.Size = new System.Drawing.Size(260, 260);
            this.pbLogo.TabIndex = 1;
            this.pbLogo.TabStop = false;
            this.pbLogo.Paint += new System.Windows.Forms.PaintEventHandler(this.pbLogo_Paint);
            //
            // lblMarca
            //
            this.lblMarca.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblMarca.AutoSize = true;
            this.lblMarca.Font = new System.Drawing.Font("Segoe UI", 60F, System.Drawing.FontStyle.Bold);
            this.lblMarca.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(60)))), ((int)(((byte)(35)))));
            this.lblMarca.Location = new System.Drawing.Point(430, 240);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Size = new System.Drawing.Size(285, 54);
            this.lblMarca.TabIndex = 2;
            this.lblMarca.Text = "Carpinter Soft";
            //
            // lblSub
            //
            this.lblSub.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Regular);
            this.lblSub.ForeColor = System.Drawing.Color.Gray;
            this.lblSub.Location = new System.Drawing.Point(438, 370);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(220, 20);
            this.lblSub.TabIndex = 3;
            this.lblSub.Text = "Sistema de gestión de carpintería";
            //
            // Menu
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1150, 620);
            this.Controls.Add(this.lblSub);
            this.Controls.Add(this.lblMarca);
            this.Controls.Add(this.pbLogo);
            this.Controls.Add(this.menuStrip2);
            this.MainMenuStrip = this.menuStrip2;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "Menu";
            this.Text = "Menu";
            this.Load += new System.EventHandler(this.Menu_Load);
            this.menuStrip2.ResumeLayout(false);
            this.menuStrip2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip2;
        private System.Windows.Forms.PictureBox pbLogo;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.ToolStripMenuItem moduloSeguridad;
        private System.Windows.Forms.ToolStripMenuItem formularioUsuarios;
        private System.Windows.Forms.ToolStripMenuItem formularioGrupos;
        private System.Windows.Forms.ToolStripMenuItem formularioPermiso;
        private System.Windows.Forms.ToolStripMenuItem moduloVentas;
        private System.Windows.Forms.ToolStripMenuItem formularioGestionarClientes;
        private System.Windows.Forms.ToolStripMenuItem moduloReportes;
        private System.Windows.Forms.ToolStripMenuItem formularioReportePresupuestos;
        private System.Windows.Forms.ToolStripMenuItem formularioAuditoria;
        private System.Windows.Forms.ToolStripMenuItem moduloBackup;
        private System.Windows.Forms.ToolStripMenuItem formularioBackup;
        private System.Windows.Forms.ToolStripMenuItem formularioGenerarPresupuesto;
        private System.Windows.Forms.ToolStripMenuItem formularioOrdenFabricacion;
    }
}