using System;
using System.ComponentModel;
using System.Windows.Forms;
using FacturacionCompras.Data;

namespace FacturacionCompras.Forms
{
    public partial class FrmHerramientas : Form
    {
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Action? OnSalir { get; set; }

        public FrmHerramientas()
        {
            InitializeComponent();
            CargarHerramientas();
            this.AcceptButton = btnSalir;
        }

        private void CargarHerramientas()
        {
            // Llamada al método estático sin crear instancia
            var herramientas = FrmProductos.ObtenerProductosPorCategoria("Herramienta");
            dgvHerramientas.DataSource = herramientas;

            if (dgvHerramientas.Columns.Contains("Id"))
                dgvHerramientas.Columns["Id"]!.Visible = false;
            if (dgvHerramientas.Columns.Contains("PrecioCompra"))
                dgvHerramientas.Columns["PrecioCompra"]!.HeaderText = "Precio Compra";
            if (dgvHerramientas.Columns.Contains("PrecioVenta"))
                dgvHerramientas.Columns["PrecioVenta"]!.HeaderText = "Precio Venta";
            if (dgvHerramientas.Columns.Contains("Categoria"))
                dgvHerramientas.Columns["Categoria"]!.HeaderText = "Categoría";
            if (dgvHerramientas.Columns.Contains("Cantidad"))
                dgvHerramientas.Columns["Cantidad"]!.HeaderText = "Stock";
            if (dgvHerramientas.Columns.Contains("Marca"))
                dgvHerramientas.Columns["Marca"]!.HeaderText = "Marca";
            if (dgvHerramientas.Columns.Contains("Compania"))
                dgvHerramientas.Columns["Compania"]!.HeaderText = "Compañía";
        }

        private void btnSalir_Click(object sender, EventArgs e) => OnSalir?.Invoke();
    }
}