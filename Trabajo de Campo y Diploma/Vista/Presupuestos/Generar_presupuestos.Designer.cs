namespace Trabajo_de_Campo_y_Diploma.Vista.Presupuestos
{
    partial class Generar_presupuestos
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyleProdCosto = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyleCosto = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyleSubtotal = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblCliente = new System.Windows.Forms.Label();
            this.comboCliente = new System.Windows.Forms.ComboBox();
            this.lblProductos = new System.Windows.Forms.Label();
            this.lblPresupuesto = new System.Windows.Forms.Label();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.numCantidad = new System.Windows.Forms.NumericUpDown();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.dataProductos = new System.Windows.Forms.DataGridView();
            this.colProdCodigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProdDescripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProdCosto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataPresupuesto = new System.Windows.Forms.DataGridView();
            this.colCodigo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDescripcion = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCantidad = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCosto = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubtotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTotalTexto = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.btnVerPresupuestos = new System.Windows.Forms.Button();
            this.btnGuardarPresupuesto = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataProductos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataPresupuesto)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(24, 18);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(324, 37);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Generar Presupuesto";
            //
            // lblCliente
            //
            this.lblCliente.AutoSize = true;
            this.lblCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCliente.Location = new System.Drawing.Point(440, 28);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Size = new System.Drawing.Size(63, 18);
            this.lblCliente.TabIndex = 13;
            this.lblCliente.Text = "Cliente:";
            //
            // comboCliente
            //
            this.comboCliente.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.comboCliente.FormattingEnabled = true;
            this.comboCliente.Location = new System.Drawing.Point(513, 26);
            this.comboCliente.Name = "comboCliente";
            this.comboCliente.Size = new System.Drawing.Size(400, 25);
            this.comboCliente.TabIndex = 14;
            //
            // lblProductos
            //
            this.lblProductos.AutoSize = true;
            this.lblProductos.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProductos.Location = new System.Drawing.Point(24, 68);
            this.lblProductos.Name = "lblProductos";
            this.lblProductos.Size = new System.Drawing.Size(185, 18);
            this.lblProductos.TabIndex = 1;
            this.lblProductos.Text = "Productos disponibles";
            //
            // lblPresupuesto
            //
            this.lblPresupuesto.AutoSize = true;
            this.lblPresupuesto.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPresupuesto.Location = new System.Drawing.Point(536, 68);
            this.lblPresupuesto.Name = "lblPresupuesto";
            this.lblPresupuesto.Size = new System.Drawing.Size(103, 18);
            this.lblPresupuesto.TabIndex = 2;
            this.lblPresupuesto.Text = "Presupuesto";
            //
            // dataProductos
            //
            this.dataProductos.AllowUserToAddRows = false;
            this.dataProductos.AllowUserToDeleteRows = false;
            this.dataProductos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left))));
            this.dataProductos.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataProductos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataProductos.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colProdCodigo,
            this.colProdDescripcion,
            this.colProdCosto});
            this.dataProductos.Location = new System.Drawing.Point(24, 92);
            this.dataProductos.MultiSelect = false;
            this.dataProductos.Name = "dataProductos";
            this.dataProductos.ReadOnly = true;
            this.dataProductos.RowHeadersWidth = 51;
            this.dataProductos.RowTemplate.Height = 24;
            this.dataProductos.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataProductos.Size = new System.Drawing.Size(470, 356);
            this.dataProductos.TabIndex = 3;
            //
            // colProdCodigo
            //
            this.colProdCodigo.HeaderText = "Código";
            this.colProdCodigo.MinimumWidth = 6;
            this.colProdCodigo.Name = "colProdCodigo";
            this.colProdCodigo.ReadOnly = true;
            this.colProdCodigo.FillWeight = 60F;
            //
            // colProdDescripcion
            //
            this.colProdDescripcion.HeaderText = "Descripción";
            this.colProdDescripcion.MinimumWidth = 6;
            this.colProdDescripcion.Name = "colProdDescripcion";
            this.colProdDescripcion.ReadOnly = true;
            this.colProdDescripcion.FillWeight = 160F;
            //
            // colProdCosto
            //
            dataGridViewCellStyleProdCosto.Format = "C2";
            this.colProdCosto.DefaultCellStyle = dataGridViewCellStyleProdCosto;
            this.colProdCosto.HeaderText = "Costo";
            this.colProdCosto.MinimumWidth = 6;
            this.colProdCosto.Name = "colProdCosto";
            this.colProdCosto.ReadOnly = true;
            this.colProdCosto.FillWeight = 90F;
            //
            // lblCantidad
            //
            this.lblCantidad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCantidad.Location = new System.Drawing.Point(24, 466);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Size = new System.Drawing.Size(74, 18);
            this.lblCantidad.TabIndex = 4;
            this.lblCantidad.Text = "Cantidad:";
            //
            // numCantidad
            //
            this.numCantidad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.numCantidad.Location = new System.Drawing.Point(104, 464);
            this.numCantidad.Maximum = new decimal(new int[] {
            100000,
            0,
            0,
            0});
            this.numCantidad.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numCantidad.Name = "numCantidad";
            this.numCantidad.Size = new System.Drawing.Size(90, 22);
            this.numCantidad.TabIndex = 5;
            this.numCantidad.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            //
            // btnAgregar
            //
            this.btnAgregar.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnAgregar.BackColor = System.Drawing.Color.SeaGreen;
            this.btnAgregar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAgregar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnAgregar.ForeColor = System.Drawing.Color.White;
            this.btnAgregar.Location = new System.Drawing.Point(210, 458);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(160, 34);
            this.btnAgregar.TabIndex = 6;
            this.btnAgregar.Text = "Agregar  >>";
            this.btnAgregar.UseVisualStyleBackColor = false;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            //
            // dataPresupuesto
            //
            this.dataPresupuesto.AllowUserToAddRows = false;
            this.dataPresupuesto.AllowUserToDeleteRows = false;
            this.dataPresupuesto.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataPresupuesto.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataPresupuesto.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataPresupuesto.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCodigo,
            this.colDescripcion,
            this.colCantidad,
            this.colCosto,
            this.colSubtotal});
            this.dataPresupuesto.Location = new System.Drawing.Point(536, 92);
            this.dataPresupuesto.MultiSelect = false;
            this.dataPresupuesto.Name = "dataPresupuesto";
            this.dataPresupuesto.ReadOnly = true;
            this.dataPresupuesto.RowHeadersWidth = 51;
            this.dataPresupuesto.RowTemplate.Height = 24;
            this.dataPresupuesto.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataPresupuesto.Size = new System.Drawing.Size(624, 356);
            this.dataPresupuesto.TabIndex = 7;
            this.dataPresupuesto.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataPresupuesto_CellDoubleClick);
            //
            // colCodigo
            //
            this.colCodigo.HeaderText = "Código";
            this.colCodigo.MinimumWidth = 6;
            this.colCodigo.Name = "colCodigo";
            this.colCodigo.ReadOnly = true;
            this.colCodigo.FillWeight = 60F;
            //
            // colDescripcion
            //
            this.colDescripcion.HeaderText = "Descripción";
            this.colDescripcion.MinimumWidth = 6;
            this.colDescripcion.Name = "colDescripcion";
            this.colDescripcion.ReadOnly = true;
            this.colDescripcion.FillWeight = 150F;
            //
            // colCantidad
            //
            this.colCantidad.HeaderText = "Cantidad";
            this.colCantidad.MinimumWidth = 6;
            this.colCantidad.Name = "colCantidad";
            this.colCantidad.ReadOnly = true;
            this.colCantidad.FillWeight = 70F;
            //
            // colCosto
            //
            dataGridViewCellStyleCosto.Format = "C2";
            this.colCosto.DefaultCellStyle = dataGridViewCellStyleCosto;
            this.colCosto.HeaderText = "Costo";
            this.colCosto.MinimumWidth = 6;
            this.colCosto.Name = "colCosto";
            this.colCosto.ReadOnly = true;
            this.colCosto.FillWeight = 90F;
            //
            // colSubtotal
            //
            dataGridViewCellStyleSubtotal.Format = "C2";
            this.colSubtotal.DefaultCellStyle = dataGridViewCellStyleSubtotal;
            this.colSubtotal.HeaderText = "Subtotal";
            this.colSubtotal.MinimumWidth = 6;
            this.colSubtotal.Name = "colSubtotal";
            this.colSubtotal.ReadOnly = true;
            this.colSubtotal.FillWeight = 90F;
            //
            // lblTotalTexto
            //
            this.lblTotalTexto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotalTexto.AutoSize = true;
            this.lblTotalTexto.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalTexto.Location = new System.Drawing.Point(536, 462);
            this.lblTotalTexto.Name = "lblTotalTexto";
            this.lblTotalTexto.Size = new System.Drawing.Size(80, 24);
            this.lblTotalTexto.TabIndex = 8;
            this.lblTotalTexto.Text = "Total:";
            //
            // lblTotal
            //
            this.lblTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.Green;
            this.lblTotal.Location = new System.Drawing.Point(622, 462);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(63, 24);
            this.lblTotal.TabIndex = 9;
            this.lblTotal.Text = "$0.00";
            //
            // btnVerPresupuestos
            //
            this.btnVerPresupuestos.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnVerPresupuestos.BackColor = System.Drawing.Color.MediumPurple;
            this.btnVerPresupuestos.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerPresupuestos.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnVerPresupuestos.ForeColor = System.Drawing.Color.White;
            this.btnVerPresupuestos.Location = new System.Drawing.Point(830, 456);
            this.btnVerPresupuestos.Name = "btnVerPresupuestos";
            this.btnVerPresupuestos.Size = new System.Drawing.Size(105, 36);
            this.btnVerPresupuestos.TabIndex = 10;
            this.btnVerPresupuestos.Text = "Ver Presupuestos";
            this.btnVerPresupuestos.UseVisualStyleBackColor = false;
            this.btnVerPresupuestos.Click += new System.EventHandler(this.btnVerPresupuestos_Click);
            //
            // btnGuardarPresupuesto
            //
            this.btnGuardarPresupuesto.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGuardarPresupuesto.BackColor = System.Drawing.Color.LimeGreen;
            this.btnGuardarPresupuesto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardarPresupuesto.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnGuardarPresupuesto.ForeColor = System.Drawing.Color.White;
            this.btnGuardarPresupuesto.Location = new System.Drawing.Point(941, 456);
            this.btnGuardarPresupuesto.Name = "btnGuardarPresupuesto";
            this.btnGuardarPresupuesto.Size = new System.Drawing.Size(105, 36);
            this.btnGuardarPresupuesto.TabIndex = 11;
            this.btnGuardarPresupuesto.Text = "Guardar";
            this.btnGuardarPresupuesto.UseVisualStyleBackColor = false;
            this.btnGuardarPresupuesto.Click += new System.EventHandler(this.btnGuardarPresupuesto_Click);
            //
            // btnSalir
            //
            this.btnSalir.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSalir.BackColor = System.Drawing.Color.OrangeRed;
            this.btnSalir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSalir.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnSalir.ForeColor = System.Drawing.Color.White;
            this.btnSalir.Location = new System.Drawing.Point(1052, 456);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(105, 36);
            this.btnSalir.TabIndex = 12;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
            //
            // Generar_presupuestos
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 511);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnGuardarPresupuesto);
            this.Controls.Add(this.btnVerPresupuestos);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblTotalTexto);
            this.Controls.Add(this.dataPresupuesto);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.numCantidad);
            this.Controls.Add(this.lblCantidad);
            this.Controls.Add(this.dataProductos);
            this.Controls.Add(this.lblPresupuesto);
            this.Controls.Add(this.comboCliente);
            this.Controls.Add(this.lblCliente);
            this.Controls.Add(this.lblProductos);
            this.Controls.Add(this.lblTitulo);
            this.Name = "Generar_presupuestos";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Generar Presupuesto";
            this.Load += new System.EventHandler(this.Generar_presupuestos_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numCantidad)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataProductos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataPresupuesto)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.ComboBox comboCliente;
        private System.Windows.Forms.Label lblProductos;
        private System.Windows.Forms.Label lblPresupuesto;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.NumericUpDown numCantidad;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.DataGridView dataProductos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProdCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProdDescripcion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProdCosto;
        private System.Windows.Forms.DataGridView dataPresupuesto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCodigo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDescripcion;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCantidad;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCosto;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubtotal;
        private System.Windows.Forms.Label lblTotalTexto;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Button btnVerPresupuestos;
        private System.Windows.Forms.Button btnGuardarPresupuesto;
        private System.Windows.Forms.Button btnSalir;
    }
}
