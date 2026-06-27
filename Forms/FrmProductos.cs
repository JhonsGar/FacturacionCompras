using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Dapper;
using FacturacionCompras.Data;
using FacturacionCompras.Models;

namespace FacturacionCompras.Forms
{
    public partial class FrmProductos : Form
    {
        private int? productoIdEditando = null;

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Action? OnSalir { get; set; }

        public FrmProductos()
        {
            InitializeComponent();
            ConfigurarControles();
            CargarProductos();

            dgvProductos.CellFormatting += DgvProductos_CellFormatting;
            dgvPreciosProducto.CellFormatting += DgvPreciosProducto_CellFormatting;

            this.AcceptButton = btnSalir;
        }

        private void ConfigurarControles()
        {
            btnNuevo.Click += BtnNuevo_Click!;
            btnGuardar.Click += BtnGuardar_Click!;
            btnEliminar.Click += BtnEliminar_Click!;
            dgvProductos.CellClick += DgvProductos_CellClick!;
            btnCompararPrecios.Click += BtnCompararPrecios_Click!;
            btnSalir.Click += BtnSalir_Click!;
            btnBuscar.Click += BtnBuscar_Click!;
            txtBuscar.TextChanged += TxtBuscar_TextChanged!;
            btnAgregarPrecio.Click += BtnAgregarPrecio_Click!;
            btnInventario.Click += BtnInventario_Click!;
            cmbFiltroCategoria.SelectedIndexChanged += CmbFiltroCategoria_SelectedIndexChanged!;
        }

        // ================== CARGA DE DATOS ==================

        public void CargarProductos(string filtroNombre = "", string filtroCategoria = "", bool soloInventario = false)
        {
            using var conn = Database.GetConnection();

            string sql = @"
                SELECT Id, Nombre, UnidadMedida, PrecioCompra, PrecioVenta, Categoria, Cantidad, Marca, Compania
                FROM Productos 
                WHERE 1=1";

            var parametros = new DynamicParameters();

            if (!string.IsNullOrEmpty(filtroNombre))
            {
                sql += " AND Nombre LIKE @Nombre";
                parametros.Add("@Nombre", "%" + filtroNombre + "%");
            }

            if (!string.IsNullOrEmpty(filtroCategoria) && filtroCategoria != "Todos")
            {
                sql += " AND Categoria = @Categoria";
                parametros.Add("@Categoria", filtroCategoria);
            }

            if (soloInventario)
            {
                sql += " AND Cantidad > 0";
            }

            sql += " ORDER BY Nombre";

            var productos = conn.Query<Producto>(sql, parametros).ToList();
            dgvProductos.DataSource = productos;

            // Ajustar columnas
            if (dgvProductos.Columns.Contains("Id"))
                dgvProductos.Columns["Id"]!.Visible = false;
            if (dgvProductos.Columns.Contains("PrecioCompra"))
                dgvProductos.Columns["PrecioCompra"]!.HeaderText = "Precio Compra";
            if (dgvProductos.Columns.Contains("PrecioVenta"))
                dgvProductos.Columns["PrecioVenta"]!.HeaderText = "Precio Venta";
            if (dgvProductos.Columns.Contains("Categoria"))
                dgvProductos.Columns["Categoria"]!.HeaderText = "Categoría";
            if (dgvProductos.Columns.Contains("Cantidad"))
                dgvProductos.Columns["Cantidad"]!.HeaderText = "Stock";
            if (dgvProductos.Columns.Contains("Marca"))
                dgvProductos.Columns["Marca"]!.HeaderText = "Marca";
            if (dgvProductos.Columns.Contains("Compania"))
                dgvProductos.Columns["Compania"]!.HeaderText = "Compañía";
        }

        // ========== MÉTODO PÚBLICO PARA OBTENER PRODUCTOS POR CATEGORÍA ==========
        public static List<Producto> ObtenerProductosPorCategoria(string categoria)
        {
            using var conn = Database.GetConnection();
            string sql = @"
                SELECT Id, Nombre, UnidadMedida, PrecioCompra, PrecioVenta, Categoria, Cantidad, Marca, Compania
                FROM Productos 
                WHERE Categoria = @Categoria
                ORDER BY Nombre";
            return [.. conn.Query<Producto>(sql, new { Categoria = categoria })];
        }

        private void CargarPreciosDeProducto(int productoId, string productoNombre)
        {
            using var conn = Database.GetConnection();
            string sql = @"
                SELECT prov.Nombre AS Proveedor, prov.Tipo, pr.Precio, pr.FechaActualizacion
                FROM Precios pr
                INNER JOIN Proveedores prov ON pr.ProveedorId = prov.Id
                WHERE pr.ProductoId = @ProductoId
                ORDER BY pr.Precio ASC";
            var precios = conn.Query(sql, new { ProductoId = productoId }).ToList();
            dgvPreciosProducto.DataSource = precios;
            lblProductoSeleccionado.Text = $"Precios de: {productoNombre}";
            dgvPreciosProducto.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // ================== EVENTOS DE COLORES ==================

        private void DgvProductos_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvProductos.Rows.Count - 1)
                return;

            DataGridViewRow row = dgvProductos.Rows[e.RowIndex];
            if (!dgvProductos.Columns.Contains("PrecioCompra") || !dgvProductos.Columns.Contains("PrecioVenta"))
                return;
            if (row.Cells["PrecioCompra"].Value == null || row.Cells["PrecioVenta"].Value == null)
                return;

            try
            {
                decimal compra = Convert.ToDecimal(row.Cells["PrecioCompra"].Value);
                decimal venta = Convert.ToDecimal(row.Cells["PrecioVenta"].Value);
                if (compra == 0) return;
                decimal margen = (venta - compra) / compra;

                if (margen >= 0.30m)
                {
                    row.DefaultCellStyle.BackColor = Color.LightGreen;
                    row.DefaultCellStyle.ForeColor = Color.DarkGreen;
                }
                else if (margen >= 0)
                {
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                    row.DefaultCellStyle.ForeColor = Color.DarkGoldenrod;
                }
                else
                {
                    row.DefaultCellStyle.BackColor = Color.LightCoral;
                    row.DefaultCellStyle.ForeColor = Color.DarkRed;
                }
            }
            catch { }
        }

        private void DgvPreciosProducto_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvPreciosProducto.Rows.Count)
                return;
            if (dgvPreciosProducto.Rows.Count == 0)
                return;

            List<decimal> precios = [];
            foreach (DataGridViewRow row in dgvPreciosProducto.Rows)
            {
                if (row.Cells["Precio"].Value != null)
                {
                    try { precios.Add(Convert.ToDecimal(row.Cells["Precio"].Value)); }
                    catch { }
                }
            }
            if (precios.Count == 0) return;

            decimal min = precios.Min();
            decimal max = precios.Max();
            DataGridViewRow fila = dgvPreciosProducto.Rows[e.RowIndex];
            decimal actual = Convert.ToDecimal(fila.Cells["Precio"].Value);

            if (actual == min)
            {
                fila.DefaultCellStyle.BackColor = Color.LightGreen;
                fila.DefaultCellStyle.ForeColor = Color.DarkGreen;
            }
            else if (actual == max && min != max)
            {
                fila.DefaultCellStyle.BackColor = Color.LightCoral;
                fila.DefaultCellStyle.ForeColor = Color.DarkRed;
            }
            else
            {
                fila.DefaultCellStyle.BackColor = Color.LightYellow;
                fila.DefaultCellStyle.ForeColor = Color.DarkGoldenrod;
            }
        }

        // ================== FILTROS Y BÚSQUEDA ==================

        private void BtnBuscar_Click(object? sender, EventArgs e) => AplicarFiltros();
        private void TxtBuscar_TextChanged(object? sender, EventArgs e) { /* búsqueda automática opcional */ }
        private void CmbFiltroCategoria_SelectedIndexChanged(object? sender, EventArgs e) => AplicarFiltros();
        private void BtnInventario_Click(object? sender, EventArgs e) => AplicarFiltros(soloInventario: true);

        private void AplicarFiltros(bool soloInventario = false)
        {
            string filtroNombre = txtBuscar.Text.Trim();
            string filtroCategoria = cmbFiltroCategoria.SelectedItem?.ToString() ?? "Todos";
            CargarProductos(filtroNombre, filtroCategoria, soloInventario);
        }

        // ================== EVENTOS DE BOTONES ==================

        private void DgvProductos_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgvProductos.Rows[e.RowIndex];
                productoIdEditando = Convert.ToInt32(row.Cells["Id"].Value ?? 0);
                txtNombre.Text = row.Cells["Nombre"].Value?.ToString() ?? "";
                txtUnidad.Text = row.Cells["UnidadMedida"].Value?.ToString() ?? "";
                nudPrecioCompra.Value = row.Cells["PrecioCompra"].Value != null ? Convert.ToDecimal(row.Cells["PrecioCompra"].Value) : 0;
                nudPrecioVenta.Value = row.Cells["PrecioVenta"].Value != null ? Convert.ToDecimal(row.Cells["PrecioVenta"].Value) : 0;
                cmbCategoria.SelectedItem = row.Cells["Categoria"].Value?.ToString() ?? "Material";
                nudCantidad.Value = row.Cells["Cantidad"].Value != null ? Convert.ToInt32(row.Cells["Cantidad"].Value) : 0;
                txtMarca.Text = row.Cells["Marca"].Value?.ToString() ?? "";
                txtCompania.Text = row.Cells["Compania"].Value?.ToString() ?? "";

                // Cargar precios del producto
                int id = Convert.ToInt32(row.Cells["Id"].Value ?? 0);
                string nombre = row.Cells["Nombre"].Value?.ToString() ?? "";
                if (id > 0)
                    CargarPreciosDeProducto(id, nombre);
            }
        }

        private void BtnCompararPrecios_Click(object? sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null) return;
            var row = dgvProductos.CurrentRow;
            int id = Convert.ToInt32(row.Cells["Id"].Value ?? 0);
            string nombre = row.Cells["Nombre"].Value?.ToString() ?? "";
            if (id > 0)
            {
                var frm = new FrmComparacionPrecios(id, nombre);
                frm.ShowDialog();
            }
        }

        private void BtnAgregarPrecio_Click(object? sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto primero.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            var row = dgvProductos.CurrentRow;
            int productoId = Convert.ToInt32(row.Cells["Id"].Value ?? 0);
            string productoNombre = row.Cells["Nombre"].Value?.ToString() ?? "";
            if (productoId == 0) return;

            var frmAgregar = new FrmAgregarPrecio(productoId, productoNombre);
            if (frmAgregar.ShowDialog() == DialogResult.OK)
            {
                CargarPreciosDeProducto(productoId, productoNombre);
            }
        }

        private void LimpiarCampos()
        {
            productoIdEditando = null;
            txtNombre.Clear();
            txtUnidad.Clear();
            nudPrecioCompra.Value = 0;
            nudPrecioVenta.Value = 0;
            cmbCategoria.SelectedIndex = -1;
            nudCantidad.Value = 0;
            txtMarca.Clear();
            txtCompania.Clear();
        }

        private void BtnNuevo_Click(object? sender, EventArgs e) => LimpiarCampos();

        private void BtnGuardar_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("El nombre del producto es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var producto = new Producto
            {
                Id = productoIdEditando ?? 0,
                Nombre = txtNombre.Text.Trim(),
                UnidadMedida = txtUnidad.Text.Trim(),
                PrecioCompra = nudPrecioCompra.Value,
                PrecioVenta = nudPrecioVenta.Value,
                Categoria = cmbCategoria.SelectedItem?.ToString() ?? "Material",
                Cantidad = (int)nudCantidad.Value,
                Marca = txtMarca.Text.Trim(),
                Compania = txtCompania.Text.Trim()
            };

            using var conn = Database.GetConnection();
            if (producto.Id == 0)
                conn.Execute(@"INSERT INTO Productos (Nombre, UnidadMedida, PrecioCompra, PrecioVenta, Categoria, Cantidad, Marca, Compania) 
                               VALUES (@Nombre, @UnidadMedida, @PrecioCompra, @PrecioVenta, @Categoria, @Cantidad, @Marca, @Compania)", producto);
            else
                conn.Execute(@"UPDATE Productos SET Nombre=@Nombre, UnidadMedida=@UnidadMedida, PrecioCompra=@PrecioCompra, 
                               PrecioVenta=@PrecioVenta, Categoria=@Categoria, Cantidad=@Cantidad, Marca=@Marca, Compania=@Compania WHERE Id=@Id", producto);

            AplicarFiltros();
            LimpiarCampos();
            MessageBox.Show("Producto guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnEliminar_Click(object? sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow == null) return;
            int id = Convert.ToInt32(dgvProductos.CurrentRow.Cells["Id"].Value ?? 0);
            if (id == 0) return;
            if (MessageBox.Show("¿Eliminar producto? También se eliminarán sus precios asociados.", "Confirmar", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                using var conn = Database.GetConnection();
                conn.Execute("DELETE FROM Productos WHERE Id = @Id", new { Id = id });
                AplicarFiltros();
                LimpiarCampos();
                dgvPreciosProducto.DataSource = null;
                lblProductoSeleccionado.Text = "Seleccione un producto para ver sus precios";
            }
        }

        private void BtnSalir_Click(object? sender, EventArgs e) => OnSalir?.Invoke();
    }
}