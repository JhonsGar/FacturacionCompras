using System;
using System.Linq;
using System.Windows.Forms;
using System.Data.SQLite;
using Dapper;

namespace FacturacionCompras.Data
{
    public static class Database
    {
        private static string _connectionString = "Data Source=Facturacion.db;Version=3;";

        public static SQLiteConnection GetConnection()
        {
            var conn = new SQLiteConnection(_connectionString);
            conn.Open();
            return conn;
        }

        public static void InitializeDatabase()
        {
            try
            {
                using var conn = GetConnection();

                string createTablesSql = @"
                    -- ========== PROVEEDORES ==========
                    CREATE TABLE IF NOT EXISTS Proveedores (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nombre TEXT NOT NULL,
                        RUC TEXT,
                        Telefono TEXT,
                        Email TEXT,
                        Direccion TEXT,
                        Tipo TEXT
                    );

                    -- ========== PRODUCTOS ==========
                    CREATE TABLE IF NOT EXISTS Productos (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nombre TEXT NOT NULL,
                        Codigo TEXT,
                        PrecioCompra REAL,
                        PrecioVenta REAL,
                        Cantidad INTEGER,
                        Categoria TEXT DEFAULT 'Material',
                        Marca TEXT,
                        Compania TEXT,
                        UnidadMedida TEXT
                    );

                    -- ========== PRECIOS (por proveedor) ==========
                    CREATE TABLE IF NOT EXISTS Precios (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        ProductoId INTEGER NOT NULL,
                        ProveedorId INTEGER NOT NULL,
                        Precio REAL NOT NULL,
                        FechaActualizacion DATETIME DEFAULT CURRENT_TIMESTAMP,
                        FOREIGN KEY (ProductoId) REFERENCES Productos(Id) ON DELETE CASCADE,
                        FOREIGN KEY (ProveedorId) REFERENCES Proveedores(Id) ON DELETE CASCADE,
                        UNIQUE(ProductoId, ProveedorId)
                    );

                    -- ========== FACTURAS (COMPRAS) ==========
                    CREATE TABLE IF NOT EXISTS Facturas (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        NumeroFactura TEXT NOT NULL UNIQUE,
                        Fecha TEXT NOT NULL,
                        Total REAL NOT NULL,
                        ProveedorId INTEGER,
                        Estado TEXT DEFAULT 'Pendiente',
                        FOREIGN KEY(ProveedorId) REFERENCES Proveedores(Id)
                    );

                    -- ========== DETALLE FACTURA ==========
                    CREATE TABLE IF NOT EXISTS DetalleFactura (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        FacturaId INTEGER NOT NULL,
                        ProductoId INTEGER NOT NULL,
                        Cantidad REAL NOT NULL,
                        PrecioUnitario REAL NOT NULL,
                        Subtotal REAL,
                        FOREIGN KEY(FacturaId) REFERENCES Facturas(Id) ON DELETE CASCADE,
                        FOREIGN KEY(ProductoId) REFERENCES Productos(Id)
                    );

                    -- ========== PAGOS ==========
                    CREATE TABLE IF NOT EXISTS Pagos (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        FacturaId INTEGER NOT NULL,
                        Fecha TEXT NOT NULL,
                        Monto REAL NOT NULL,
                        MetodoPago TEXT CHECK(MetodoPago IN ('Efectivo','Transferencia','Cheque','Tarjeta','Otro')),
                        Referencia TEXT,
                        Observaciones TEXT,
                        FOREIGN KEY(FacturaId) REFERENCES Facturas(Id) ON DELETE CASCADE
                    );

                    -- ========== HERRAMIENTAS ==========
                    CREATE TABLE IF NOT EXISTS Herramientas (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nombre TEXT NOT NULL,
                        Codigo TEXT,
                        Precio REAL,
                        Stock REAL,
                        Descripcion TEXT
                    );

                    -- ========== EQUIPOS ==========
                    CREATE TABLE IF NOT EXISTS Equipos (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nombre TEXT NOT NULL,
                        Codigo TEXT,
                        Precio REAL,
                        Stock REAL,
                        Descripcion TEXT
                    );

                    -- ========== RRHH: CARGOS ==========
                    CREATE TABLE IF NOT EXISTS Cargos (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nombre TEXT NOT NULL,
                        Descripcion TEXT
                    );

                    -- ========== RRHH: EMPLEADOS ==========
                    CREATE TABLE IF NOT EXISTS Empleados (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nombre TEXT NOT NULL,
                        Apellido TEXT NOT NULL,
                        Cedula TEXT UNIQUE,
                        Cargo TEXT,
                        Departamento TEXT,
                        Telefono TEXT,
                        Email TEXT,
                        FechaIngreso TEXT,
                        Salario REAL,
                        Activo INTEGER DEFAULT 1
                    );

                    -- ========== PRESUPUESTO: PROYECTOS ==========
                    CREATE TABLE IF NOT EXISTS Proyectos (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nombre TEXT NOT NULL,
                        Descripcion TEXT,
                        FechaInicio TEXT,
                        FechaFinEstimada TEXT,
                        PresupuestoTotal REAL,
                        Estado TEXT DEFAULT 'Activo'
                    );

                    -- ========== AVANCE DE OBRA ==========
                    CREATE TABLE IF NOT EXISTS AvanceObra (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        ProyectoId INTEGER NOT NULL,
                        Fecha TEXT NOT NULL,
                        PorcentajeAvance REAL DEFAULT 0,
                        Descripcion TEXT,
                        Observaciones TEXT,
                        FOREIGN KEY(ProyectoId) REFERENCES Proyectos(Id)
                    );

                    -- ========== OTRAS TABLAS (si las necesitas) ==========
                    -- Ejemplo: Partidas, Presupuestos, PresupuestoDetalle, etc.
                ";
                conn.Execute(createTablesSql);

                // ============================================================
                // 2. MIGRAR COLUMNAS FALTANTES EN TABLAS EXISTENTES
                // ============================================================
                // Productos
                var columnasProd = conn.Query<string>("SELECT name FROM PRAGMA_table_info('Productos')").ToList();
                if (!columnasProd.Contains("PrecioCompra"))
                    conn.Execute("ALTER TABLE Productos ADD COLUMN PrecioCompra REAL DEFAULT 0;");
                if (!columnasProd.Contains("PrecioVenta"))
                    conn.Execute("ALTER TABLE Productos ADD COLUMN PrecioVenta REAL DEFAULT 0;");
                if (!columnasProd.Contains("Cantidad"))
                    conn.Execute("ALTER TABLE Productos ADD COLUMN Cantidad INTEGER DEFAULT 0;");
                if (!columnasProd.Contains("Categoria"))
                    conn.Execute("ALTER TABLE Productos ADD COLUMN Categoria TEXT DEFAULT 'Material';");
                if (!columnasProd.Contains("Marca"))
                    conn.Execute("ALTER TABLE Productos ADD COLUMN Marca TEXT;");
                if (!columnasProd.Contains("Compania"))
                    conn.Execute("ALTER TABLE Productos ADD COLUMN Compania TEXT;");
                if (!columnasProd.Contains("UnidadMedida"))
                    conn.Execute("ALTER TABLE Productos ADD COLUMN UnidadMedida TEXT;");

                // Proveedores
                var columnasProv = conn.Query<string>("SELECT name FROM PRAGMA_table_info('Proveedores')").ToList();
                if (!columnasProv.Contains("Direccion"))
                    conn.Execute("ALTER TABLE Proveedores ADD COLUMN Direccion TEXT;");
                if (!columnasProv.Contains("Tipo"))
                    conn.Execute("ALTER TABLE Proveedores ADD COLUMN Tipo TEXT;");
                if (!columnasProv.Contains("RUC"))
                    conn.Execute("ALTER TABLE Proveedores ADD COLUMN RUC TEXT;");

                // Facturas
                var columnasFact = conn.Query<string>("SELECT name FROM PRAGMA_table_info('Facturas')").ToList();
                if (!columnasFact.Contains("Estado"))
                    conn.Execute("ALTER TABLE Facturas ADD COLUMN Estado TEXT DEFAULT 'Pendiente';");

                // ============================================================
                // 3. SIN DATOS DE PRUEBA (base de datos vacía)
                // ============================================================

                MessageBox.Show($"Base de datos creada/actualizada en: {Environment.CurrentDirectory}\\Facturacion.db",
                                "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al inicializar la base de datos: {ex.Message}",
                                "Error crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
                throw;
            }
        }
    }
}