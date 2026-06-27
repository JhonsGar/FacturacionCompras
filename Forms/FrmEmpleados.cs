using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using Dapper;
using FacturacionCompras.Data;
using FacturacionCompras.Models;

namespace FacturacionCompras.Forms
{
    public partial class FrmEmpleados : Form
    {
        private int? empleadoIdEditando = null;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Action? OnSalir { get; set; }

        public FrmEmpleados()
        {
            InitializeComponent();
            ConfigurarControles();
            CargarEmpleados();
            CargarCargos();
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
            dgvEmpleados.CellClick += DgvEmpleados_CellClick!;
        }

        private void CargarCargos()
        {
            using var conn = Database.GetConnection();
            var cargos = conn.Query<Cargo>("SELECT * FROM Cargos ORDER BY Nombre").ToList();
            cmbCargo.DataSource = cargos;
            cmbCargo.DisplayMember = "Nombre";
            cmbCargo.ValueMember = "Id";
            // Agregar opción "Sin cargo" o dejar vacío
            cmbCargo.SelectedIndex = -1;
        }

        private void CargarEmpleados(string filtro = "")
        {
            using var conn = Database.GetConnection();
            string sql = @"
                SELECT Id, Nombre, Apellido, Cedula, Cargo, Departamento, Telefono, Email, FechaIngreso, Salario, Activo
                FROM Empleados 
                WHERE Nombre LIKE @Filtro OR Apellido LIKE @Filtro
                ORDER BY Nombre";
            var empleados = conn.Query<Empleado>(sql, new { Filtro = "%" + filtro + "%" }).ToList();
            dgvEmpleados.DataSource = empleados;

            if (dgvEmpleados.Columns.Contains("Id"))
                dgvEmpleados.Columns["Id"]!.Visible = false;
        }

        private void DgvEmpleados_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvEmpleados.Rows[e.RowIndex];
                empleadoIdEditando = Convert.ToInt32(row.Cells["Id"].Value ?? 0);
                txtNombre.Text = row.Cells["Nombre"].Value?.ToString() ?? "";
                txtApellido.Text = row.Cells["Apellido"].Value?.ToString() ?? "";
                txtCedula.Text = row.Cells["Cedula"].Value?.ToString() ?? "";
                cmbCargo.SelectedValue = row.Cells["Cargo"].Value?.ToString() ?? "";
                txtDepartamento.Text = row.Cells["Departamento"].Value?.ToString() ?? "";
                txtTelefono.Text = row.Cells["Telefono"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
                dtpFechaIngreso.Value = row.Cells["FechaIngreso"].Value != null ? Convert.ToDateTime(row.Cells["FechaIngreso"].Value) : DateTime.Now;
                nudSalario.Value = row.Cells["Salario"].Value != null ? Convert.ToDecimal(row.Cells["Salario"].Value) : 0;
                chkActivo.Checked = Convert.ToInt32(row.Cells["Activo"].Value ?? 1) == 1;
            }
        }

        private void LimpiarCampos()
        {
            empleadoIdEditando = null;
            txtNombre.Clear();
            txtApellido.Clear();
            txtCedula.Clear();
            cmbCargo.SelectedIndex = -1;
            txtDepartamento.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            dtpFechaIngreso.Value = DateTime.Now;
            nudSalario.Value = 0;
            chkActivo.Checked = true;
        }

        private void BtnNuevo_Click(object? sender, EventArgs e) => LimpiarCampos();

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtApellido.Text))
            {
                MessageBox.Show("Nombre y apellido son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var empleado = new Empleado
            {
                Id = empleadoIdEditando ?? 0,
                Nombre = txtNombre.Text.Trim(),
                Apellido = txtApellido.Text.Trim(),
                Cedula = txtCedula.Text.Trim(),
                Cargo = cmbCargo.Text,
                Departamento = txtDepartamento.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                FechaIngreso = dtpFechaIngreso.Value,
                Salario = nudSalario.Value,
                Activo = chkActivo.Checked ? 1 : 0
            };

            using var conn = Database.GetConnection();
            if (empleado.Id == 0)
                conn.Execute(@"INSERT INTO Empleados (Nombre, Apellido, Cedula, Cargo, Departamento, Telefono, Email, FechaIngreso, Salario, Activo) 
                               VALUES (@Nombre, @Apellido, @Cedula, @Cargo, @Departamento, @Telefono, @Email, @FechaIngreso, @Salario, @Activo)", empleado);
            else
                conn.Execute(@"UPDATE Empleados SET Nombre=@Nombre, Apellido=@Apellido, Cedula=@Cedula, Cargo=@Cargo, 
                               Departamento=@Departamento, Telefono=@Telefono, Email=@Email, FechaIngreso=@FechaIngreso, 
                               Salario=@Salario, Activo=@Activo WHERE Id=@Id", empleado);

            CargarEmpleados(txtBuscar.Text.Trim());
            LimpiarCampos();
            MessageBox.Show("Empleado guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (dgvEmpleados.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvEmpleados.CurrentRow.Cells["Id"].Value ?? 0);
            if (id == 0) return;
            if (MessageBox.Show("¿Eliminar este empleado?", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using var conn = Database.GetConnection();
                conn.Execute("DELETE FROM Empleados WHERE Id = @Id", new { Id = id });
                CargarEmpleados(txtBuscar.Text.Trim());
                LimpiarCampos();
            }
        }

        private void BtnBuscar_Click(object? sender, EventArgs e) => CargarEmpleados(txtBuscar.Text.Trim());
        private void TxtBuscar_TextChanged(object? sender, EventArgs e) { /* búsqueda automática opcional */ }

        private void BtnSalir_Click(object? sender, EventArgs e) => OnSalir?.Invoke();

        private void dgvEmpleados_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FrmEmpleados_Load(object sender, EventArgs e)
        {

        }
    }
}