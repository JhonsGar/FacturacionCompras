using System;
using System.Collections.Generic;
using System.ComponentModel; // ← Agregado para los atributos
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Dapper;
using FacturacionCompras.Data;
using FacturacionCompras.Models;

namespace FacturacionCompras.Forms
{
    public partial class FrmPrecios : Form
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Action? OnSalir { get; set; }

        public FrmPrecios()
        {
            InitializeComponent();
            ConfigurarControles();
            CargarCombos();
            CargarListaPrecios();

            dgvPrecios.CellFormatting += DgvPrecios_CellFormatting!;
            this.AcceptButton = btnSalir;
        }

        private void ConfigurarControles()
        {
            btnGuardarPrecio.Click += BtnGuardarPrecio_Click!;
            btnSalir.Click += BtnSalir_Click!;
        }

        private void CargarCombos()
        {
            using var conn = Database.GetConnection();
            var productos = conn.Query<Producto>("SELECT Id, Nombre FROM Productos ORDER BY Nombre").ToList();
            cmbProducto.DataSource = productos;
            cmbProducto.DisplayMember = "Nombre";
            cmbProducto.ValueMember = "Id";

            var proveedores = conn.Query<Proveedor>("SELECT Id, Nombre FROM Proveedores ORDER BY Nombre").ToList();
            cmbProveedor.DataSource = proveedores;
            cmbProveedor.DisplayMember = "Nombre";
            cmbProveedor.ValueMember = "Id";
        }

        private void CargarListaPrecios()
        {
            using var conn = Database.GetConnection();
            string sql = @"
                SELECT p.Id, p.ProductoId, p.ProveedorId, p.Precio as PrecioUnitario, p.FechaActualizacion,
                       pr.Nombre AS ProductoNombre, prov.Nombre AS ProveedorNombre
                FROM Precios p
                INNER JOIN Productos pr ON p.ProductoId = pr.Id
                INNER JOIN Proveedores prov ON p.ProveedorId = prov.Id
                ORDER BY pr.Nombre, prov.Nombre";
            var precios = conn.Query<Precio>(sql).ToList();
            dgvPrecios.DataSource = precios;
            dgvPrecios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void DgvPrecios_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvPrecios.Rows.Count) return;
            if (dgvPrecios.Rows.Count == 0) return;

            var row = dgvPrecios.Rows[e.RowIndex];
            if (row.Cells["ProductoId"].Value == null) return;
            int productoId = Convert.ToInt32(row.Cells["ProductoId"].Value);

            List<decimal> preciosProducto = new List<decimal>();
            foreach (DataGridViewRow r in dgvPrecios.Rows)
            {
                if (r.Cells["ProductoId"].Value != null && Convert.ToInt32(r.Cells["ProductoId"].Value) == productoId)
                {
                    if (r.Cells["PrecioUnitario"].Value != null)
                    {
                        try { preciosProducto.Add(Convert.ToDecimal(r.Cells["PrecioUnitario"].Value)); }
                        catch { }
                    }
                }
            }
            if (preciosProducto.Count == 0) return;

            decimal min = preciosProducto.Min();
            decimal max = preciosProducto.Max();
            decimal actual = Convert.ToDecimal(row.Cells["PrecioUnitario"].Value);

            if (actual == min)
            {
                row.DefaultCellStyle.BackColor = Color.LightGreen;
                row.DefaultCellStyle.ForeColor = Color.DarkGreen;
            }
            else if (actual == max && min != max)
            {
                row.DefaultCellStyle.BackColor = Color.LightCoral;
                row.DefaultCellStyle.ForeColor = Color.DarkRed;
            }
            else
            {
                row.DefaultCellStyle.BackColor = Color.LightYellow;
                row.DefaultCellStyle.ForeColor = Color.DarkGoldenrod;
            }
        }

        private void BtnGuardarPrecio_Click(object? sender, EventArgs e)
        {
            if (cmbProducto.SelectedValue == null || cmbProveedor.SelectedValue == null)
            {
                MessageBox.Show("Seleccione producto y proveedor.");
                return;
            }

            int productoId = (int)cmbProducto.SelectedValue;
            int proveedorId = (int)cmbProveedor.SelectedValue;
            decimal precio = nudPrecio.Value;

            using var conn = Database.GetConnection();
            string sql = @"INSERT INTO Precios (ProductoId, ProveedorId, Precio, FechaActualizacion)
                           VALUES (@ProductoId, @ProveedorId, @Precio, @Fecha)
                           ON CONFLICT(ProductoId, ProveedorId) DO UPDATE SET
                           Precio = excluded.Precio, FechaActualizacion = excluded.FechaActualizacion";
            conn.Execute(sql, new
            {
                ProductoId = productoId,
                ProveedorId = proveedorId,
                Precio = precio,
                Fecha = DateTime.Now
            });
            CargarListaPrecios();
            MessageBox.Show("Precio guardado/actualizado correctamente.");
        }

        private void BtnSalir_Click(object? sender, EventArgs e)
        {
            OnSalir?.Invoke();
        }
    }
}