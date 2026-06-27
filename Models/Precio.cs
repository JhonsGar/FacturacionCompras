using System;
using System.ComponentModel;

namespace FacturacionCompras.Models
{
    public class Precio
    {
        public int Id { get; set; }
        public int ProductoId { get; set; }
        public int ProveedorId { get; set; }
        public decimal PrecioUnitario { get; set; }
        public DateTime FechaActualizacion { get; set; }
        // Propiedades auxiliares (inicializadas para evitar advertencias)
        public string ProductoNombre { get; set; } = string.Empty;
        public string ProveedorNombre { get; set; } = string.Empty;
    }
}