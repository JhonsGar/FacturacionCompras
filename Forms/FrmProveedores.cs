using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using Dapper;
using FacturacionCompras.Data;
using FacturacionCompras.Models;

namespace FacturacionCompras.Forms
{
    public partial class FrmProveedores : Form
    {
        private int? proveedorIdEditando = null;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Action? OnSalir { get; set; }

        public FrmProveedores()
        {
            InitializeComponent();
            ConfigurarControles();
            CargarProveedores();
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
            dgvProveedores.CellClick += DgvProveedores_CellClick!;
        }

        private void CargarProveedores(string filtro = "")
        {
            using var conn = Database.GetConnection();
            string sql = @"
                SELECT Id, Nombre, Tipo, Direccion, Telefono 
                FROM Proveedores 
                WHERE Nombre LIKE @Filtro 
                ORDER BY Nombre";
            var proveedores = conn.Query<Proveedor>(sql, new { Filtro = "%" + filtro + "%" }).ToList();
            dgvProveedores.DataSource = proveedores;

            if (dgvProveedores.Columns.Contains("Id"))
                dgvProveedores.Columns["Id"]!.Visible = false;
        }

        private void DgvProveedores_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvProveedores.Rows[e.RowIndex];
                proveedorIdEditando = Convert.ToInt32(row.Cells["Id"].Value ?? 0);
                txtNombre.Text = row.Cells["Nombre"].Value?.ToString() ?? "";
                txtTelefono.Text = row.Cells["Telefono"].Value?.ToString() ?? "";
                txtDireccion.Text = row.Cells["Direccion"].Value?.ToString() ?? "";
                cmbTipo.SelectedItem = row.Cells["Tipo"].Value?.ToString() ?? "Ferretería";
            }
        }

        private void LimpiarCampos()
        {
            proveedorIdEditando = null;
            txtNombre.Clear();
            txtTelefono.Clear();
            txtDireccion.Clear();
            cmbTipo.SelectedIndex = 0;
        }

        private void BtnNuevo_Click(object? sender, EventArgs e) => LimpiarCampos();

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre del proveedor es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var proveedor = new Proveedor
            {
                Id = proveedorIdEditando ?? 0,
                Nombre = txtNombre.Text.Trim(),
                Telefono = txtTelefono.Text.Trim(),
                Direccion = txtDireccion.Text.Trim(),
                Tipo = cmbTipo.SelectedItem?.ToString() ?? "Ferretería"
            };

            using var conn = Database.GetConnection();
            if (proveedor.Id == 0)
                conn.Execute(@"INSERT INTO Proveedores (Nombre, Telefono, Direccion, Tipo) 
                               VALUES (@Nombre, @Telefono, @Direccion, @Tipo)", proveedor);
            else
                conn.Execute(@"UPDATE Proveedores SET Nombre=@Nombre, Telefono=@Telefono, 
                               Direccion=@Direccion, Tipo=@Tipo WHERE Id=@Id", proveedor);

            CargarProveedores(txtBuscar.Text.Trim());
            LimpiarCampos();
            MessageBox.Show("Proveedor guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (dgvProveedores.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvProveedores.CurrentRow.Cells["Id"].Value ?? 0);
            if (id == 0) return;
            if (MessageBox.Show("¿Eliminar proveedor? También se eliminarán sus precios asociados.", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using var conn = Database.GetConnection();
                conn.Execute("DELETE FROM Proveedores WHERE Id = @Id", new { Id = id });
                CargarProveedores(txtBuscar.Text.Trim());
                LimpiarCampos();
            }
        }

        private void BtnBuscar_Click(object? sender, EventArgs e) => CargarProveedores(txtBuscar.Text.Trim());
        private void TxtBuscar_TextChanged(object? sender, EventArgs e) { /* búsqueda automática opcional */ }

        private void BtnSalir_Click(object? sender, EventArgs e) => OnSalir?.Invoke();
    }
}