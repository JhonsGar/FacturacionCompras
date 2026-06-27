namespace FacturacionCompras.Models
{
    public class AvanceDetalle
    {
        public int Id { get; set; }
        public int AvanceId { get; set; }
        public int PartidaId { get; set; }
        public decimal CantidadRealizada { get; set; }
        public string Observaciones { get; set; } = string.Empty;
    }
}