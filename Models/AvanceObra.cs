using System;

namespace FacturacionCompras.Models
{
    public class AvanceObra
    {
        public int Id { get; set; }
        public int ProyectoId { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public decimal PorcentajeAvance { get; set; }
        public string Descripcion { get; set; } = string.Empty;
        public string Observaciones { get; set; } = string.Empty;
    }
}