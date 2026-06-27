using System;
using System.ComponentModel;
using System.Windows.Forms;
using FacturacionCompras.Data;

namespace FacturacionCompras.Forms
{
    public partial class FrmEquipos : Form
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Action? OnSalir { get; set; }

        public FrmEquipos()
        {
            InitializeComponent();
            CargarEquipos();
            this.AcceptButton = btnSalir;
        }

        private void CargarEquipos()
        {
            // Llamada al método estático sin crear instancia
            var equipos = FrmProductos.ObtenerProductosPorCategoria("Equipo");
            dgvEquipos.DataSource = equipos;

            if (dgvEquipos.Columns.Contains("Id"))
                dgvEquipos.Columns["Id"]!.Visible = false;
            if (dgvEquipos.Columns.Contains("PrecioCompra"))
                dgvEquipos.Columns["PrecioCompra"]!.HeaderText = "Precio Compra";
            if (dgvEquipos.Columns.Contains("PrecioVenta"))
                dgvEquipos.Columns["PrecioVenta"]!.HeaderText = "Precio Venta";
            if (dgvEquipos.Columns.Contains("Categoria"))
                dgvEquipos.Columns["Categoria"]!.HeaderText = "Categoría";
            if (dgvEquipos.Columns.Contains("Cantidad"))
                dgvEquipos.Columns["Cantidad"]!.HeaderText = "Stock";
            if (dgvEquipos.Columns.Contains("Marca"))
                dgvEquipos.Columns["Marca"]!.HeaderText = "Marca";
            if (dgvEquipos.Columns.Contains("Compania"))
                dgvEquipos.Columns["Compania"]!.HeaderText = "Compañía";
        }

        private void btnSalir_Click(object sender, EventArgs e) => OnSalir?.Invoke();
    }
}