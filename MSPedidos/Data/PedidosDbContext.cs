using Microsoft.EntityFrameworkCore;
using MSPedidos.Models;

namespace MSPedidos.Data
{
    public class PedidosDbContext : DbContext
    {
        public PedidosDbContext(DbContextOptions<PedidosDbContext> options)
            : base(options)
        {
        }

        public DbSet<Pedido> Pedidos => Set<Pedido>();
    }
}