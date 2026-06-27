using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using Dapper;
using FacturacionCompras.Data;
using FacturacionCompras.Models;

namespace FacturacionCompras.Forms
{
    public partial class FrmFactura : Form
    {
        private readonly Factura _factura;
        private readonly List<DetalleFactura> _detalles = [];
        private readonly BindingSource _bsDetalles = new();
        private List<Proveedor> _proveedores = [];
        private List<Producto> _productos = [];

        public FrmFactura(Factura? factura = null)
        {
            InitializeComponent();
            _factura = factura ?? new Factura { Fecha = DateTime.Now, Estado = "Pendiente" };
            CargarProveedores();
            CargarProductos();
            ConfigurarDataGridView();

            if (factura != null)
                CargarDatosFactura();
            else
            {
                GenerarNumeroFactura();
                dtpFecha.Value = DateTime.Now;
                cmbEstado.SelectedItem = "Pendiente";
            }

            ActualizarTotal();
        }

        private void GenerarNumeroFactura()
        {
            using var conn = Database.GetConnection();
            int count = conn.ExecuteScalar<int>("SELECT COUNT(*) FROM Facturas");
            txtNumeroFactura.Text = $"F-{count + 1:D6}";
        }

        private void CargarProveedores()
        {
            using var conn = Database.GetConnection();
            _proveedores = conn.Query<Proveedor>("SELECT Id, Nombre FROM Proveedores ORDER BY Nombre").ToList();
            cmbProveedor.DataSource = _proveedores;
            cmbProveedor.DisplayMember = "Nombre";
            cmbProveedor.ValueMember = "Id";
            if (_proveedores.Count > 0)
                cmbProveedor.SelectedIndex = -1;
        }

        private void CargarProductos()
        {
            using var conn = Database.GetConnection();
            // ✅ Cambio: seleccionar PrecioCompra en lugar de Precio
            _productos = conn.Query<Producto>("SELECT Id, Nombre, PrecioCompra FROM Productos ORDER BY Nombre").ToList();
            cmbProducto.DataSource = _productos;
            cmbProducto.DisplayMember = "Nombre";
            cmbProducto.ValueMember = "Id";
            if (_productos.Count > 0)
                cmbProducto.SelectedIndex = -1;
        }

        private void ConfigurarDataGridView()
        {
            dgvDetalles.AutoGenerateColumns = false;
            dgvDetalles.Columns.Clear();
            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "ProductoId",
                HeaderText = "ProductoId",
                Visible = false
            });
            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "NombreProducto",
                HeaderText = "Producto",
                Width = 150
            });
            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Cantidad",
                HeaderText = "Cantidad",
                Width = 80
            });
            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "PrecioUnitario",
                HeaderText = "Precio",
                Width = 80
            });
            dgvDetalles.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Subtotal",
                HeaderText = "Subtotal",
                Width = 80
            });

            _bsDetalles.DataSource = _detalles;
            dgvDetalles.DataSource = _bsDetalles;
        }

        private void CargarDatosFactura()
        {
            txtNumeroFactura.Text = _factura.NumeroFactura;
            dtpFecha.Value = _factura.Fecha;
            cmbEstado.SelectedItem = _factura.Estado;
            if (_factura.ProveedorId.HasValue)
                cmbProveedor.SelectedValue = _factura.ProveedorId.Value;

            using var conn = Database.GetConnection();
            var detalles = conn.Query<DetalleFactura>("SELECT * FROM DetalleFactura WHERE FacturaId = @Id",
                new { Id = _factura.Id }).ToList();

            foreach (var det in detalles)
            {
                var producto = _productos.FirstOrDefault(p => p.Id == det.ProductoId);
                det.NombreProducto = producto?.Nombre ?? "Producto no encontrado";
                _detalles.Add(det);
            }
            _bsDetalles.ResetBindings(false);
            ActualizarTotal();
        }

        private void BtnAgregarProducto_Click(object sender, EventArgs e)
        {
            if (cmbProducto.SelectedItem == null)
            {
                MessageBox.Show("Seleccione un producto.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (nudCantidad.Value <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor a cero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var producto = (Producto)cmbProducto.SelectedItem;
            // ✅ Cambio: usar PrecioCompra en lugar de Precio
            decimal precio = nudPrecio.Value > 0 ? nudPrecio.Value : producto.PrecioCompra;

            var detalle = new DetalleFactura
            {
                ProductoId = producto.Id,
                NombreProducto = producto.Nombre,
                Cantidad = nudCantidad.Value,
                PrecioUnitario = precio
            };
            _detalles.Add(detalle);
            _bsDetalles.ResetBindings(false);
            ActualizarTotal();

            cmbProducto.SelectedIndex = -1;
            nudCantidad.Value = 1;
            nudPrecio.Value = 0;
        }

        private void BtnEliminarProducto_Click(object sender, EventArgs e)
        {
            if (dgvDetalles.CurrentRow == null) return;
            int index = dgvDetalles.CurrentRow.Index;
            _detalles.RemoveAt(index);
            _bsDetalles.ResetBindings(false);
            ActualizarTotal();
        }

        private void ActualizarTotal()
        {
            decimal total = _detalles.Sum(d => d.Cantidad * d.PrecioUnitario);
            lblTotal.Text = total.ToString("C2");
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            // Validar proveedor
            if (cmbProveedor.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un proveedor.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validar que haya productos
            if (_detalles.Count == 0)
            {
                MessageBox.Show("Agregue al menos un producto a la factura.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Asignar datos de la factura
            _factura.NumeroFactura = txtNumeroFactura.Text.Trim();
            _factura.Fecha = dtpFecha.Value;
            _factura.ProveedorId = (int)cmbProveedor.SelectedValue;
            _factura.Estado = cmbEstado.SelectedItem?.ToString() ?? "Pendiente";
            _factura.Total = _detalles.Sum(d => d.Cantidad * d.PrecioUnitario);

            using var conn = Database.GetConnection();
            using var trans = conn.BeginTransaction();

            try
            {
                if (_factura.Id == 0)
                {
                    var sqlFactura = @"INSERT INTO Facturas (NumeroFactura, Fecha, Total, ProveedorId, Estado)
                                       VALUES (@NumeroFactura, @Fecha, @Total, @ProveedorId, @Estado);
                                       SELECT last_insert_rowid();";
                    _factura.Id = conn.ExecuteScalar<int>(sqlFactura, _factura, trans);
                }
                else
                {
                    var sqlFactura = @"UPDATE Facturas SET NumeroFactura = @NumeroFactura, Fecha = @Fecha,
                                       Total = @Total, ProveedorId = @ProveedorId, Estado = @Estado
                                       WHERE Id = @Id";
                    conn.Execute(sqlFactura, _factura, trans);
                    conn.Execute("DELETE FROM DetalleFactura WHERE FacturaId = @Id", new { Id = _factura.Id }, trans);
                }

                foreach (var det in _detalles)
                {
                    det.FacturaId = _factura.Id;
                    conn.Execute(@"INSERT INTO DetalleFactura (FacturaId, ProductoId, Cantidad, PrecioUnitario, Subtotal)
                                   VALUES (@FacturaId, @ProductoId, @Cantidad, @PrecioUnitario, @Subtotal)", det, trans);
                }

                trans.Commit();
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                trans.Rollback();
                MessageBox.Show($"Error al guardar: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void CmbProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProducto.SelectedItem is Producto prod)
                // ✅ Cambio: usar PrecioCompra en lugar de Precio
                nudPrecio.Value = prod.PrecioCompra;
        }
    }
}