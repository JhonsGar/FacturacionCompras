using System;
using System.Linq;
using System.Windows.Forms;
using Dapper;
using FacturacionCompras.Data;
using FacturacionCompras.Models;

namespace FacturacionCompras.Forms
{
    public partial class FrmAgregarPrecio : Form
    {
        private int productoId;
        private string productoNombre;

        public FrmAgregarPrecio(int idProducto, string nombreProducto)
        {
            InitializeComponent();
            productoId = idProducto;
            productoNombre = nombreProducto;
            CargarProveedores();
            lblProducto.Text = $"Producto: {productoNombre}";
            this.AcceptButton = btnGuardar;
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

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cmbProveedor.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un proveedor.");
                return;
            }
            if (nudPrecio.Value <= 0)
            {
                MessageBox.Show("El precio debe ser mayor que cero.");
                return;
            }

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

            MessageBox.Show("Precio guardado correctamente.");
            this.DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            Close();
        }

        private void lblProducto_Click(object sender, EventArgs e)
        {

        }
    }
}