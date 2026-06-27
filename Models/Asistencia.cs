using System;

namespace FacturacionCompras.Models
{
    public class Asistencia
    {
        public int Id { get; set; }
        public int EmpleadoId { get; set; }
        public DateTime Fecha { get; set; } = DateTime.Now;
        public DateTime? Entrada { get; set; }
        public DateTime? Salida { get; set; }
        public decimal HorasTrabajadas { get; set; }
    }
}