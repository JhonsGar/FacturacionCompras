namespace FacturacionCompras.Forms
{
    partial class FrmListadoFacturas
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelSuperior;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.Button btnNueva;
        private System.Windows.Forms.DataGridView dgvFacturas;
        private System.Windows.Forms.Panel panelInferior;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnPagos;
        private System.Windows.Forms.Button btnSalir;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmListadoFacturas));
            panelSuperior = new Panel();
            lblBuscar = new Label();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            btnNueva = new Button();
            dgvFacturas = new DataGridView();
            panelInferior = new Panel();
            btnEliminar = new Button();
            btnEditar = new Button();
            btnPagos = new Button();
            btnSalir = new Button();
            panelSuperior.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFacturas).BeginInit();
            panelInferior.SuspendLayout();
            SuspendLayout();
            // 
            // panelSuperior
            // 
            resources.ApplyResources(panelSuperior, "panelSuperior");
            panelSuperior.BackColor = SystemColors.Highlight;
            panelSuperior.Controls.Add(lblBuscar);
            panelSuperior.Controls.Add(txtBuscar);
            panelSuperior.Controls.Add(btnBuscar);
            panelSuperior.Controls.Add(btnNueva);
            panelSuperior.Name = "panelSuperior";
            // 
            // lblBuscar
            // 
            resources.ApplyResources(lblBuscar, "lblBuscar");
            lblBuscar.Name = "lblBuscar";
            // 
            // txtBuscar
            // 
            resources.ApplyResources(txtBuscar, "txtBuscar");
            txtBuscar.Name = "txtBuscar";
            txtBuscar.KeyPress += txtBuscar_KeyPress;
            // 
            // btnBuscar
            // 
            resources.ApplyResources(btnBuscar, "btnBuscar");
            btnBuscar.BackColor = SystemColors.Highlight;
            btnBuscar.ForeColor = SystemColors.Window;
            btnBuscar.Name = "btnBuscar";
            btnBuscar.UseVisualStyleBackColor = false;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnNueva
            // 
            resources.ApplyResources(btnNueva, "btnNueva");
            btnNueva.BackColor = SystemColors.Highlight;
            btnNueva.ForeColor = SystemColors.Window;
            btnNueva.Name = "btnNueva";
            btnNueva.UseVisualStyleBackColor = false;
            btnNueva.Click += btnNueva_Click;
            // 
            // dgvFacturas
            // 
            resources.ApplyResources(dgvFacturas, "dgvFacturas");
            dgvFacturas.BackgroundColor = Color.White;
            dgvFacturas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvFacturas.Name = "dgvFacturas";
            dgvFacturas.ReadOnly = true;
            dgvFacturas.RowHeadersVisible = false;
            dgvFacturas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // 
            // panelInferior
            // 
            resources.ApplyResources(panelInferior, "panelInferior");
            panelInferior.BackColor = SystemColors.Highlight;
            panelInferior.Controls.Add(btnEliminar);
            panelInferior.Controls.Add(btnEditar);
            panelInferior.Controls.Add(btnPagos);
            panelInferior.Controls.Add(btnSalir);
            panelInferior.Name = "panelInferior";
            // 
            // btnEliminar
            // 
            resources.ApplyResources(btnEliminar, "btnEliminar");
            btnEliminar.BackColor = SystemColors.Highlight;
            btnEliminar.ForeColor = SystemColors.Window;
            btnEliminar.Name = "btnEliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnEditar
            // 
            resources.ApplyResources(btnEditar, "btnEditar");
            btnEditar.BackColor = SystemColors.Highlight;
            btnEditar.ForeColor = SystemColors.Window;
            btnEditar.Name = "btnEditar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnPagos
            // 
            resources.ApplyResources(btnPagos, "btnPagos");
            btnPagos.BackColor = SystemColors.Highlight;
            btnPagos.ForeColor = SystemColors.Window;
            btnPagos.Name = "btnPagos";
            btnPagos.UseVisualStyleBackColor = false;
            btnPagos.Click += btnPagos_Click;
            // 
            // btnSalir
            // 
            resources.ApplyResources(btnSalir, "btnSalir");
            btnSalir.BackColor = SystemColors.Highlight;
            btnSalir.ForeColor = SystemColors.Window;
            btnSalir.Name = "btnSalir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // FrmListadoFacturas
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            Controls.Add(dgvFacturas);
            Controls.Add(panelInferior);
            Controls.Add(panelSuperior);
            Name = "FrmListadoFacturas";
            Load += FrmListadoFacturas_Load;
            panelSuperior.ResumeLayout(false);
            panelSuperior.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFacturas).EndInit();
            panelInferior.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}