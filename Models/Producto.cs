namespace FacturacionCompras.Models
{
    public class Producto
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public string? Codigo { get; set; }
        public decimal PrecioCompra { get; set; }   // ← nueva
        public decimal PrecioVenta { get; set; }    // ← nueva
        public int Cantidad { get; set; }           // ← nueva (stock)
        public string? Categoria { get; set; }
        public string? Marca { get; set; }
        public string? Compania { get; set; }
        public string? UnidadMedida { get; set; }
    }
}