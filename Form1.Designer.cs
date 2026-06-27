namespace FacturacionCompras
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // ========== CONTROLES DEL MENÚ LATERAL ==========
        private System.Windows.Forms.Panel panelLateral;
        private System.Windows.Forms.Panel panelContenido;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnProductos;
        private System.Windows.Forms.Button btnPrecios;
        private System.Windows.Forms.Button btnProveedores;
        private System.Windows.Forms.Button btnInventarioGeneral;
        private System.Windows.Forms.Button btnRRHH;
        private System.Windows.Forms.Button btnPresupuesto;
        private System.Windows.Forms.Button btnAvanceObra;
        private System.Windows.Forms.Button btnEquipos;
        private System.Windows.Forms.Button btnHerramientas;
        private System.Windows.Forms.Button btnCompras;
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
            panelLateral = new Panel();
            btnSalir = new Button();
            btnPagos = new Button();
            btnCompras = new Button();
            btnHerramientas = new Button();
            btnEquipos = new Button();
            btnAvanceObra = new Button();
            btnPresupuesto = new Button();
            btnRRHH = new Button();
            btnInventarioGeneral = new Button();
            btnProveedores = new Button();
            btnPrecios = new Button();
            btnProductos = new Button();
            btnDashboard = new Button();
            panelContenido = new Panel();
            panelLateral.SuspendLayout();
            SuspendLayout();
            // 
            // panelLateral
            // 
            panelLateral.BackColor = SystemColors.Highlight;
            panelLateral.Controls.Add(btnSalir);
            panelLateral.Controls.Add(btnPagos);
            panelLateral.Controls.Add(btnCompras);
            panelLateral.Controls.Add(btnHerramientas);
            panelLateral.Controls.Add(btnEquipos);
            panelLateral.Controls.Add(btnAvanceObra);
            panelLateral.Controls.Add(btnPresupuesto);
            panelLateral.Controls.Add(btnRRHH);
            panelLateral.Controls.Add(btnInventarioGeneral);
            panelLateral.Controls.Add(btnProveedores);
            panelLateral.Controls.Add(btnPrecios);
            panelLateral.Controls.Add(btnProductos);
            panelLateral.Controls.Add(btnDashboard);
            panelLateral.Dock = DockStyle.Left;
            panelLateral.Location = new Point(0, 0);
            panelLateral.Margin = new Padding(3, 2, 3, 2);
            panelLateral.Name = "panelLateral";
            panelLateral.Size = new Size(192, 646);
            panelLateral.TabIndex = 0;
            // 
            // btnSalir
            // 
            btnSalir.BackColor = Color.Transparent;
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.Font = new Font("Segoe UI", 10F);
            btnSalir.ForeColor = Color.White;
            btnSalir.Location = new Point(0, 562);
            btnSalir.Margin = new Padding(3, 2, 3, 2);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(192, 38);
            btnSalir.TabIndex = 12;
            btnSalir.Text = "🚪 Salir";
            btnSalir.TextAlign = ContentAlignment.MiddleLeft;
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            // 
            // btnPagos
            // 
            btnPagos.BackColor = Color.Transparent;
            btnPagos.FlatStyle = FlatStyle.Flat;
            btnPagos.Font = new Font("Segoe UI", 10F);
            btnPagos.ForeColor = Color.White;
            btnPagos.Location = new Point(0, 518);
            btnPagos.Margin = new Padding(3, 2, 3, 2);
            btnPagos.Name = "btnPagos";
            btnPagos.Size = new Size(192, 38);
            btnPagos.TabIndex = 11;
            btnPagos.Text = "💸 Pagos";
            btnPagos.TextAlign = ContentAlignment.MiddleLeft;
            btnPagos.UseVisualStyleBackColor = false;
            btnPagos.Click += btnPagos_Click;
            // 
            // btnCompras
            // 
            btnCompras.BackColor = Color.Transparent;
            btnCompras.FlatStyle = FlatStyle.Flat;
            btnCompras.Font = new Font("Segoe UI", 10F);
            btnCompras.ForeColor = Color.White;
            btnCompras.Location = new Point(0, 472);
            btnCompras.Margin = new Padding(3, 2, 3, 2);
            btnCompras.Name = "btnCompras";
            btnCompras.Size = new Size(192, 38);
            btnCompras.TabIndex = 10;
            btnCompras.Text = "📋 Compras";
            btnCompras.TextAlign = ContentAlignment.MiddleLeft;
            btnCompras.UseVisualStyleBackColor = false;
            btnCompras.Click += btnCompras_Click;
            // 
            // btnHerramientas
            // 
            btnHerramientas.BackColor = Color.Transparent;
            btnHerramientas.FlatStyle = FlatStyle.Flat;
            btnHerramientas.Font = new Font("Segoe UI", 10F);
            btnHerramientas.ForeColor = Color.White;
            btnHerramientas.Location = new Point(0, 428);
            btnHerramientas.Margin = new Padding(3, 2, 3, 2);
            btnHerramientas.Name = "btnHerramientas";
            btnHerramientas.Size = new Size(192, 38);
            btnHerramientas.TabIndex = 9;
            btnHerramientas.Text = "🔧 Herramientas";
            btnHerramientas.TextAlign = ContentAlignment.MiddleLeft;
            btnHerramientas.UseVisualStyleBackColor = false;
            btnHerramientas.Click += btnHerramientas_Click;
            // 
            // btnEquipos
            // 
            btnEquipos.BackColor = Color.Transparent;
            btnEquipos.FlatStyle = FlatStyle.Flat;
            btnEquipos.Font = new Font("Segoe UI", 10F);
            btnEquipos.ForeColor = Color.White;
            btnEquipos.Location = new Point(0, 382);
            btnEquipos.Margin = new Padding(3, 2, 3, 2);
            btnEquipos.Name = "btnEquipos";
            btnEquipos.Size = new Size(192, 38);
            btnEquipos.TabIndex = 8;
            btnEquipos.Text = "🛠️ Equipos";
            btnEquipos.TextAlign = ContentAlignment.MiddleLeft;
            btnEquipos.UseVisualStyleBackColor = false;
            btnEquipos.Click += btnEquipos_Click;
            // 
            // btnAvanceObra
            // 
            btnAvanceObra.BackColor = Color.Transparent;
            btnAvanceObra.FlatStyle = FlatStyle.Flat;
            btnAvanceObra.Font = new Font("Segoe UI", 10F);
            btnAvanceObra.ForeColor = Color.White;
            btnAvanceObra.Location = new Point(0, 338);
            btnAvanceObra.Margin = new Padding(3, 2, 3, 2);
            btnAvanceObra.Name = "btnAvanceObra";
            btnAvanceObra.Size = new Size(192, 38);
            btnAvanceObra.TabIndex = 7;
            btnAvanceObra.Text = "📈 Avance de Obra";
            btnAvanceObra.TextAlign = ContentAlignment.MiddleLeft;
            btnAvanceObra.UseVisualStyleBackColor = false;
            btnAvanceObra.Click += btnAvanceObra_Click;
            // 
            // btnPresupuesto
            // 
            btnPresupuesto.BackColor = Color.Transparent;
            btnPresupuesto.FlatStyle = FlatStyle.Flat;
            btnPresupuesto.Font = new Font("Segoe UI", 10F);
            btnPresupuesto.ForeColor = Color.White;
            btnPresupuesto.Location = new Point(0, 292);
            btnPresupuesto.Margin = new Padding(3, 2, 3, 2);
            btnPresupuesto.Name = "btnPresupuesto";
            btnPresupuesto.Size = new Size(192, 38);
            btnPresupuesto.TabIndex = 6;
            btnPresupuesto.Text = "💰 Presupuesto";
            btnPresupuesto.TextAlign = ContentAlignment.MiddleLeft;
            btnPresupuesto.UseVisualStyleBackColor = false;
            btnPresupuesto.Click += btnPresupuesto_Click;
            // 
            // btnRRHH
            // 
            btnRRHH.BackColor = Color.Transparent;
            btnRRHH.FlatStyle = FlatStyle.Flat;
            btnRRHH.Font = new Font("Segoe UI", 10F);
            btnRRHH.ForeColor = Color.White;
            btnRRHH.Location = new Point(0, 248);
            btnRRHH.Margin = new Padding(3, 2, 3, 2);
            btnRRHH.Name = "btnRRHH";
            btnRRHH.Size = new Size(192, 38);
            btnRRHH.TabIndex = 5;
            btnRRHH.Text = "👥 RRHH";
            btnRRHH.TextAlign = ContentAlignment.MiddleLeft;
            btnRRHH.UseVisualStyleBackColor = false;
            btnRRHH.Click += btnRRHH_Click;
            // 
            // btnInventarioGeneral
            // 
            btnInventarioGeneral.BackColor = Color.Transparent;
            btnInventarioGeneral.FlatStyle = FlatStyle.Flat;
            btnInventarioGeneral.Font = new Font("Segoe UI", 10F);
            btnInventarioGeneral.ForeColor = Color.White;
            btnInventarioGeneral.Location = new Point(0, 202);
            btnInventarioGeneral.Margin = new Padding(3, 2, 3, 2);
            btnInventarioGeneral.Name = "btnInventarioGeneral";
            btnInventarioGeneral.Size = new Size(192, 38);
            btnInventarioGeneral.TabIndex = 4;
            btnInventarioGeneral.Text = "📦 Inventario";
            btnInventarioGeneral.TextAlign = ContentAlignment.MiddleLeft;
            btnInventarioGeneral.UseVisualStyleBackColor = false;
            btnInventarioGeneral.Click += btnInventarioGeneral_Click;
            // 
            // btnProveedores
            // 
            btnProveedores.BackColor = Color.Transparent;
            btnProveedores.FlatStyle = FlatStyle.Flat;
            btnProveedores.Font = new Font("Segoe UI", 10F);
            btnProveedores.ForeColor = Color.White;
            btnProveedores.Location = new Point(0, 158);
            btnProveedores.Margin = new Padding(3, 2, 3, 2);
            btnProveedores.Name = "btnProveedores";
            btnProveedores.Size = new Size(192, 38);
            btnProveedores.TabIndex = 3;
            btnProveedores.Text = "🏢 Proveedores";
            btnProveedores.TextAlign = ContentAlignment.MiddleLeft;
            btnProveedores.UseVisualStyleBackColor = false;
            btnProveedores.Click += btnProveedores_Click;
            // 
            // btnPrecios
            // 
            btnPrecios.BackColor = Color.Transparent;
            btnPrecios.FlatStyle = FlatStyle.Flat;
            btnPrecios.Font = new Font("Segoe UI", 10F);
            btnPrecios.ForeColor = Color.White;
            btnPrecios.Location = new Point(0, 112);
            btnPrecios.Margin = new Padding(3, 2, 3, 2);
            btnPrecios.Name = "btnPrecios";
            btnPrecios.Size = new Size(192, 38);
            btnPrecios.TabIndex = 2;
            btnPrecios.Text = "💰 Precios";
            btnPrecios.TextAlign = ContentAlignment.MiddleLeft;
            btnPrecios.UseVisualStyleBackColor = false;
            btnPrecios.Click += btnPrecios_Click;
            // 
            // btnProductos
            // 
            btnProductos.BackColor = Color.Transparent;
            btnProductos.FlatStyle = FlatStyle.Flat;
            btnProductos.Font = new Font("Segoe UI", 10F);
            btnProductos.ForeColor = Color.White;
            btnProductos.Location = new Point(0, 68);
            btnProductos.Margin = new Padding(3, 2, 3, 2);
            btnProductos.Name = "btnProductos";
            btnProductos.Size = new Size(192, 38);
            btnProductos.TabIndex = 1;
            btnProductos.Text = "📦 Productos";
            btnProductos.TextAlign = ContentAlignment.MiddleLeft;
            btnProductos.UseVisualStyleBackColor = false;
            btnProductos.Click += btnProductos_Click;
            // 
            // btnDashboard
            // 
            btnDashboard.BackColor = Color.Transparent;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 10F);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(0, 22);
            btnDashboard.Margin = new Padding(3, 2, 3, 2);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(192, 38);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "📊 Dashboard";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.UseVisualStyleBackColor = false;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // panelContenido
            // 
            panelContenido.BackColor = Color.White;
            panelContenido.Dock = DockStyle.Fill;
            panelContenido.Location = new Point(192, 0);
            panelContenido.Margin = new Padding(3, 2, 3, 2);
            panelContenido.Name = "panelContenido";
            panelContenido.Size = new Size(683, 646);
            panelContenido.TabIndex = 1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(875, 646);
            Controls.Add(panelContenido);
            Controls.Add(panelLateral);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema de Facturación";
            panelLateral.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}