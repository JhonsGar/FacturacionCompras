namespace FacturacionCompras.Forms
{
    partial class FrmPagos
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPrincipal;
        private System.Windows.Forms.Label lblFactura;
        private System.Windows.Forms.DataGridView dgvPagos;
        private System.Windows.Forms.Label lblTotalPagado;
        private System.Windows.Forms.Label lblSaldoPendiente;
        private System.Windows.Forms.Panel panelDerecho;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label lblMonto;
        private System.Windows.Forms.NumericUpDown nudMonto;
        private System.Windows.Forms.Label lblMetodo;
        private System.Windows.Forms.ComboBox cmbMetodoPago;
        private System.Windows.Forms.Label lblReferencia;
        private System.Windows.Forms.TextBox txtReferencia;
        private System.Windows.Forms.Label lblObservaciones;
        private System.Windows.Forms.TextBox txtObservaciones;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.FlowLayoutPanel flowBotones;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tableLayoutPrincipal = new TableLayoutPanel();
            lblFactura = new Label();
            dgvPagos = new DataGridView();
            lblTotalPagado = new Label();
            lblSaldoPendiente = new Label();
            panelDerecho = new Panel();
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            lblMonto = new Label();
            nudMonto = new NumericUpDown();
            lblMetodo = new Label();
            cmbMetodoPago = new ComboBox();
            lblReferencia = new Label();
            txtReferencia = new TextBox();
            lblObservaciones = new Label();
            txtObservaciones = new TextBox();
            flowBotones = new FlowLayoutPanel();
            btnAgregar = new Button();
            btnEliminar = new Button();
            btnSalir = new Button();
            tableLayoutPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPagos).BeginInit();
            panelDerecho.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMonto).BeginInit();
            flowBotones.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPrincipal
            // 
            tableLayoutPrincipal.ColumnCount = 2;
            tableLayoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tableLayoutPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tableLayoutPrincipal.Controls.Add(lblFactura, 0, 0);
            tableLayoutPrincipal.Controls.Add(dgvPagos, 0, 1);
            tableLayoutPrincipal.Controls.Add(lblTotalPagado, 0, 2);
            tableLayoutPrincipal.Controls.Add(lblSaldoPendiente, 0, 3);
            tableLayoutPrincipal.Controls.Add(panelDerecho, 1, 0);
            tableLayoutPrincipal.Dock = DockStyle.Fill;
            tableLayoutPrincipal.Location = new Point(0, 0);
            tableLayoutPrincipal.Name = "tableLayoutPrincipal";
            tableLayoutPrincipal.RowCount = 4;
            tableLayoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tableLayoutPrincipal.Size = new Size(800, 450);
            tableLayoutPrincipal.TabIndex = 0;
            // 
            // lblFactura
            // 
            lblFactura.AutoSize = true;
            lblFactura.Dock = DockStyle.Fill;
            lblFactura.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFactura.Location = new Point(3, 0);
            lblFactura.Name = "lblFactura";
            lblFactura.Size = new Size(514, 35);
            lblFactura.TabIndex = 0;
            lblFactura.Text = "Factura: xxx";
            lblFactura.TextAlign = ContentAlignment.MiddleLeft;
            lblFactura.Click += lblFactura_Click;
            // 
            // dgvPagos
            // 
            dgvPagos.BackgroundColor = SystemColors.Control;
            dgvPagos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPagos.Dock = DockStyle.Fill;
            dgvPagos.Location = new Point(3, 38);
            dgvPagos.Name = "dgvPagos";
            dgvPagos.ReadOnly = true;
            dgvPagos.RowHeadersVisible = false;
            dgvPagos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPagos.Size = new Size(514, 349);
            dgvPagos.TabIndex = 1;
            // 
            // lblTotalPagado
            // 
            lblTotalPagado.AutoSize = true;
            lblTotalPagado.Dock = DockStyle.Fill;
            lblTotalPagado.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalPagado.Location = new Point(3, 390);
            lblTotalPagado.Name = "lblTotalPagado";
            lblTotalPagado.Size = new Size(514, 30);
            lblTotalPagado.TabIndex = 2;
            lblTotalPagado.Text = "Total Pagado: 0.00";
            lblTotalPagado.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblSaldoPendiente
            // 
            lblSaldoPendiente.AutoSize = true;
            lblSaldoPendiente.Dock = DockStyle.Fill;
            lblSaldoPendiente.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSaldoPendiente.ForeColor = SystemColors.ActiveCaptionText;
            lblSaldoPendiente.Location = new Point(3, 420);
            lblSaldoPendiente.Name = "lblSaldoPendiente";
            lblSaldoPendiente.Size = new Size(514, 30);
            lblSaldoPendiente.TabIndex = 3;
            lblSaldoPendiente.Text = "Saldo Pendiente: 0.00";
            lblSaldoPendiente.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelDerecho
            // 
            panelDerecho.Controls.Add(lblFecha);
            panelDerecho.Controls.Add(dtpFecha);
            panelDerecho.Controls.Add(lblMonto);
            panelDerecho.Controls.Add(nudMonto);
            panelDerecho.Controls.Add(lblMetodo);
            panelDerecho.Controls.Add(cmbMetodoPago);
            panelDerecho.Controls.Add(lblReferencia);
            panelDerecho.Controls.Add(txtReferencia);
            panelDerecho.Controls.Add(lblObservaciones);
            panelDerecho.Controls.Add(txtObservaciones);
            panelDerecho.Controls.Add(flowBotones);
            panelDerecho.Dock = DockStyle.Fill;
            panelDerecho.Location = new Point(523, 3);
            panelDerecho.Name = "panelDerecho";
            tableLayoutPrincipal.SetRowSpan(panelDerecho, 4);
            panelDerecho.Size = new Size(274, 444);
            panelDerecho.TabIndex = 4;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(3, 8);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(41, 15);
            lblFecha.TabIndex = 0;
            lblFecha.Text = "Fecha:";
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(6, 26);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(200, 23);
            dtpFecha.TabIndex = 1;
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Location = new Point(3, 62);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(46, 15);
            lblMonto.TabIndex = 2;
            lblMonto.Text = "Monto:";
            // 
            // nudMonto
            // 
            nudMonto.DecimalPlaces = 2;
            nudMonto.Location = new Point(6, 80);
            nudMonto.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudMonto.Name = "nudMonto";
            nudMonto.Size = new Size(200, 23);
            nudMonto.TabIndex = 3;
            // 
            // lblMetodo
            // 
            lblMetodo.AutoSize = true;
            lblMetodo.Location = new Point(3, 116);
            lblMetodo.Name = "lblMetodo";
            lblMetodo.Size = new Size(52, 15);
            lblMetodo.TabIndex = 4;
            lblMetodo.Text = "Método:";
            // 
            // cmbMetodoPago
            // 
            cmbMetodoPago.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMetodoPago.Items.AddRange(new object[] { "Efectivo", "Transferencia", "Cheque", "Tarjeta", "Otro" });
            cmbMetodoPago.Location = new Point(6, 134);
            cmbMetodoPago.Name = "cmbMetodoPago";
            cmbMetodoPago.Size = new Size(200, 23);
            cmbMetodoPago.TabIndex = 5;
            // 
            // lblReferencia
            // 
            lblReferencia.AutoSize = true;
            lblReferencia.Location = new Point(3, 170);
            lblReferencia.Name = "lblReferencia";
            lblReferencia.Size = new Size(65, 15);
            lblReferencia.TabIndex = 6;
            lblReferencia.Text = "Referencia:";
            // 
            // txtReferencia
            // 
            txtReferencia.Location = new Point(6, 188);
            txtReferencia.Name = "txtReferencia";
            txtReferencia.Size = new Size(200, 23);
            txtReferencia.TabIndex = 7;
            // 
            // lblObservaciones
            // 
            lblObservaciones.AutoSize = true;
            lblObservaciones.Location = new Point(3, 224);
            lblObservaciones.Name = "lblObservaciones";
            lblObservaciones.Size = new Size(31, 15);
            lblObservaciones.TabIndex = 8;
            lblObservaciones.Text = "Obs:";
            // 
            // txtObservaciones
            // 
            txtObservaciones.Location = new Point(6, 242);
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(200, 23);
            txtObservaciones.TabIndex = 9;
            // 
            // flowBotones
            // 
            flowBotones.Controls.Add(btnAgregar);
            flowBotones.Controls.Add(btnEliminar);
            flowBotones.Controls.Add(btnSalir);
            flowBotones.FlowDirection = FlowDirection.TopDown;
            flowBotones.Location = new Point(6, 280);
            flowBotones.Name = "flowBotones";
            flowBotones.Size = new Size(200, 120);
            flowBotones.TabIndex = 10;
            // 
            // btnAgregar
            // 
            btnAgregar.ForeColor = SystemColors.MenuText;
            btnAgregar.Location = new Point(3, 3);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(190, 30);
            btnAgregar.TabIndex = 0;
            btnAgregar.Text = "➕ Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += BtnAgregar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.ForeColor = SystemColors.MenuText;
            btnEliminar.Location = new Point(3, 39);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(190, 30);
            btnEliminar.TabIndex = 1;
            btnEliminar.Text = "🗑️ Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += BtnEliminar_Click;
            // 
            // btnSalir
            // 
            btnSalir.ForeColor = SystemColors.MenuText;
            btnSalir.Location = new Point(3, 75);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(190, 30);
            btnSalir.TabIndex = 2;
            btnSalir.Text = "🚪 Salir";
            btnSalir.UseVisualStyleBackColor = true;
            btnSalir.Click += BtnSalir_Click;
            // 
            // FrmPagos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(800, 450);
            Controls.Add(tableLayoutPrincipal);
            Name = "FrmPagos";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Registro de Pagos";
            tableLayoutPrincipal.ResumeLayout(false);
            tableLayoutPrincipal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPagos).EndInit();
            panelDerecho.ResumeLayout(false);
            panelDerecho.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMonto).EndInit();
            flowBotones.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}