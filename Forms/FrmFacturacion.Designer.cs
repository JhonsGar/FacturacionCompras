namespace FacturacionCompras.Forms
{
    partial class FrmFacturacion
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtNumeroFactura;
        private System.Windows.Forms.ComboBox cmbProveedor;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.ComboBox cmbProductoDetalle;
        private System.Windows.Forms.NumericUpDown nudCantidad;
        private System.Windows.Forms.TextBox txtPrecioUnitario;
        private System.Windows.Forms.Button btnAgregarLinea;
        private System.Windows.Forms.Button btnGuardarFactura;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.DataGridView dgvDetalle;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblNumeroFactura;
        private System.Windows.Forms.Label lblProveedor;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.Label lblPrecioUnitario;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            txtNumeroFactura = new TextBox();
            cmbProveedor = new ComboBox();
            dtpFecha = new DateTimePicker();
            cmbProductoDetalle = new ComboBox();
            nudCantidad = new NumericUpDown();
            txtPrecioUnitario = new TextBox();
            btnAgregarLinea = new Button();
            btnGuardarFactura = new Button();
            btnSalir = new Button();
            dgvDetalle = new DataGridView();
            lblTotal = new Label();
            lblNumeroFactura = new Label();
            lblProveedor = new Label();
            lblFecha = new Label();
            lblProducto = new Label();
            lblCantidad = new Label();
            lblPrecioUnitario = new Label();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
            SuspendLayout();
            // 
            // txtNumeroFactura
            // 
            txtNumeroFactura.Location = new Point(122, 13);
            txtNumeroFactura.Margin = new Padding(3, 2, 3, 2);
            txtNumeroFactura.Name = "txtNumeroFactura";
            txtNumeroFactura.Size = new Size(132, 23);
            txtNumeroFactura.TabIndex = 0;
            // 
            // cmbProveedor
            // 
            cmbProveedor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProveedor.Location = new Point(350, 13);
            cmbProveedor.Margin = new Padding(3, 2, 3, 2);
            cmbProveedor.Name = "cmbProveedor";
            cmbProveedor.Size = new Size(176, 23);
            cmbProveedor.TabIndex = 1;
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(604, 13);
            dtpFecha.Margin = new Padding(3, 2, 3, 2);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(114, 23);
            dtpFecha.TabIndex = 2;
            // 
            // cmbProductoDetalle
            // 
            cmbProductoDetalle.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProductoDetalle.Location = new Point(88, 260);
            cmbProductoDetalle.Margin = new Padding(3, 2, 3, 2);
            cmbProductoDetalle.Name = "cmbProductoDetalle";
            cmbProductoDetalle.Size = new Size(176, 23);
            cmbProductoDetalle.TabIndex = 4;
            // 
            // nudCantidad
            // 
            nudCantidad.DecimalPlaces = 2;
            nudCantidad.Location = new Point(350, 260);
            nudCantidad.Margin = new Padding(3, 2, 3, 2);
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(70, 23);
            nudCantidad.TabIndex = 5;
            // 
            // txtPrecioUnitario
            // 
            txtPrecioUnitario.Location = new Point(534, 260);
            txtPrecioUnitario.Margin = new Padding(3, 2, 3, 2);
            txtPrecioUnitario.Name = "txtPrecioUnitario";
            txtPrecioUnitario.Size = new Size(88, 23);
            txtPrecioUnitario.TabIndex = 6;
            // 
            // btnAgregarLinea
            // 
            btnAgregarLinea.Location = new Point(648, 259);
            btnAgregarLinea.Margin = new Padding(3, 2, 3, 2);
            btnAgregarLinea.Name = "btnAgregarLinea";
            btnAgregarLinea.Size = new Size(70, 22);
            btnAgregarLinea.TabIndex = 7;
            btnAgregarLinea.Text = "Agregar";
            btnAgregarLinea.UseVisualStyleBackColor = true;
            // 
            // btnGuardarFactura
            // 
            btnGuardarFactura.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnGuardarFactura.Location = new Point(508, 405);
            btnGuardarFactura.Margin = new Padding(3, 2, 3, 2);
            btnGuardarFactura.Name = "btnGuardarFactura";
            btnGuardarFactura.Size = new Size(105, 30);
            btnGuardarFactura.TabIndex = 8;
            btnGuardarFactura.Text = "Guardar";
            btnGuardarFactura.UseVisualStyleBackColor = true;
            // 
            // btnSalir
            // 
            btnSalir.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSalir.Location = new Point(630, 405);
            btnSalir.Margin = new Padding(3, 2, 3, 2);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(88, 30);
            btnSalir.TabIndex = 9;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // dgvDetalle
            // 
            dgvDetalle.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvDetalle.BackgroundColor = SystemColors.Window;
            dgvDetalle.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDetalle.Location = new Point(12, 52);
            dgvDetalle.Margin = new Padding(3, 2, 3, 2);
            dgvDetalle.Name = "dgvDetalle";
            dgvDetalle.RowHeadersWidth = 51;
            dgvDetalle.Size = new Size(705, 188);
            dgvDetalle.TabIndex = 3;
            // 
            // lblTotal
            // 
            lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotal.Location = new Point(12, 308);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(65, 21);
            lblTotal.TabIndex = 10;
            lblTotal.Text = "Total: 0";
            // 
            // lblNumeroFactura
            // 
            lblNumeroFactura.AutoSize = true;
            lblNumeroFactura.Location = new Point(12, 15);
            lblNumeroFactura.Name = "lblNumeroFactura";
            lblNumeroFactura.Size = new Size(96, 15);
            lblNumeroFactura.TabIndex = 16;
            lblNumeroFactura.Text = "Número Factura:";
            // 
            // lblProveedor
            // 
            lblProveedor.AutoSize = true;
            lblProveedor.Location = new Point(280, 15);
            lblProveedor.Name = "lblProveedor";
            lblProveedor.Size = new Size(64, 15);
            lblProveedor.TabIndex = 15;
            lblProveedor.Text = "Proveedor:";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(551, 15);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(41, 15);
            lblFecha.TabIndex = 14;
            lblFecha.Text = "Fecha:";
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(12, 262);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(59, 15);
            lblProducto.TabIndex = 13;
            lblProducto.Text = "Producto:";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(280, 262);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(58, 15);
            lblCantidad.TabIndex = 12;
            lblCantidad.Text = "Cantidad:";
            // 
            // lblPrecioUnitario
            // 
            lblPrecioUnitario.AutoSize = true;
            lblPrecioUnitario.Location = new Point(438, 262);
            lblPrecioUnitario.Name = "lblPrecioUnitario";
            lblPrecioUnitario.Size = new Size(88, 15);
            lblPrecioUnitario.TabIndex = 11;
            lblPrecioUnitario.Text = "Precio Unitario:";
            // 
            // FrmFacturacion
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(744, 450);
            Controls.Add(btnSalir);
            Controls.Add(btnGuardarFactura);
            Controls.Add(lblTotal);
            Controls.Add(btnAgregarLinea);
            Controls.Add(txtPrecioUnitario);
            Controls.Add(lblPrecioUnitario);
            Controls.Add(nudCantidad);
            Controls.Add(lblCantidad);
            Controls.Add(cmbProductoDetalle);
            Controls.Add(lblProducto);
            Controls.Add(dgvDetalle);
            Controls.Add(dtpFecha);
            Controls.Add(lblFecha);
            Controls.Add(cmbProveedor);
            Controls.Add(lblProveedor);
            Controls.Add(txtNumeroFactura);
            Controls.Add(lblNumeroFactura);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmFacturacion";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Nueva Factura";
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}