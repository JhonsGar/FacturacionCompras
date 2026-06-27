using System;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Dapper;
using FacturacionCompras.Data;
using FacturacionCompras.Models;


namespace FacturacionCompras.Forms
{
    public partial class FrmFacturacion : Form
    {
        private static readonly DataTable dataTable = new();
        private readonly DataTable detallesTable = dataTable;
        private decimal totalFactura = 0;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Action? OnSalir { get; set; }

        public FrmFacturacion()
        {
            InitializeComponent();
            ConfigurarControles();
            InicializarDataGridDetalle();
            CargarProveedores();
            CargarProductos();
        }

        private void ConfigurarControles()
        {
            btnAgregarLinea.Click += BtnAgregarLinea_Click!;
            btnGuardarFactura.Click += BtnGuardarFactura_Click!;
            cmbProductoDetalle.SelectedIndexChanged += CmbProductoDetalle_SelectedIndexChanged!;
            btnSalir.Click += BtnSalir_Click!;
        }

        private void InicializarDataGridDetalle()
        {
            detallesTable.Clear();
            if (detallesTable.Columns.Count == 0)
            {
                detallesTable.Columns.Add("ProductoId", typeof(int));
                detallesTable.Columns.Add("ProductoNombre", typeof(string));
                detallesTable.Columns.Add("Cantidad", typeof(decimal));
                detallesTable.Columns.Add("PrecioUnitario", typeof(decimal));
                detallesTable.Columns.Add("Subtotal", typeof(decimal));
            }
            dgvDetalle.DataSource = detallesTable;
            if (dgvDetalle.Columns.Contains("ProductoId"))
                dgvDetalle.Columns["ProductoId"]!.Visible = false;
            dgvDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void CargarProveedores()
        {
            using var conn = Database.GetConnection();
            var proveedores = conn.Query<Proveedor>("SELECT Id, Nombre FROM Proveedores ORDER BY Nombre").ToList();
            cmbProveedor.DataSource = proveedores;
            cmbProveedor.DisplayMember = "Nombre";
            cmbProveedor.ValueMember = "Id";
            if (cmbProveedor.Items.Count > 0)
                cmbProveedor.SelectedIndex = 0;
        }

        private void CargarProductos()
        {
            using var conn = Database.GetConnection();
            var productos = conn.Query<Producto>("SELECT Id, Nombre, UnidadMedida FROM Productos ORDER BY Nombre").ToList();
            cmbProductoDetalle.DataSource = productos;
            cmbProductoDetalle.DisplayMember = "Nombre";
            cmbProductoDetalle.ValueMember = "Id";
            if (cmbProductoDetalle.Items.Count > 0)
                cmbProductoDetalle.SelectedIndex = 0;
        }

        private void CmbProductoDetalle_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbProveedor.SelectedItem == null || cmbProductoDetalle.SelectedItem == null)
                return;

            if (cmbProveedor.SelectedValue == null || cmbProductoDetalle.SelectedValue == null)
                return;

            if (!int.TryParse(cmbProductoDetalle.SelectedValue.ToString(), out int productoId))
                return;

            if (!int.TryParse(cmbProveedor.SelectedValue.ToString(), out int proveedorId))
                return;

            using var conn = Database.GetConnection();
            var precio = conn.QueryFirstOrDefault<decimal?>(
                "SELECT Precio FROM Precios WHERE ProductoId = @ProductoId AND ProveedorId = @ProveedorId",
                new { ProductoId = productoId, ProveedorId = proveedorId });

            txtPrecioUnitario.Text = precio.HasValue ? precio.Value.ToString("0.00") : "0.00";
        }

        private void BtnAgregarLinea_Click(object? sender, EventArgs e)
        {
            if (cmbProductoDetalle.SelectedValue == null) return;
            int prodId = (int)cmbProductoDetalle.SelectedValue;
            string prodNombre = cmbProductoDetalle.Text;
            decimal cantidad = nudCantidad.Value;
            if (!decimal.TryParse(txtPrecioUnitario.Text, out decimal precioUnit))
            {
                MessageBox.Show("Precio unitario inválido.");
                return;
            }
            decimal subtotal = cantidad * precioUnit;
            detallesTable.Rows.Add(prodId, prodNombre, cantidad, precioUnit, subtotal);
            CalcularTotal();
        }

        private void CalcularTotal()
        {
            totalFactura = detallesTable.AsEnumerable().Sum(row => row.Field<decimal>("Subtotal"));
            lblTotal.Text = $"Total: {totalFactura:C2}";
        }

        private void BtnGuardarFactura_Click(object? sender, EventArgs e)
        {
            if (cmbProveedor.SelectedValue == null || string.IsNullOrWhiteSpace(txtNumeroFactura.Text))
            {
                MessageBox.Show("Número de factura y proveedor son obligatorios.");
                return;
            }
            if (detallesTable.Rows.Count == 0)
            {
                MessageBox.Show("Agregue al menos un producto.");
                return;
            }

            using var conn = Database.GetConnection();
            using var trans = conn.BeginTransaction();
            try
            {
                var factura = new Factura
                {
                    NumeroFactura = txtNumeroFactura.Text.Trim(),
                    ProveedorId = (int)cmbProveedor.SelectedValue,
                    Fecha = dtpFecha.Value,
                    Total = totalFactura
                };
                int facturaId = conn.QuerySingle<int>(
                    @"INSERT INTO Facturas (NumeroFactura, ProveedorId, Fecha, Total)
                      VALUES (@NumeroFactura, @ProveedorId, @Fecha, @Total);
                      SELECT last_insert_rowid();", factura, trans);

                foreach (DataRow row in detallesTable.Rows)
                {
                    conn.Execute(@"INSERT INTO DetalleFactura (FacturaId, ProductoId, Cantidad, PrecioUnitario, Subtotal)
                                   VALUES (@FacturaId, @ProductoId, @Cantidad, @PrecioUnitario, @Subtotal)",
                                   new
                                   {
                                       FacturaId = facturaId,
                                       ProductoId = row["ProductoId"],
                                       Cantidad = row["Cantidad"],
                                       PrecioUnitario = row["PrecioUnitario"],
                                       Subtotal = row["Subtotal"]
                                   }, trans);
                }
                trans.Commit();
                MessageBox.Show("Factura guardada correctamente.");
                Close();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        // ========== BOTÓN SALIR MODIFICADO ==========
        private void BtnSalir_Click(object? sender, EventArgs e)
        {
            // Invoca OnSalir si existe, si no cierra el formulario
            if (OnSalir != null)
                OnSalir.Invoke();
            else
                this.Close();
        }
    }
}