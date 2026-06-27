using System;
using System.ComponentModel;      // ← Necesario para Browsable y DesignerSerializationVisibility
using System.Linq;
using System.Windows.Forms;
using Dapper;
using FacturacionCompras.Data;
using FacturacionCompras.Models;

namespace FacturacionCompras.Forms
{
    public partial class FrmPagos : Form
    {
        private int? facturaId = null;
        private string numeroFactura = "";

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Action? OnSalir { get; set; }

        // Constructor sin parámetros: muestra todos los pagos
        public FrmPagos()
        {
            InitializeComponent();
            CargarTodosLosPagos();
            cmbMetodoPago.SelectedIndex = 0;
        }

        // Constructor con factura específica
        public FrmPagos(int facturaId, string numeroFactura) : this()
        {
            this.facturaId = facturaId;
            this.numeroFactura = numeroFactura;
            lblFactura.Text = $"Factura: {numeroFactura}";
            CargarPagos();
        }

        private void CargarTodosLosPagos()
        {
            using var conn = Database.GetConnection();
            var pagos = conn.Query<Pago>(@"
                SELECT p.*, f.NumeroFactura 
                FROM Pagos p 
                INNER JOIN Facturas f ON p.FacturaId = f.Id 
                ORDER BY p.Fecha DESC").ToList();

            dgvPagos.DataSource = pagos;
            lblFactura.Text = "Todos los Pagos";
            decimal total = pagos.Sum(p => p.Monto);
            lblTotalPagado.Text = $"Total Pagado: {total:C2}";
            lblSaldoPendiente.Text = "Saldo Pendiente: (no aplica)";

            if (dgvPagos.Columns.Contains("Id"))
                dgvPagos.Columns["Id"]!.Visible = false;
            if (dgvPagos.Columns.Contains("FacturaId"))
                dgvPagos.Columns["FacturaId"]!.Visible = false;
        }

        private void CargarPagos()
        {
            if (facturaId == null) return;

            using var conn = Database.GetConnection();
            var pagos = conn.Query<Pago>("SELECT * FROM Pagos WHERE FacturaId = @FacturaId ORDER BY Fecha DESC", new { FacturaId = facturaId }).ToList();
            dgvPagos.DataSource = pagos;

            decimal totalPagado = pagos.Sum(p => p.Monto);
            var factura = conn.QueryFirstOrDefault<Factura>("SELECT Total FROM Facturas WHERE Id = @Id", new { Id = facturaId });
            decimal totalFactura = factura?.Total ?? 0;
            lblTotalPagado.Text = $"Total Pagado: {totalPagado:C2}";
            lblSaldoPendiente.Text = $"Saldo Pendiente: {(totalFactura - totalPagado):C2}";

            if (dgvPagos.Columns.Contains("Id"))
                dgvPagos.Columns["Id"]!.Visible = false;
            if (dgvPagos.Columns.Contains("FacturaId"))
                dgvPagos.Columns["FacturaId"]!.Visible = false;
        }

        private void BtnAgregar_Click(object sender, EventArgs e)
        {
            // Si no hay factura seleccionada, no se puede agregar
            if (facturaId == null)
            {
                MessageBox.Show("Debe seleccionar una factura para registrar un pago.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (nudMonto.Value <= 0)
            {
                MessageBox.Show("Ingrese un monto válido mayor a cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var pago = new Pago
            {
                FacturaId = facturaId.Value,
                Fecha = dtpFecha.Value,
                Monto = nudMonto.Value,
                MetodoPago = cmbMetodoPago.SelectedItem?.ToString() ?? "Efectivo",
                Referencia = txtReferencia.Text.Trim(),
                Observaciones = txtObservaciones.Text.Trim()
            };

            using var conn = Database.GetConnection();
            conn.Execute(@"INSERT INTO Pagos (FacturaId, Fecha, Monto, MetodoPago, Referencia, Observaciones) 
                           VALUES (@FacturaId, @Fecha, @Monto, @MetodoPago, @Referencia, @Observaciones)", pago);

            LimpiarCampos();
            CargarPagos();
            MessageBox.Show("Pago registrado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvPagos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un pago para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id = Convert.ToInt32(dgvPagos.CurrentRow.Cells["Id"].Value ?? 0);
            if (id == 0) return;

            if (MessageBox.Show("¿Eliminar este pago?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                using var conn = Database.GetConnection();
                conn.Execute("DELETE FROM Pagos WHERE Id = @Id", new { Id = id });
                if (facturaId == null)
                    CargarTodosLosPagos();
                else
                    CargarPagos();
            }
        }

        private void LimpiarCampos()
        {
            nudMonto.Value = 0;
            txtReferencia.Clear();
            txtObservaciones.Clear();
            cmbMetodoPago.SelectedIndex = 0;
            dtpFecha.Value = DateTime.Now;
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            OnSalir?.Invoke();
        }

        private void lblFactura_Click(object sender, EventArgs e)
        {

        }
    }
}