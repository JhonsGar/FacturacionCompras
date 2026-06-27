using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using Dapper;
using FacturacionCompras.Data;
using FacturacionCompras.Models;

namespace FacturacionCompras.Forms
{
    public partial class FrmListadoFacturas : Form
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Action<int, string>? AbrirPagos { get; set; }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Action? OnSalir { get; set; }

        public FrmListadoFacturas()
        {
            try
            {
                InitializeComponent();
                this.Dock = DockStyle.Fill;
                CargarFacturas();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al inicializar FrmListadoFacturas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarFacturas(string? filtro = null)
        {
            try
            {
                using var conn = Database.GetConnection();
                string query = @"
                    SELECT f.Id, f.NumeroFactura, f.Fecha, f.Total, p.Nombre AS Proveedor, f.Estado 
                    FROM Facturas f
                    LEFT JOIN Proveedores p ON f.ProveedorId = p.Id
                    WHERE (@Filtro IS NULL OR f.NumeroFactura LIKE @Filtro OR p.Nombre LIKE @Filtro)
                    ORDER BY f.Fecha DESC";

                var facturas = conn.Query(query, new { Filtro = string.IsNullOrEmpty(filtro) ? null : $"%{filtro}%" }).ToList();
                dgvFacturas.DataSource = facturas;

                if (dgvFacturas.Columns.Contains("Id"))
                    dgvFacturas.Columns["Id"]!.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar facturas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            CargarFacturas(txtBuscar.Text.Trim());
        }

        private void btnNueva_Click(object sender, EventArgs e)
        {
            using var frm = new FrmFactura();
            if (frm.ShowDialog() == DialogResult.OK)
                CargarFacturas(txtBuscar.Text.Trim());
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvFacturas.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una factura para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id = Convert.ToInt32(dgvFacturas.CurrentRow.Cells["Id"].Value);
            if (MessageBox.Show("¿Eliminar esta factura?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using var conn = Database.GetConnection();
                conn.Execute("DELETE FROM Facturas WHERE Id = @Id", new { Id = id });
                CargarFacturas(txtBuscar.Text.Trim());
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (dgvFacturas.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una factura para editar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id = Convert.ToInt32(dgvFacturas.CurrentRow.Cells["Id"].Value);
            using var conn = Database.GetConnection();
            var factura = conn.QueryFirstOrDefault<Factura>("SELECT * FROM Facturas WHERE Id = @Id", new { Id = id });
            if (factura == null) return;

            using var frm = new FrmFactura(factura);
            if (frm.ShowDialog() == DialogResult.OK)
                CargarFacturas(txtBuscar.Text.Trim());
        }

        private void btnPagos_Click(object sender, EventArgs e)
        {
            if (dgvFacturas.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una factura para ver sus pagos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id = Convert.ToInt32(dgvFacturas.CurrentRow.Cells["Id"].Value);
            string numero = dgvFacturas.CurrentRow.Cells["NumeroFactura"].Value?.ToString() ?? "N/A";

            AbrirPagos?.Invoke(id, numero);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            OnSalir?.Invoke();
        }

        private void txtBuscar_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnBuscar.PerformClick();
                e.Handled = true;
            }
        }

        private void FrmListadoFacturas_Load(object sender, EventArgs e)
        {

        }
    }
}