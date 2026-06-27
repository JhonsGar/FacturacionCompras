namespace FacturacionCompras.Forms
{
    partial class FrmComparacionPrecios
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cmbProducto;
        private System.Windows.Forms.Button btnComparar;
        private System.Windows.Forms.DataGridView dgvResultados;
        private System.Windows.Forms.Label lblProducto;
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
            btnComparar = new Button();
            dgvResultados = new DataGridView();
            lblProducto = new Label();
            btnSalir = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvResultados).BeginInit();
            SuspendLayout();
            // 
            // cmbProducto
            // 
            cmbProducto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProducto.FormattingEnabled = true;
            cmbProducto.Location = new Point(80, 12);
            cmbProducto.Name = "cmbProducto";
            cmbProducto.Size = new Size(200, 23);
            cmbProducto.TabIndex = 1;
            // 
            // btnComparar
            // 
            btnComparar.BackColor = SystemColors.Control;
            btnComparar.Location = new Point(300, 11);
            btnComparar.Name = "btnComparar";
            btnComparar.Size = new Size(75, 23);
            btnComparar.TabIndex = 2;
            btnComparar.Text = "Comparar";
            btnComparar.UseVisualStyleBackColor = false;
            // 
            // dgvResultados
            // 
            dgvResultados.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvResultados.BackgroundColor = SystemColors.Control;
            dgvResultados.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResultados.Location = new Point(12, 50);
            dgvResultados.Name = "dgvResultados";
            dgvResultados.RowHeadersWidth = 51;
            dgvResultados.Size = new Size(710, 460);
            dgvResultados.TabIndex = 3;
            // 
            // lblProducto
            // 
            lblProducto.AutoSize = true;
            lblProducto.Location = new Point(12, 15);
            lblProducto.Name = "lblProducto";
            lblProducto.Size = new Size(59, 15);
            lblProducto.TabIndex = 0;
            lblProducto.Text = "Producto:";
            // 
            // btnSalir
            // 
            btnSalir.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSalir.BackColor = SystemColors.Control;
            btnSalir.Location = new Point(647, 520);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 30);
            btnSalir.TabIndex = 4;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            // 
            // FrmComparacionPrecios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(733, 571);
            Controls.Add(btnSalir);
            Controls.Add(dgvResultados);
            Controls.Add(btnComparar);
            Controls.Add(cmbProducto);
            Controls.Add(lblProducto);
            Name = "FrmComparacionPrecios";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Comparación de Precios";
            ((System.ComponentModel.ISupportInitialize)dgvResultados).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}