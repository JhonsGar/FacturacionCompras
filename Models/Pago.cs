using System;

namespace FacturacionCompras.Models
{
    public class Pago
    {
        public int Id { get; set; }
        public int FacturaId { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public decimal Monto { get; set; }
        public string MetodoPago { get; set; } = string.Empty;
        public string Referencia { get; set; } = string.Empty;
        public string Observaciones { get; set; } = string.Empty;
    }
}