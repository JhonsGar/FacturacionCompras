using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using Dapper;
using FacturacionCompras.Data;
using FacturacionCompras.Models;

namespace FacturacionCompras.Forms
{
    public partial class FrmProyectos : Form
    {
        private int? proyectoIdEditando = null;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Action? OnSalir { get; set; }

        public FrmProyectos()
        {
            InitializeComponent();
            ConfigurarControles();
            CargarProyectos();
            CargarEstados();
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
            dgvProyectos.CellClick += DgvProyectos_CellClick!;
        }

        private void CargarEstados()
        {
            cmbEstado.Items.Clear();
            cmbEstado.Items.AddRange(new object[] { "Activo", "Completado", "Cancelado" });
            cmbEstado.SelectedIndex = 0;
        }

        private void CargarProyectos(string filtro = "")
        {
            using var conn = Database.GetConnection();
            string sql = @"
                SELECT Id, Nombre, Descripcion, FechaInicio, FechaFinEstimada, PresupuestoTotal, Estado
                FROM Proyectos 
                WHERE Nombre LIKE @Filtro
                ORDER BY Nombre";
            var proyectos = conn.Query<Proyecto>(sql, new { Filtro = "%" + filtro + "%" }).ToList();
            dgvProyectos.DataSource = proyectos;

            if (dgvProyectos.Columns.Contains("Id"))
                dgvProyectos.Columns["Id"]!.Visible = false;
        }

        private void DgvProyectos_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvProyectos.Rows[e.RowIndex];
                proyectoIdEditando = Convert.ToInt32(row.Cells["Id"].Value ?? 0);
                txtNombre.Text = row.Cells["Nombre"].Value?.ToString() ?? "";
                txtDescripcion.Text = row.Cells["Descripcion"].Value?.ToString() ?? "";
                dtpFechaInicio.Value = row.Cells["FechaInicio"].Value != null ? Convert.ToDateTime(row.Cells["FechaInicio"].Value) : DateTime.Now;
                dtpFechaFin.Value = row.Cells["FechaFinEstimada"].Value != null ? Convert.ToDateTime(row.Cells["FechaFinEstimada"].Value) : DateTime.Now.AddMonths(1);
                nudPresupuesto.Value = row.Cells["PresupuestoTotal"].Value != null ? Convert.ToDecimal(row.Cells["PresupuestoTotal"].Value) : 0;
                cmbEstado.SelectedItem = row.Cells["Estado"].Value?.ToString() ?? "Activo";
            }
        }

        private void LimpiarCampos()
        {
            proyectoIdEditando = null;
            txtNombre.Clear();
            txtDescripcion.Clear();
            dtpFechaInicio.Value = DateTime.Now;
            dtpFechaFin.Value = DateTime.Now.AddMonths(1);
            nudPresupuesto.Value = 0;
            cmbEstado.SelectedIndex = 0;
        }

        private void BtnNuevo_Click(object? sender, EventArgs e) => LimpiarCampos();

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre del proyecto es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var proyecto = new Proyecto
            {
                Id = proyectoIdEditando ?? 0,
                Nombre = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                FechaInicio = dtpFechaInicio.Value,
                FechaFinEstimada = dtpFechaFin.Value,
                PresupuestoTotal = nudPresupuesto.Value,
                Estado = cmbEstado.SelectedItem?.ToString() ?? "Activo"
            };

            using var conn = Database.GetConnection();
            if (proyecto.Id == 0)
                conn.Execute(@"INSERT INTO Proyectos (Nombre, Descripcion, FechaInicio, FechaFinEstimada, PresupuestoTotal, Estado) 
                               VALUES (@Nombre, @Descripcion, @FechaInicio, @FechaFinEstimada, @PresupuestoTotal, @Estado)", proyecto);
            else
                conn.Execute(@"UPDATE Proyectos SET Nombre=@Nombre, Descripcion=@Descripcion, FechaInicio=@FechaInicio, 
                               FechaFinEstimada=@FechaFinEstimada, PresupuestoTotal=@PresupuestoTotal, Estado=@Estado WHERE Id=@Id", proyecto);

            CargarProyectos(txtBuscar.Text.Trim());
            LimpiarCampos();
            MessageBox.Show("Proyecto guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (dgvProyectos.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvProyectos.CurrentRow.Cells["Id"].Value ?? 0);
            if (id == 0) return;
            if (MessageBox.Show("¿Eliminar este proyecto?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using var conn = Database.GetConnection();
                conn.Execute("DELETE FROM Proyectos WHERE Id = @Id", new { Id = id });
                CargarProyectos(txtBuscar.Text.Trim());
                LimpiarCampos();
            }
        }

        private void BtnBuscar_Click(object? sender, EventArgs e) => CargarProyectos(txtBuscar.Text.Trim());
        private void TxtBuscar_TextChanged(object? sender, EventArgs e) { /* búsqueda automática opcional */ }

        private void BtnSalir_Click(object? sender, EventArgs e) => OnSalir?.Invoke();
    }
}