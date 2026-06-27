namespace FacturacionCompras.Forms
{
    partial class FrmProductos
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dgvProductos;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.ComboBox cmbFiltroCategoria;
        private System.Windows.Forms.Button btnInventario;
        private System.Windows.Forms.Label lblFiltroCategoria;

        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.TextBox txtUnidad;
        private System.Windows.Forms.ComboBox cmbCategoria;
        private System.Windows.Forms.NumericUpDown nudCantidad;
        private System.Windows.Forms.NumericUpDown nudPrecioCompra;
        private System.Windows.Forms.NumericUpDown nudPrecioVenta;
        private System.Windows.Forms.TextBox txtMarca;
        private System.Windows.Forms.TextBox txtCompania;

        private System.Windows.Forms.Button btnNuevo;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnEliminar;

        private System.Windows.Forms.DataGridView dgvPreciosProducto;
        private System.Windows.Forms.Label lblProductoSeleccionado;
        private System.Windows.Forms.Button btnCompararPrecios;
        private System.Windows.Forms.Button btnAgregarPrecio;
        private System.Windows.Forms.Button btnSalir;

        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.Label lblUnidad;
        private System.Windows.Forms.Label lblCategoria;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.Label lblPrecioCompra;
        private System.Windows.Forms.Label lblPrecioVenta;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.Label lblCompania;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvProductos = new DataGridView();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            cmbFiltroCategoria = new ComboBox();
            btnInventario = new Button();
            lblFiltroCategoria = new Label();
            txtNombre = new TextBox();
            txtUnidad = new TextBox();
            cmbCategoria = new ComboBox();
            nudCantidad = new NumericUpDown();
            nudPrecioCompra = new NumericUpDown();
            nudPrecioVenta = new NumericUpDown();
            txtMarca = new TextBox();
            txtCompania = new TextBox();
            btnNuevo = new Button();
            btnGuardar = new Button();
            btnEliminar = new Button();
            dgvPreciosProducto = new DataGridView();
            lblProductoSeleccionado = new Label();
            btnCompararPrecios = new Button();
            btnAgregarPrecio = new Button();
            btnSalir = new Button();
            lblNombre = new Label();
            lblUnidad = new Label();
            lblCategoria = new Label();
            lblCantidad = new Label();
            lblPrecioCompra = new Label();
            lblPrecioVenta = new Label();
            lblMarca = new Label();
            lblCompania = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecioCompra).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecioVenta).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPreciosProducto).BeginInit();
            SuspendLayout();
            // 
            // dgvProductos
            // 
            dgvProductos.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvProductos.BackgroundColor = SystemColors.Control;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Location = new Point(18, 45);
            dgvProductos.Margin = new Padding(3, 2, 3, 2);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.RowHeadersWidth = 51;
            dgvProductos.Size = new Size(752, 135);
            dgvProductos.TabIndex = 0;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(18, 15);
            txtBuscar.Margin = new Padding(3, 2, 3, 2);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(176, 23);
            txtBuscar.TabIndex = 1;
            txtBuscar.Text = "Buscar...";
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(201, 14);
            btnBuscar.Margin = new Padding(3, 2, 3, 2);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(70, 22);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            // 
            // cmbFiltroCategoria
            // 
            cmbFiltroCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFiltroCategoria.Items.AddRange(new object[] { "Todos", "Material", "Herramienta", "Equipo", "Producto" });
            cmbFiltroCategoria.Location = new Point(359, 14);
            cmbFiltroCategoria.Margin = new Padding(3, 2, 3, 2);
            cmbFiltroCategoria.Name = "cmbFiltroCategoria";
            cmbFiltroCategoria.Size = new Size(132, 23);
            cmbFiltroCategoria.TabIndex = 3;
            // 
            // btnInventario
            // 
            btnInventario.Location = new Point(508, 12);
            btnInventario.Margin = new Padding(3, 2, 3, 2);
            btnInventario.Name = "btnInventario";
            btnInventario.Size = new Size(105, 22);
            btnInventario.TabIndex = 4;
            btnInventario.Text = "Ver Inventario";
            btnInventario.UseVisualStyleBackColor = true;
            // 
            // lblFiltroCategoria
            // 
            lblFiltroCategoria.AutoSize = true;
            lblFiltroCategoria.Location = new Point(289, 17);
            lblFiltroCategoria.Name = "lblFiltroCategoria";
            lblFiltroCategoria.Size = new Size(61, 15);
            lblFiltroCategoria.TabIndex = 36;
            lblFiltroCategoria.Text = "Categoría:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(88, 200);
            txtNombre.Margin = new Padding(3, 2, 3, 2);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(176, 23);
            txtNombre.TabIndex = 34;
            // 
            // txtUnidad
            // 
            txtUnidad.Location = new Point(122, 230);
            txtUnidad.Margin = new Padding(3, 2, 3, 2);
            txtUnidad.Name = "txtUnidad";
            txtUnidad.Size = new Size(140, 23);
            txtUnidad.TabIndex = 32;
            // 
            // cmbCategoria
            // 
            cmbCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoria.Items.AddRange(new object[] { "Material", "Herramienta", "Equipo", "Producto" });
            cmbCategoria.Location = new Point(88, 260);
            cmbCategoria.Margin = new Padding(3, 2, 3, 2);
            cmbCategoria.Name = "cmbCategoria";
            cmbCategoria.Size = new Size(176, 23);
            cmbCategoria.TabIndex = 30;
            // 
            // nudCantidad
            // 
            nudCantidad.Location = new Point(122, 291);
            nudCantidad.Margin = new Padding(3, 2, 3, 2);
            nudCantidad.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            nudCantidad.Name = "nudCantidad";
            nudCantidad.Size = new Size(105, 23);
            nudCantidad.TabIndex = 28;
            // 
            // nudPrecioCompra
            // 
            nudPrecioCompra.DecimalPlaces = 2;
            nudPrecioCompra.Location = new Point(122, 321);
            nudPrecioCompra.Margin = new Padding(3, 2, 3, 2);
            nudPrecioCompra.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            nudPrecioCompra.Name = "nudPrecioCompra";
            nudPrecioCompra.Size = new Size(105, 23);
            nudPrecioCompra.TabIndex = 26;
            // 
            // nudPrecioVenta
            // 
            nudPrecioVenta.DecimalPlaces = 2;
            nudPrecioVenta.Location = new Point(122, 351);
            nudPrecioVenta.Margin = new Padding(3, 2, 3, 2);
            nudPrecioVenta.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            nudPrecioVenta.Name = "nudPrecioVenta";
            nudPrecioVenta.Size = new Size(105, 23);
            nudPrecioVenta.TabIndex = 24;
            // 
            // txtMarca
            // 
            txtMarca.Location = new Point(341, 200);
            txtMarca.Margin = new Padding(3, 2, 3, 2);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new Size(176, 23);
            txtMarca.TabIndex = 22;
            // 
            // txtCompania
            // 
            txtCompania.Location = new Point(359, 230);
            txtCompania.Margin = new Padding(3, 2, 3, 2);
            txtCompania.Name = "txtCompania";
            txtCompania.Size = new Size(158, 23);
            txtCompania.TabIndex = 20;
            // 
            // btnNuevo
            // 
            btnNuevo.Location = new Point(542, 199);
            btnNuevo.Margin = new Padding(3, 2, 3, 2);
            btnNuevo.Name = "btnNuevo";
            btnNuevo.Size = new Size(79, 22);
            btnNuevo.TabIndex = 19;
            btnNuevo.Text = "Nuevo";
            btnNuevo.UseVisualStyleBackColor = true;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(542, 229);
            btnGuardar.Margin = new Padding(3, 2, 3, 2);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(79, 22);
            btnGuardar.TabIndex = 18;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(542, 259);
            btnEliminar.Margin = new Padding(3, 2, 3, 2);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(79, 22);
            btnEliminar.TabIndex = 17;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // dgvPreciosProducto
            // 
            dgvPreciosProducto.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvPreciosProducto.BackgroundColor = SystemColors.Control;
            dgvPreciosProducto.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPreciosProducto.Location = new Point(18, 405);
            dgvPreciosProducto.Margin = new Padding(3, 2, 3, 2);
            dgvPreciosProducto.Name = "dgvPreciosProducto";
            dgvPreciosProducto.RowHeadersWidth = 51;
            dgvPreciosProducto.Size = new Size(752, 120);
            dgvPreciosProducto.TabIndex = 15;
            // 
            // lblProductoSeleccionado
            // 
            lblProductoSeleccionado.AutoSize = true;
            lblProductoSeleccionado.Location = new Point(18, 382);
            lblProductoSeleccionado.Name = "lblProductoSeleccionado";
            lblProductoSeleccionado.Size = new Size(218, 15);
            lblProductoSeleccionado.TabIndex = 16;
            lblProductoSeleccionado.Text = "Seleccione un producto para ver precios";
            // 
            // btnCompararPrecios
            // 
            btnCompararPrecios.Location = new Point(665, 379);
            btnCompararPrecios.Margin = new Padding(3, 2, 3, 2);
            btnCompararPrecios.Name = "btnCompararPrecios";
            btnCompararPrecios.Size = new Size(105, 22);
            btnCompararPrecios.TabIndex = 1;
            btnCompararPrecios.Text = "Comparar precios";
            btnCompararPrecios.UseVisualStyleBackColor = true;
            // 
            // btnAgregarPrecio
            // 
            btnAgregarPrecio.Location = new Point(542, 379);
            btnAgregarPrecio.Margin = new Padding(3, 2, 3, 2);
            btnAgregarPrecio.Name = "btnAgregarPrecio";
            btnAgregarPrecio.Size = new Size(114, 22);
            btnAgregarPrecio.TabIndex = 2;
            btnAgregarPrecio.Text = "Agregar Precio";
            btnAgregarPrecio.UseVisualStyleBackColor = true;
            // 
            // btnSalir
            // 
            btnSalir.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSalir.Location = new Point(682, 540);
            btnSalir.Margin = new Padding(3, 2, 3, 2);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(88, 30);
            btnSalir.TabIndex = 0;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(18, 202);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(54, 15);
            lblNombre.TabIndex = 35;
            lblNombre.Text = "Nombre:";
            // 
            // lblUnidad
            // 
            lblUnidad.AutoSize = true;
            lblUnidad.Location = new Point(18, 232);
            lblUnidad.Name = "lblUnidad";
            lblUnidad.Size = new Size(91, 15);
            lblUnidad.TabIndex = 33;
            lblUnidad.Text = "Unidad medida:";
            // 
            // lblCategoria
            // 
            lblCategoria.AutoSize = true;
            lblCategoria.Location = new Point(18, 262);
            lblCategoria.Name = "lblCategoria";
            lblCategoria.Size = new Size(61, 15);
            lblCategoria.TabIndex = 31;
            lblCategoria.Text = "Categoría:";
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.Location = new Point(18, 292);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(98, 15);
            lblCantidad.TabIndex = 29;
            lblCantidad.Text = "Cantidad (Stock):";
            // 
            // lblPrecioCompra
            // 
            lblPrecioCompra.AutoSize = true;
            lblPrecioCompra.Location = new Point(18, 322);
            lblPrecioCompra.Name = "lblPrecioCompra";
            lblPrecioCompra.Size = new Size(89, 15);
            lblPrecioCompra.TabIndex = 27;
            lblPrecioCompra.Text = "Precio Compra:";
            // 
            // lblPrecioVenta
            // 
            lblPrecioVenta.AutoSize = true;
            lblPrecioVenta.Location = new Point(18, 352);
            lblPrecioVenta.Name = "lblPrecioVenta";
            lblPrecioVenta.Size = new Size(75, 15);
            lblPrecioVenta.TabIndex = 25;
            lblPrecioVenta.Text = "Precio Venta:";
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Location = new Point(280, 202);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new Size(43, 15);
            lblMarca.TabIndex = 23;
            lblMarca.Text = "Marca:";
            // 
            // lblCompania
            // 
            lblCompania.AutoSize = true;
            lblCompania.Location = new Point(280, 232);
            lblCompania.Name = "lblCompania";
            lblCompania.Size = new Size(65, 15);
            lblCompania.TabIndex = 21;
            lblCompania.Text = "Compañía:";
            // 
            // FrmProductos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(805, 585);
            Controls.Add(btnSalir);
            Controls.Add(btnCompararPrecios);
            Controls.Add(btnAgregarPrecio);
            Controls.Add(dgvPreciosProducto);
            Controls.Add(lblProductoSeleccionado);
            Controls.Add(btnEliminar);
            Controls.Add(btnGuardar);
            Controls.Add(btnNuevo);
            Controls.Add(txtCompania);
            Controls.Add(lblCompania);
            Controls.Add(txtMarca);
            Controls.Add(lblMarca);
            Controls.Add(nudPrecioVenta);
            Controls.Add(lblPrecioVenta);
            Controls.Add(nudPrecioCompra);
            Controls.Add(lblPrecioCompra);
            Controls.Add(nudCantidad);
            Controls.Add(lblCantidad);
            Controls.Add(cmbCategoria);
            Controls.Add(lblCategoria);
            Controls.Add(txtUnidad);
            Controls.Add(lblUnidad);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(btnInventario);
            Controls.Add(cmbFiltroCategoria);
            Controls.Add(lblFiltroCategoria);
            Controls.Add(btnBuscar);
            Controls.Add(txtBuscar);
            Controls.Add(dgvProductos);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmProductos";
            Text = "Mantenimiento de Productos";
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudCantidad).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecioCompra).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrecioVenta).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPreciosProducto).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}