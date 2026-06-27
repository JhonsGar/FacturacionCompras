using System;
using System.Windows.Forms;
using Dapper;
using FacturacionCompras.Data;

namespace FacturacionCompras.Controls
{
    public partial class DashboardControl : UserControl
    {
        public DashboardControl()
        {
            InitializeComponent();
            CargarEstadisticas();
        }

        private void CargarEstadisticas()
        {
            try
            {
                using var conn = Database.GetConnection(); // Ya está abierta, no llamar a .Open()

                // Total de productos
                int total = conn.ExecuteScalar<int>("SELECT COUNT(*) FROM Productos");
                lblTotal.Text = total.ToString();

                // Materiales
                int materiales = conn.ExecuteScalar<int>("SELECT COUNT(*) FROM Productos WHERE Categoria = 'Material'");
                lblMateriales.Text = materiales.ToString();

                // Herramientas
                int herramientas = conn.ExecuteScalar<int>("SELECT COUNT(*) FROM Productos WHERE Categoria = 'Herramienta'");
                lblHerramientas.Text = herramientas.ToString();

                // Equipos
                int equipos = conn.ExecuteScalar<int>("SELECT COUNT(*) FROM Productos WHERE Categoria = 'Equipo'");
                lblEquipos.Text = equipos.ToString();

                // Stock total (suma de Cantidad) - usar IFNULL para evitar NULL
                int stockTotal = conn.ExecuteScalar<int>("SELECT IFNULL(SUM(Cantidad), 0) FROM Productos");
                lblStockTotal.Text = stockTotal.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar estadísticas: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}