using System;
using System.Windows.Forms;
using FacturacionCompras.Data;

namespace FacturacionCompras
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            // 🔥 Inicializar la base de datos (crea archivo y tablas)
            Database.InitializeDatabase();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}