using System;
using System.Collections.Generic;

namespace FacturacionCompras.Models
{
    public class Factura
    {
        public int Id { get; set; }
        public string? NumeroFactura { get; set; }   // ← nullable
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        public int? ProveedorId { get; set; }        // ← nullable
        public string? Estado { get; set; }          // ← nullable
        public List<DetalleFactura> Detalles { get; set; } = [];
    }
}