namespace FacturacionCompras.Controls
{
    partial class DashboardControl
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblMateriales;
        private System.Windows.Forms.Label lblHerramientas;
        private System.Windows.Forms.Label lblEquipos;
        private System.Windows.Forms.Label lblStockTotal;
        private System.Windows.Forms.Label lblTituloTotal;
        private System.Windows.Forms.Label lblTituloMateriales;
        private System.Windows.Forms.Label lblTituloHerramientas;
        private System.Windows.Forms.Label lblTituloEquipos;
        private System.Windows.Forms.Label lblTituloStock;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTituloTotal = new System.Windows.Forms.Label();
            lblTotal = new System.Windows.Forms.Label();
            lblTituloMateriales = new System.Windows.Forms.Label();
            lblMateriales = new System.Windows.Forms.Label();
            lblTituloHerramientas = new System.Windows.Forms.Label();
            lblHerramientas = new System.Windows.Forms.Label();
            lblTituloEquipos = new System.Windows.Forms.Label();
            lblEquipos = new System.Windows.Forms.Label();
            lblTituloStock = new System.Windows.Forms.Label();
            lblStockTotal = new System.Windows.Forms.Label();
            SuspendLayout();

            // lblTituloTotal
            lblTituloTotal.AutoSize = true;
            lblTituloTotal.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblTituloTotal.Location = new System.Drawing.Point(30, 30);
            lblTituloTotal.Name = "lblTituloTotal";
            lblTituloTotal.Size = new System.Drawing.Size(168, 28);
            lblTituloTotal.Text = "Total Productos:";

            // lblTotal
            lblTotal.AutoSize = true;
            lblTotal.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            lblTotal.ForeColor = System.Drawing.Color.DarkBlue;
            lblTotal.Location = new System.Drawing.Point(220, 20);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new System.Drawing.Size(50, 54);
            lblTotal.Text = "0";

            // lblTituloMateriales
            lblTituloMateriales.AutoSize = true;
            lblTituloMateriales.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblTituloMateriales.Location = new System.Drawing.Point(30, 90);
            lblTituloMateriales.Name = "lblTituloMateriales";
            lblTituloMateriales.Size = new System.Drawing.Size(112, 28);
            lblTituloMateriales.Text = "Materiales:";

            // lblMateriales
            lblMateriales.AutoSize = true;
            lblMateriales.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            lblMateriales.ForeColor = System.Drawing.Color.Green;
            lblMateriales.Location = new System.Drawing.Point(220, 80);
            lblMateriales.Name = "lblMateriales";
            lblMateriales.Size = new System.Drawing.Size(50, 54);
            lblMateriales.Text = "0";

            // lblTituloHerramientas
            lblTituloHerramientas.AutoSize = true;
            lblTituloHerramientas.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblTituloHerramientas.Location = new System.Drawing.Point(30, 150);
            lblTituloHerramientas.Name = "lblTituloHerramientas";
            lblTituloHerramientas.Size = new System.Drawing.Size(139, 28);
            lblTituloHerramientas.Text = "Herramientas:";

            // lblHerramientas
            lblHerramientas.AutoSize = true;
            lblHerramientas.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            lblHerramientas.ForeColor = System.Drawing.Color.Orange;
            lblHerramientas.Location = new System.Drawing.Point(220, 140);
            lblHerramientas.Name = "lblHerramientas";
            lblHerramientas.Size = new System.Drawing.Size(50, 54);
            lblHerramientas.Text = "0";

            // lblTituloEquipos
            lblTituloEquipos.AutoSize = true;
            lblTituloEquipos.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblTituloEquipos.Location = new System.Drawing.Point(30, 210);
            lblTituloEquipos.Name = "lblTituloEquipos";
            lblTituloEquipos.Size = new System.Drawing.Size(90, 28);
            lblTituloEquipos.Text = "Equipos:";

            // lblEquipos
            lblEquipos.AutoSize = true;
            lblEquipos.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            lblEquipos.ForeColor = System.Drawing.Color.Purple;
            lblEquipos.Location = new System.Drawing.Point(220, 200);
            lblEquipos.Name = "lblEquipos";
            lblEquipos.Size = new System.Drawing.Size(50, 54);
            lblEquipos.Text = "0";

            // lblTituloStock
            lblTituloStock.AutoSize = true;
            lblTituloStock.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            lblTituloStock.Location = new System.Drawing.Point(30, 270);
            lblTituloStock.Name = "lblTituloStock";
            lblTituloStock.Size = new System.Drawing.Size(184, 28);
            lblTituloStock.Text = "Total en Existencia:";

            // lblStockTotal
            lblStockTotal.AutoSize = true;
            lblStockTotal.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            lblStockTotal.ForeColor = System.Drawing.Color.DarkRed;
            lblStockTotal.Location = new System.Drawing.Point(220, 260);
            lblStockTotal.Name = "lblStockTotal";
            lblStockTotal.Size = new System.Drawing.Size(50, 54);
            lblStockTotal.Text = "0";

            // DashboardControl
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            Controls.Add(lblStockTotal);
            Controls.Add(lblTituloStock);
            Controls.Add(lblEquipos);
            Controls.Add(lblTituloEquipos);
            Controls.Add(lblHerramientas);
            Controls.Add(lblTituloHerramientas);
            Controls.Add(lblMateriales);
            Controls.Add(lblTituloMateriales);
            Controls.Add(lblTotal);
            Controls.Add(lblTituloTotal);
            Name = "DashboardControl";
            Size = new System.Drawing.Size(800, 450);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}