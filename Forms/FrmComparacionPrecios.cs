using System;
using System.Linq;
using System.Windows.Forms;
using Dapper;
using FacturacionCompras.Data;
using FacturacionCompras.Models;

namespace FacturacionCompras.Forms
{
    public partial class FrmComparacionPrecios : Form
    {
        public FrmComparacionPrecios()
        {
            InitializeComponent();
            ConfigurarControles();
            CargarProductos();
        }

        public FrmComparacionPrecios(int productoId, string productoNombre = "")
        {
            InitializeComponent();
            ConfigurarControles();
            CargarProductos();
            if (productoId > 0)
            {
                cmbProducto.SelectedValue = productoId;
                if (!string.IsNullOrEmpty(productoNombre))
                    this.Text = $"Comparación de precios: {productoNombre}";
                BtnComparar_Click(null, null);
            }
        }

        private void ConfigurarControles()
        {
            btnComparar.Click += BtnComparar_Click;
            btnSalir.Click += BtnSalir_Click;
        }

        private void CargarProductos()
        {
            using var conn = Database.GetConnection();
            var productos = conn.Query<Producto>("SELECT Id, Nombre FROM Productos ORDER BY Nombre").ToList();
            cmbProducto.DataSource = productos;
            cmbProducto.DisplayMember = "Nombre";
            cmbProducto.ValueMember = "Id";
        }

        private void BtnComparar_Click(object? sender, EventArgs? e)
        {
            if (cmbProducto.SelectedValue == null) return;
            int productoId = (int)cmbProducto.SelectedValue;

            using var conn = Database.GetConnection();
            string sql = @"
                SELECT prov.Nombre AS Proveedor, prov.Tipo, pr.Precio
                FROM Precios pr
                INNER JOIN Proveedores prov ON pr.ProveedorId = prov.Id
                WHERE pr.ProductoId = @ProductoId
                ORDER BY pr.Precio ASC";
            var resultados = conn.Query(sql, new { ProductoId = productoId }).ToList();
            dgvResultados.DataSource = resultados;

            if (resultados.Count == 0)
                MessageBox.Show("No hay precios registrados para este producto.");
        }

        private void BtnSalir_Click(object? sender, EventArgs e) => this.Close();
    }
}
