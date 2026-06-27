namespace FacturacionCompras.Forms
{
    partial class FrmHerramientas
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvHerramientas;
        private System.Windows.Forms.Button btnSalir;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvHerramientas = new DataGridView();
            btnSalir = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvHerramientas).BeginInit();
            SuspendLayout();
            // 
            // dgvHerramientas
            // 
            dgvHerramientas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvHerramientas.BackgroundColor = SystemColors.Window;
            dgvHerramientas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHerramientas.Location = new Point(18, 11);
            dgvHerramientas.Margin = new Padding(3, 2, 3, 2);
            dgvHerramientas.Name = "dgvHerramientas";
            dgvHerramientas.RowHeadersWidth = 51;
            dgvHerramientas.Size = new Size(837, 388);
            dgvHerramientas.TabIndex = 0;
            // 
            // btnSalir
            // 
            btnSalir.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSalir.Location = new Point(767, 459);
            btnSalir.Margin = new Padding(3, 2, 3, 2);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(88, 30);
            btnSalir.TabIndex = 1;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += btnSalir_Click;
            // 
            // FrmHerramientas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(881, 504);
            Controls.Add(btnSalir);
            Controls.Add(dgvHerramientas);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmHerramientas";
            Text = "Herramientas";
            ((System.ComponentModel.ISupportInitialize)dgvHerramientas).EndInit();
            ResumeLayout(false);
        }
    }
}