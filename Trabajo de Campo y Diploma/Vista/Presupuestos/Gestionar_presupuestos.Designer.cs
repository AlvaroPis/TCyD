namespace Trabajo_de_Campo_y_Diploma.Vista.Presupuestos
{
    partial class Gestionar_presupuestos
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyleTotal = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStylePrecio = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyleSub = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblDetalle = new System.Windows.Forms.Label();
            this.dataPresupuestos = new System.Windows.Forms.DataGridView();
            this.colPresId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFecha = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCliente = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataDetalle = new System.Windows.Forms.DataGridView();
            this.colDetCodigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDetDescripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDetCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDetPrecio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDetSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnImprimir = new System.Windows.Forms.Button();
            this.btnBorrar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataPresupuestos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataDetalle)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(24, 18);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(358, 37);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Presupuestos Guardados";
            //
            // lblDetalle
            //
            this.lblDetalle.AutoSize = true;
            this.lblDetalle.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDetalle.Location = new System.Drawing.Point(24, 378);
            this.lblDetalle.Name = "lblDetalle";
            this.lblDetalle.Size = new System.Drawing.Size(144, 18);
            this.lblDetalle.TabIndex = 1;
            this.lblDetalle.Text = "Detalle del presupuesto";
            //
            // dataPresupuestos
            //
            this.dataPresupuestos.AllowUserToAddRows = false;
            this.dataPresupuestos.AllowUserToDeleteRows = false;
            this.dataPresupuestos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataPresupuestos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataPresupuestos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataPresupuestos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colPresId,
            this.colFecha,
            this.colCliente,
            this.colTotal});
            this.dataPresupuestos.Location = new System.Drawing.Point(24, 70);
            this.dataPresupuestos.MultiSelect = false;
            this.dataPresupuestos.Name = "dataPresupuestos";
            this.dataPresupuestos.ReadOnly = true;
            this.dataPresupuestos.RowHeadersWidth = 51;
            this.dataPresupuestos.RowTemplate.Height = 24;
            this.dataPresupuestos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataPresupuestos.Size = new System.Drawing.Size(560, 296);
            this.dataPresupuestos.TabIndex = 2;
            this.dataPresupuestos.SelectionChanged += new System.EventHandler(this.dataPresupuestos_SelectionChanged);
            //
            // colPresId
            //
            this.colPresId.HeaderText = "Código";
            this.colPresId.MinimumWidth = 6;
            this.colPresId.Name = "colPresId";
            this.colPresId.ReadOnly = true;
            this.colPresId.FillWeight = 50F;
            //
            // colFecha
            //
            this.colFecha.HeaderText = "Fecha";
            this.colFecha.MinimumWidth = 6;
            this.colFecha.Name = "colFecha";
            this.colFecha.ReadOnly = true;
            this.colFecha.FillWeight = 110F;
            //
            // colCliente
            //
            this.colCliente.HeaderText = "Cliente";
            this.colCliente.MinimumWidth = 6;
            this.colCliente.Name = "colCliente";
            this.colCliente.ReadOnly = true;
            this.colCliente.FillWeight = 120F;
            //
            // colTotal
            //
            dataGridViewCellStyleTotal.Format = "C2";
            this.colTotal.DefaultCellStyle = dataGridViewCellStyleTotal;
            this.colTotal.HeaderText = "Total";
            this.colTotal.MinimumWidth = 6;
            this.colTotal.Name = "colTotal";
            this.colTotal.ReadOnly = true;
            this.colTotal.FillWeight = 90F;
            //
            // dataDetalle
            //
            this.dataDetalle.AllowUserToAddRows = false;
            this.dataDetalle.AllowUserToDeleteRows = false;
            this.dataDetalle.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataDetalle.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataDetalle.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataDetalle.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDetCodigo,
            this.colDetDescripcion,
            this.colDetCantidad,
            this.colDetPrecio,
            this.colDetSubtotal});
            this.dataDetalle.Location = new System.Drawing.Point(24, 402);
            this.dataDetalle.Name = "dataDetalle";
            this.dataDetalle.ReadOnly = true;
            this.dataDetalle.RowHeadersWidth = 51;
            this.dataDetalle.RowTemplate.Height = 24;
            this.dataDetalle.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataDetalle.Size = new System.Drawing.Size(560, 170);
            this.dataDetalle.TabIndex = 3;
            //
            // colDetCodigo
            //
            this.colDetCodigo.HeaderText = "Código";
            this.colDetCodigo.MinimumWidth = 6;
            this.colDetCodigo.Name = "colDetCodigo";
            this.colDetCodigo.ReadOnly = true;
            this.colDetCodigo.FillWeight = 50F;
            //
            // colDetDescripcion
            //
            this.colDetDescripcion.HeaderText = "Descripción";
            this.colDetDescripcion.MinimumWidth = 6;
            this.colDetDescripcion.Name = "colDetDescripcion";
            this.colDetDescripcion.ReadOnly = true;
            this.colDetDescripcion.FillWeight = 150F;
            //
            // colDetCantidad
            //
            this.colDetCantidad.HeaderText = "Cantidad";
            this.colDetCantidad.MinimumWidth = 6;
            this.colDetCantidad.Name = "colDetCantidad";
            this.colDetCantidad.ReadOnly = true;
            this.colDetCantidad.FillWeight = 70F;
            //
            // colDetPrecio
            //
            dataGridViewCellStylePrecio.Format = "C2";
            this.colDetPrecio.DefaultCellStyle = dataGridViewCellStylePrecio;
            this.colDetPrecio.HeaderText = "Precio Unit.";
            this.colDetPrecio.MinimumWidth = 6;
            this.colDetPrecio.Name = "colDetPrecio";
            this.colDetPrecio.ReadOnly = true;
            this.colDetPrecio.FillWeight = 90F;
            //
            // colDetSubtotal
            //
            dataGridViewCellStyleSub.Format = "C2";
            this.colDetSubtotal.DefaultCellStyle = dataGridViewCellStyleSub;
            this.colDetSubtotal.HeaderText = "Subtotal";
            this.colDetSubtotal.MinimumWidth = 6;
            this.colDetSubtotal.Name = "colDetSubtotal";
            this.colDetSubtotal.ReadOnly = true;
            this.colDetSubtotal.FillWeight = 90F;
            //
            // btnImprimir
            //
            this.btnImprimir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnImprimir.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnImprimir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImprimir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnImprimir.ForeColor = System.Drawing.Color.White;
            this.btnImprimir.Location = new System.Drawing.Point(610, 70);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Size = new System.Drawing.Size(150, 45);
            this.btnImprimir.TabIndex = 4;
            this.btnImprimir.Text = "Imprimir";
            this.btnImprimir.UseVisualStyleBackColor = false;
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            //
            // btnBorrar
            //
            this.btnBorrar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBorrar.BackColor = System.Drawing.Color.OrangeRed;
            this.btnBorrar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBorrar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnBorrar.ForeColor = System.Drawing.Color.White;
            this.btnBorrar.Location = new System.Drawing.Point(610, 129);
            this.btnBorrar.Name = "btnBorrar";
            this.btnBorrar.Size = new System.Drawing.Size(150, 45);
            this.btnBorrar.TabIndex = 5;
            this.btnBorrar.Text = "Borrar";
            this.btnBorrar.UseVisualStyleBackColor = false;
            this.btnBorrar.Click += new System.EventHandler(this.btnBorrar_Click);
            //
            // btnSalir
            //
            this.btnSalir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSalir.BackColor = System.Drawing.Color.Gray;
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnSalir.ForeColor = System.Drawing.Color.White;
            this.btnSalir.Location = new System.Drawing.Point(610, 527);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(150, 45);
            this.btnSalir.TabIndex = 6;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            //
            // Gestionar_presupuestos
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 597);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnBorrar);
            this.Controls.Add(this.btnImprimir);
            this.Controls.Add(this.dataDetalle);
            this.Controls.Add(this.dataPresupuestos);
            this.Controls.Add(this.lblDetalle);
            this.Controls.Add(this.lblTitulo);
            this.Name = "Gestionar_presupuestos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Presupuestos Guardados";
            this.Load += new System.EventHandler(this.Gestionar_presupuestos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataPresupuestos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataDetalle)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblDetalle;
        private System.Windows.Forms.DataGridView dataPresupuestos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPresId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFecha;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCliente;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.DataGridView dataDetalle;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetDescripcion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetPrecio;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDetSubtotal;
        private System.Windows.Forms.Button btnImprimir;
        private System.Windows.Forms.Button btnBorrar;
        private System.Windows.Forms.Button btnSalir;
    }
}
