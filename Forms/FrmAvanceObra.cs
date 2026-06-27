using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using Dapper;
using FacturacionCompras.Data;
using FacturacionCompras.Models;

namespace FacturacionCompras.Forms
{
    public partial class FrmAvanceObra : Form
    {
        private int? avanceIdEditando = null;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Action? OnSalir { get; set; }

        public FrmAvanceObra()
        {
            InitializeComponent();
            ConfigurarControles();
            CargarAvances();
            CargarProyectos();
            this.AcceptButton = btnSalir;
        }

        private void ConfigurarControles()
        {
            btnNuevo.Click += BtnNuevo_Click!;
            btnGuardar.Click += BtnGuardar_Click!;
            btnEliminar.Click += BtnEliminar_Click!;
            btnBuscar.Click += BtnBuscar_Click!;
            txtBuscar.TextChanged += TxtBuscar_TextChanged!;
            btnSalir.Click += BtnSalir_Click!;
            dgvAvances.CellClick += DgvAvances_CellClick!;
            cmbProyecto.SelectedIndexChanged += CmbProyecto_SelectedIndexChanged!;
        }

        private void CargarProyectos()
        {
            using var conn = Database.GetConnection();
            var proyectos = conn.Query<Proyecto>("SELECT Id, Nombre FROM Proyectos ORDER BY Nombre").ToList();
            cmbProyecto.DataSource = proyectos;
            cmbProyecto.DisplayMember = "Nombre";
            cmbProyecto.ValueMember = "Id";
            cmbProyecto.SelectedIndex = -1;
        }

        private void CargarAvances(string filtro = "")
        {
            using var conn = Database.GetConnection();
            string sql = @"
                SELECT a.Id, a.ProyectoId, p.Nombre AS ProyectoNombre, a.Fecha, a.PorcentajeAvance, a.Descripcion, a.Observaciones
                FROM AvanceObra a
                INNER JOIN Proyectos p ON a.ProyectoId = p.Id
                WHERE p.Nombre LIKE @Filtro
                ORDER BY a.Fecha DESC";
            var avances = conn.Query(sql, new { Filtro = "%" + filtro + "%" }).ToList();
            dgvAvances.DataSource = avances;

            if (dgvAvances.Columns.Contains("Id"))
                dgvAvances.Columns["Id"]!.Visible = false;
            if (dgvAvances.Columns.Contains("ProyectoId"))
                dgvAvances.Columns["ProyectoId"]!.Visible = false;
        }

        private void DgvAvances_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvAvances.Rows[e.RowIndex];
                avanceIdEditando = Convert.ToInt32(row.Cells["Id"].Value ?? 0);
                cmbProyecto.SelectedValue = Convert.ToInt32(row.Cells["ProyectoId"].Value ?? 0);
                dtpFecha.Value = row.Cells["Fecha"].Value != null ? Convert.ToDateTime(row.Cells["Fecha"].Value) : DateTime.Now;
                nudPorcentaje.Value = row.Cells["PorcentajeAvance"].Value != null ? Convert.ToDecimal(row.Cells["PorcentajeAvance"].Value) : 0;
                txtDescripcion.Text = row.Cells["Descripcion"].Value?.ToString() ?? "";
                txtObservaciones.Text = row.Cells["Observaciones"].Value?.ToString() ?? "";
            }
        }

        private void CmbProyecto_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // Cargar automáticamente el porcentaje actual del proyecto (si se desea)
        }

        private void LimpiarCampos()
        {
            avanceIdEditando = null;
            cmbProyecto.SelectedIndex = -1;
            dtpFecha.Value = DateTime.Now;
            nudPorcentaje.Value = 0;
            txtDescripcion.Clear();
            txtObservaciones.Clear();
        }

        private void BtnNuevo_Click(object? sender, EventArgs e) => LimpiarCampos();

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (cmbProyecto.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar un proyecto.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var avance = new AvanceObra
            {
                Id = avanceIdEditando ?? 0,
                ProyectoId = (int)cmbProyecto.SelectedValue,
                Fecha = dtpFecha.Value,
                PorcentajeAvance = nudPorcentaje.Value,
                Descripcion = txtDescripcion.Text.Trim(),
                Observaciones = txtObservaciones.Text.Trim()
            };

            using var conn = Database.GetConnection();
            if (avance.Id == 0)
                conn.Execute(@"INSERT INTO AvanceObra (ProyectoId, Fecha, PorcentajeAvance, Descripcion, Observaciones) 
                               VALUES (@ProyectoId, @Fecha, @PorcentajeAvance, @Descripcion, @Observaciones)", avance);
            else
                conn.Execute(@"UPDATE AvanceObra SET ProyectoId=@ProyectoId, Fecha=@Fecha, PorcentajeAvance=@PorcentajeAvance, 
                               Descripcion=@Descripcion, Observaciones=@Observaciones WHERE Id=@Id", avance);

            CargarAvances(txtBuscar.Text.Trim());
            LimpiarCampos();
            MessageBox.Show("Avance guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (dgvAvances.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvAvances.CurrentRow.Cells["Id"].Value ?? 0);
            if (id == 0) return;
            if (MessageBox.Show("¿Eliminar este avance?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using var conn = Database.GetConnection();
                conn.Execute("DELETE FROM AvanceObra WHERE Id = @Id", new { Id = id });
                CargarAvances(txtBuscar.Text.Trim());
                LimpiarCampos();
            }
        }

        private void BtnBuscar_Click(object? sender, EventArgs e) => CargarAvances(txtBuscar.Text.Trim());
        private void TxtBuscar_TextChanged(object? sender, EventArgs e) { /* búsqueda automática opcional */ }

        private void BtnSalir_Click(object? sender, EventArgs e) => OnSalir?.Invoke();
    }
}