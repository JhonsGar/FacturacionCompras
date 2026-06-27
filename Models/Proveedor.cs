namespace FacturacionCompras.Models
{
    public class Proveedor
    {
        public int Id { get; set; }
        public string? Nombre { get; set; }
        public string? RUC { get; set; }
        public string? Telefono { get; set; }
        public string? Email { get; set; }
        public string? Direccion { get; set; }   // ← agregar
        public string? Tipo { get; set; }        // ← agregar
    }
}