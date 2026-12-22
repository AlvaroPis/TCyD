namespace Trabajo_de_Campo_y_Diploma.Vista.Auditoria
{
    partial class Gestionar_auditoria
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblReporte = new System.Windows.Forms.Label();
            this.comboReporte = new System.Windows.Forms.ComboBox();
            this.lblDesde = new System.Windows.Forms.Label();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.lblHasta = new System.Windows.Forms.Label();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.comboUsuario = new System.Windows.Forms.ComboBox();
            this.lblOrden = new System.Windows.Forms.Label();
            this.txtOrden = new System.Windows.Forms.TextBox();
            this.btnGenerar = new System.Windows.Forms.Button();
            this.btnImprimir = new System.Windows.Forms.Button();
            this.dataAuditoria = new System.Windows.Forms.DataGridView();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.btnSalir = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataAuditoria)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(24, 18);
            this.lblTitulo.Text = "Auditoría";
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.TabIndex = 0;
            //
            // lblReporte
            //
            this.lblReporte.AutoSize = true;
            this.lblReporte.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblReporte.Location = new System.Drawing.Point(24, 72);
            this.lblReporte.Text = "Reporte:";
            this.lblReporte.Name = "lblReporte";
            this.lblReporte.TabIndex = 1;
            //
            // comboReporte
            //
            this.comboReporte.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboReporte.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.comboReporte.Location = new System.Drawing.Point(120, 69);
            this.comboReporte.Size = new System.Drawing.Size(330, 25);
            this.comboReporte.SelectedIndexChanged += new System.EventHandler(this.comboReporte_SelectedIndexChanged);
            this.comboReporte.Name = "comboReporte";
            this.comboReporte.TabIndex = 2;
            //
            // lblDesde
            //
            this.lblDesde.AutoSize = true;
            this.lblDesde.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblDesde.Location = new System.Drawing.Point(470, 72);
            this.lblDesde.Text = "Desde:";
            this.lblDesde.Name = "lblDesde";
            this.lblDesde.TabIndex = 3;
            //
            // dtpDesde
            //
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.Location = new System.Drawing.Point(545, 69);
            this.dtpDesde.Size = new System.Drawing.Size(120, 22);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.TabIndex = 4;
            //
            // lblHasta
            //
            this.lblHasta.AutoSize = true;
            this.lblHasta.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblHasta.Location = new System.Drawing.Point(685, 72);
            this.lblHasta.Text = "Hasta:";
            this.lblHasta.Name = "lblHasta";
            this.lblHasta.TabIndex = 5;
            //
            // dtpHasta
            //
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.Location = new System.Drawing.Point(755, 69);
            this.dtpHasta.Size = new System.Drawing.Size(120, 22);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.TabIndex = 6;
            //
            // lblUsuario
            //
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblUsuario.Location = new System.Drawing.Point(24, 112);
            this.lblUsuario.Text = "Usuario:";
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.TabIndex = 7;
            //
            // comboUsuario
            //
            this.comboUsuario.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboUsuario.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.comboUsuario.Location = new System.Drawing.Point(120, 109);
            this.comboUsuario.Size = new System.Drawing.Size(330, 25);
            this.comboUsuario.Name = "comboUsuario";
            this.comboUsuario.TabIndex = 8;
            //
            // lblOrden
            //
            this.lblOrden.AutoSize = true;
            this.lblOrden.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lblOrden.Location = new System.Drawing.Point(470, 112);
            this.lblOrden.Text = "N° orden:";
            this.lblOrden.Name = "lblOrden";
            this.lblOrden.TabIndex = 9;
            //
            // txtOrden
            //
            this.txtOrden.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.txtOrden.Location = new System.Drawing.Point(565, 109);
            this.txtOrden.MaxLength = 9;
            this.txtOrden.Size = new System.Drawing.Size(100, 25);
            this.txtOrden.Name = "txtOrden";
            this.txtOrden.TabIndex = 10;
            //
            // btnGenerar
            //
            this.btnGenerar.BackColor = System.Drawing.Color.SeaGreen;
            this.btnGenerar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnGenerar.ForeColor = System.Drawing.Color.White;
            this.btnGenerar.Location = new System.Drawing.Point(800, 104);
            this.btnGenerar.Size = new System.Drawing.Size(120, 34);
            this.btnGenerar.Text = "Generar";
            this.btnGenerar.UseVisualStyleBackColor = false;
            this.btnGenerar.Click += new System.EventHandler(this.btnGenerar_Click);
            this.btnGenerar.Name = "btnGenerar";
            this.btnGenerar.TabIndex = 11;
            //
            // btnImprimir
            //
            this.btnImprimir.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnImprimir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImprimir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnImprimir.ForeColor = System.Drawing.Color.White;
            this.btnImprimir.Location = new System.Drawing.Point(930, 104);
            this.btnImprimir.Size = new System.Drawing.Size(120, 34);
            this.btnImprimir.Text = "Imprimir";
            this.btnImprimir.UseVisualStyleBackColor = false;
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.TabIndex = 12;
            //
            // dataAuditoria
            //
            this.dataAuditoria.AllowUserToAddRows = false;
            this.dataAuditoria.AllowUserToDeleteRows = false;
            this.dataAuditoria.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dataAuditoria.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataAuditoria.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataAuditoria.Location = new System.Drawing.Point(24, 152);
            this.dataAuditoria.MultiSelect = false;
            this.dataAuditoria.ReadOnly = true;
            this.dataAuditoria.RowHeadersVisible = false;
            this.dataAuditoria.RowTemplate.Height = 24;
            this.dataAuditoria.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataAuditoria.Size = new System.Drawing.Size(1026, 426);
            this.dataAuditoria.Name = "dataAuditoria";
            this.dataAuditoria.TabIndex = 13;
            //
            // lblCantidad
            //
            this.lblCantidad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblCantidad.Location = new System.Drawing.Point(24, 594);
            this.lblCantidad.Text = "";
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.TabIndex = 14;
            //
            // btnSalir
            //
            this.btnSalir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSalir.BackColor = System.Drawing.Color.Gray;
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnSalir.ForeColor = System.Drawing.Color.White;
            this.btnSalir.Location = new System.Drawing.Point(930, 586);
            this.btnSalir.Size = new System.Drawing.Size(120, 34);
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.TabIndex = 15;
            //
            // Gestionar_auditoria
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1074, 632);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.lblCantidad);
            this.Controls.Add(this.dataAuditoria);
            this.Controls.Add(this.btnImprimir);
            this.Controls.Add(this.btnGenerar);
            this.Controls.Add(this.txtOrden);
            this.Controls.Add(this.lblOrden);
            this.Controls.Add(this.comboUsuario);
            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.dtpHasta);
            this.Controls.Add(this.lblHasta);
            this.Controls.Add(this.dtpDesde);
            this.Controls.Add(this.lblDesde);
            this.Controls.Add(this.comboReporte);
            this.Controls.Add(this.lblReporte);
            this.Controls.Add(this.lblTitulo);
            this.Name = "Gestionar_auditoria";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Auditoría";
            ((System.ComponentModel.ISupportInitialize)(this.dataAuditoria)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblReporte;
        private System.Windows.Forms.ComboBox comboReporte;
        private System.Windows.Forms.Label lblDesde;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private System.Windows.Forms.Label lblHasta;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.ComboBox comboUsuario;
        private System.Windows.Forms.Label lblOrden;
        private System.Windows.Forms.TextBox txtOrden;
        private System.Windows.Forms.Button btnGenerar;
        private System.Windows.Forms.Button btnImprimir;
        private System.Windows.Forms.DataGridView dataAuditoria;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.Button btnSalir;
    }
}
