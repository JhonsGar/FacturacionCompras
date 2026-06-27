namespace FacturacionCompras.Models
{
    public class PresupuestoDetalle
    {
        public int Id { get; set; }
        public int PresupuestoId { get; set; }
        public string Concepto { get; set; } = string.Empty;
        public decimal Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Subtotal { get; set; }
    }
}