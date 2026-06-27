using System;

namespace FacturacionCompras.Models
{
    public class Presupuesto
    {
        public int Id { get; set; }
        public int ProyectoId { get; set; }
        public string Codigo { get; set; } = string.Empty;
        public DateTime Fecha { get; set; } = DateTime.Now;
        public decimal Subtotal { get; set; }
        public decimal Iva { get; set; }
        public decimal Total { get; set; }
    }
}