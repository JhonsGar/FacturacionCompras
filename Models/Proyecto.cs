using System;

namespace FacturacionCompras.Models
{
    public class Proyecto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public DateTime? FechaInicio { get; set; }
        public DateTime? FechaFinEstimada { get; set; }
        public decimal PresupuestoTotal { get; set; }
        public string Estado { get; set; } = "Activo";
    }
}