namespace FacturacionCompras.Forms
{
    partial class FrmAvanceObra
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dgvAvances;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.ComboBox cmbProyecto;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.NumericUpDown nudPorcentaje;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.TextBox txtObservaciones;
        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnSalir;
        private System.Windows.Forms.Label lblProyecto;
        private System.Windows.Forms.Label lblFecha;
        private System.Windows.Forms.Label lblPorcentaje;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.Label lblObservaciones;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvAvances = new DataGridView();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            cmbProyecto = new ComboBox();
            dtpFecha = new DateTimePicker();
            nudPorcentaje = new NumericUpDown();
            txtDescripcion = new TextBox();
            txtObservaciones = new TextBox();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnEliminar = new Button();
            btnSalir = new Button();
            lblProyecto = new Label();
            lblFecha = new Label();
            lblPorcentaje = new Label();
            lblDescripcion = new Label();
            lblObservaciones = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvAvances).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPorcentaje).BeginInit();
            SuspendLayout();
            // 
            // dgvAvances
            // 
            dgvAvances.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvAvances.BackgroundColor = SystemColors.Control;
            dgvAvances.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAvances.Location = new Point(12, 45);
            dgvAvances.Margin = new Padding(3, 2, 3, 2);
            dgvAvances.Name = "dgvAvances";
            dgvAvances.RowHeadersWidth = 51;
            dgvAvances.Size = new Size(710, 135);
            dgvAvances.TabIndex = 0;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(12, 12);
            txtBuscar.Margin = new Padding(3, 2, 3, 2);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(176, 23);
            txtBuscar.TabIndex = 1;
            txtBuscar.Text = "Buscar avance...";
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = SystemColors.Window;
            btnBuscar.Location = new Point(192, 10);
            btnBuscar.Margin = new Padding(3, 2, 3, 2);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(70, 22);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            // 
            // cmbProyecto
            // 
            cmbProyecto.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProyecto.Location = new Point(105, 200);
            cmbProyecto.Margin = new Padding(3, 2, 3, 2);
            cmbProyecto.Name = "cmbProyecto";
            cmbProyecto.Size = new Size(219, 23);
            cmbProyecto.TabIndex = 3;
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(105, 230);
            dtpFecha.Margin = new Padding(3, 2, 3, 2);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(132, 23);
            dtpFecha.TabIndex = 4;
            // 
            // nudPorcentaje
            // 
            nudPorcentaje.DecimalPlaces = 2;
            nudPorcentaje.Location = new Point(105, 261);
            nudPorcentaje.Margin = new Padding(3, 2, 3, 2);
            nudPorcentaje.Name = "nudPorcentaje";
            nudPorcentaje.Size = new Size(88, 23);
            nudPorcentaje.TabIndex = 5;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(105, 290);
            txtDescripcion.Margin = new Padding(3, 2, 3, 2);
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(350, 23);
            txtDescripcion.TabIndex = 6;
            // 
            // txtObservaciones
            // 
            txtObservaciones.Location = new Point(105, 320);
            txtObservaciones.Margin = new Padding(3, 2, 3, 2);
            txtObservaciones.Name = "txtObservaciones";
            txtObservaciones.Size = new Size(350, 23);
            txtObservaciones.TabIndex = 7;
            // 
            // btnNuevo
            // 
            btnNuevo.BackColor = SystemColors.Window;
            btnNuevo.Location = new Point(542, 199);
            btnNuevo.Margin = new Padding(3, 2, 3, 2);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(79, 22);
            btnNuevo.TabIndex = 8;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = false;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = SystemColors.Window;
            btnGuardar.Location = new Point(542, 229);
            btnGuardar.Margin = new Padding(3, 2, 3, 2);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(79, 22);
            btnGuardar.TabIndex = 9;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = SystemColors.Window;
            btnEliminar.Location = new Point(542, 259);
            btnEliminar.Margin = new Padding(3, 2, 3, 2);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(79, 22);
            btnEliminar.TabIndex = 10;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            // 
            // btnSalir
            // 
            btnSalir.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSalir.BackColor = SystemColors.Control;
            btnSalir.Location = new Point(639, 525);
            btnSalir.Margin = new Padding(3, 2, 3, 2);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(79, 30);
            btnSalir.TabIndex = 11;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            // 
            // lblProyecto
            // 
            lblProyecto.AutoSize = true;
            lblProyecto.Location = new Point(12, 202);
            lblProyecto.Name = "lblProyecto";
            lblProyecto.Size = new Size(57, 15);
            lblProyecto.TabIndex = 16;
            lblProyecto.Text = "Proyecto:";
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Location = new Point(12, 232);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(41, 15);
            lblFecha.TabIndex = 15;
            lblFecha.Text = "Fecha:";
            // 
            // lblPorcentaje
            // 
            lblPorcentaje.AutoSize = true;
            lblPorcentaje.Location = new Point(12, 262);
            lblPorcentaje.Name = "lblPorcentaje";
            lblPorcentaje.Size = new Size(62, 15);
            lblPorcentaje.TabIndex = 14;
            lblPorcentaje.Text = "% Avance:";
            // 
            // lblDescripcion
            // 
            lblDescripcion.AutoSize = true;
            lblDescripcion.Location = new Point(12, 292);
            lblDescripcion.Name = "lblDescripcion";
            lblDescripcion.Size = new Size(72, 15);
            lblDescripcion.TabIndex = 13;
            lblDescripcion.Text = "Descripción:";
            // 
            // lblObservaciones
            // 
            lblObservaciones.AutoSize = true;
            lblObservaciones.Location = new Point(12, 322);
            lblObservaciones.Name = "lblObservaciones";
            lblObservaciones.Size = new Size(87, 15);
            lblObservaciones.TabIndex = 12;
            lblObservaciones.Text = "Observaciones:";
            // 
            // FrmAvanceObra
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(744, 570);
            Controls.Add(btnSalir);
            Controls.Add(btnEliminar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(txtObservaciones);
            Controls.Add(lblObservaciones);
            Controls.Add(txtDescripcion);
            Controls.Add(lblDescripcion);
            Controls.Add(nudPorcentaje);
            Controls.Add(lblPorcentaje);
            Controls.Add(dtpFecha);
            Controls.Add(lblFecha);
            Controls.Add(cmbProyecto);
            Controls.Add(lblProyecto);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(dgvAvances);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmAvanceObra";
            Text = "Avance de Obra";
            ((System.ComponentModel.ISupportInitialize)dgvAvances).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPorcentaje).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}