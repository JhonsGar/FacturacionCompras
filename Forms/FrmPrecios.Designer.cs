namespace FacturacionCompras.Forms
{
    partial class FrmPrecios
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cmbProducto;
        private System.Windows.Forms.ComboBox cmbProveedor;
        private System.Windows.Forms.NumericUpDown nudPrecio;
        private System.Windows.Forms.Button btnGuardarPrecio;
        private System.Windows.Forms.DataGridView dgvPrecios;
        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.Label lblProveedor;
        private System.Windows.Forms.Label lblPrecio;
        private System.Windows.Forms.Button btnSalir;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            cmbProducto = new ComboBox();
            cmbProveedor = new ComboBox();
            nudPrecio = new NumericUpDown();
            btnGuardarPrecio = new Button();
            dgvPrecios = new DataGridView();
            lblProducto = new Label();
            lblProveedor = new Label();
            lblPrecio = new Label();
            btnSalir = new Button();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPrecios).BeginInit();
            SuspendLayout();
            // 
            // cmbProducto
            // 
            cmbProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProducto.FormattingEnabled = true;
            cmbProducto.Location = new Point(105, 15);
            cmbProducto.Margin = new Padding(3, 2, 3, 2);
            cmbProducto.Name = "cmbProducto";
            cmbProducto.Size = new Size(219, 23);
            cmbProducto.TabIndex = 1;
            // 
            // cmbProveedor
            // 
            cmbProveedor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProveedor.FormattingEnabled = true;
            cmbProveedor.Location = new Point(105, 45);
            cmbProveedor.Margin = new Padding(3, 2, 3, 2);
            cmbProveedor.Name = "cmbProveedor";
            cmbProveedor.Size = new Size(219, 23);
            cmbProveedor.TabIndex = 3;
            // 
            // nudPrecio
            // 
            nudPrecio.DecimalPlaces = 2;
            nudPrecio.Location = new Point(105, 75);
            nudPrecio.Margin = new Padding(3, 2, 3, 2);
            nudPrecio.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            nudPrecio.Name = "nudPrecio";
            nudPrecio.Size = new Size(131, 23);
            nudPrecio.TabIndex = 5;
            // 
            // btnGuardarPrecio
            // 
            btnGuardarPrecio.Location = new Point(254, 74);
            btnGuardarPrecio.Margin = new Padding(3, 2, 3, 2);
            btnGuardarPrecio.Name = "btnGuardarPrecio";
            btnGuardarPrecio.Size = new Size(88, 22);
            btnGuardarPrecio.TabIndex = 6;
            btnGuardarPrecio.Text = "Guardar";
            btnGuardarPrecio.UseVisualStyleBackColor = true;
            // 
            // dgvPrecios
            // 
            dgvPrecios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPrecios.BackgroundColor = SystemColors.Control;
            dgvPrecios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPrecios.Location = new Point(18, 112);
            dgvPrecios.Margin = new Padding(3, 2, 3, 2);
            dgvPrecios.Name = "dgvPrecios";
            dgvPrecios.RowHeadersWidth = 51;
            dgvPrecios.Size = new Size(700, 300);
            dgvPrecios.TabIndex = 7;
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(18, 17);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(59, 15);
            lblProducto.TabIndex = 0;
            lblProducto.Text = "Producto:";
            // 
            // lblProveedor
            // 
            lblProveedor.AutoSize = true;
            lblProveedor.Location = new Point(18, 47);
            lblProveedor.Name = "lblProveedor";
            lblProveedor.Size = new Size(64, 15);
            lblProveedor.TabIndex = 2;
            lblProveedor.Text = "Proveedor:";
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(18, 77);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(43, 15);
            lblPrecio.TabIndex = 4;
            lblPrecio.Text = "Precio:";
            // 
            // btnSalir
            // 
            btnSalir.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSalir.Location = new Point(665, 428);
            btnSalir.Margin = new Padding(3, 2, 3, 2);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(88, 30);
            btnSalir.TabIndex = 8;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // FrmPrecios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(788, 488);
            Controls.Add(btnSalir);
            Controls.Add(dgvPrecios);
            Controls.Add(btnGuardarPrecio);
            Controls.Add(nudPrecio);
            Controls.Add(lblPrecio);
            Controls.Add(cmbProveedor);
            Controls.Add(lblProveedor);
            Controls.Add(cmbProducto);
            Controls.Add(lblProducto);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmPrecios";
            Text = "Gestión de Precios";
            ((System.ComponentModel.ISupportInitialize)nudPrecio).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPrecios).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}