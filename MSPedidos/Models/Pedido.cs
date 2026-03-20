namespace MSPedidos.Models
{
    public class Pedido
    {
        public int Id { get; set; }
        public string Producto { get; set; } = string.Empty;
        public string Estado { get; set; } = "PENDIENTE"; 
        // PENDIENTE, COMPLETADO, CANCELADO
    }
}
