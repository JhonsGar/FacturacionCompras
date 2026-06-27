using System;

namespace FacturacionCompras.Models
{
    public class MaterialObra
    {
        public int Id { get; set; }
        public int ProyectoId { get; set; }
        public int ProductoId { get; set; }
        public decimal Cantidad { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
    }
}