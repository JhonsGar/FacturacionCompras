namespace FacturacionCompras.Forms
{
    partial class FrmAgregarPrecio
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblProducto;
        private System.Windows.Forms.ComboBox cmbProveedor;
        private System.Windows.Forms.NumericUpDown nudPrecio;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCancelar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblProducto = new Label();
            cmbProveedor = new ComboBox();
            nudPrecio = new NumericUpDown();
            btnGuardar = new Button();
            btnCancelar = new Button();
            ((System.ComponentModel.ISupportInitialize)nudPrecio).BeginInit();
            SuspendLayout();
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblProducto.Location = new Point(18, 15);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(75, 19);
            lblProducto.TabIndex = 5;
            lblProducto.Text = "Producto:";
            lblProducto.Click += lblProducto_Click;
            // 
            // cmbProveedor
            // 
            cmbProveedor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProveedor.FormattingEnabled = true;
            cmbProveedor.Location = new Point(18, 45);
            cmbProveedor.Margin = new Padding(3, 2, 3, 2);
            cmbProveedor.Name = "cmbProveedor";
            cmbProveedor.Size = new Size(219, 23);
            cmbProveedor.TabIndex = 1;
            // 
            // nudPrecio
            // 
            nudPrecio.DecimalPlaces = 2;
            nudPrecio.Location = new Point(18, 75);
            nudPrecio.Margin = new Padding(3, 2, 3, 2);
            nudPrecio.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            nudPrecio.Name = "nudPrecio";
            nudPrecio.Size = new Size(131, 23);
            nudPrecio.TabIndex = 2;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(18, 112);
            btnGuardar.Margin = new Padding(3, 2, 3, 2);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(88, 26);
            btnGuardar.TabIndex = 3;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(114, 112);
            btnCancelar.Margin = new Padding(3, 2, 3, 2);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(88, 26);
            btnCancelar.TabIndex = 4;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmAgregarPrecio
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(262, 165);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(nudPrecio);
            Controls.Add(cmbProveedor);
            Controls.Add(lblProducto);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmAgregarPrecio";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Agregar Precio";
            ((System.ComponentModel.ISupportInitialize)nudPrecio).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}