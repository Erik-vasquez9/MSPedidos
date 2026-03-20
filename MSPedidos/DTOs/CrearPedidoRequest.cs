namespace MSPedidos.DTOs
{
    public class CrearPedidoRequest
    {
        public string Producto { get; set; } = string.Empty;
        public int Cantidad { get; set; }
    }
}