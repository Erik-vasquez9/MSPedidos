using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MSPedidos.Data;
using MSPedidos.DTOs;
using MSPedidos.Models;

namespace MSPedidos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PedidosController : ControllerBase
    {
        private readonly PedidosDbContext _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public PedidosController(PedidosDbContext context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        [HttpPost]
        public async Task<IActionResult> CrearPedido([FromBody] CrearPedidoRequest request)
        {
            var pedido = new Pedido
            {
                Producto = request.Producto,
                Estado = "PENDIENTE"
            };

            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = "Pedido creado correctamente",
                pedido
            });
        }

        [HttpGet]
        public async Task<IActionResult> ObtenerPedidos()
        {
            var pedidos = await _context.Pedidos.ToListAsync();
            return Ok(pedidos);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarEstado(int id)
        {
            var pedido = await _context.Pedidos.FindAsync(id);

            if (pedido == null)
                return NotFound("Pedido no encontrado");

            pedido.Estado = "COMPLETADO";

            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = "Pedido actualizado",
                pedido
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarPedido(int id)
        {
            var pedido = await _context.Pedidos.FindAsync(id);

            if (pedido == null)
                return NotFound("Pedido no encontrado");

            _context.Pedidos.Remove(pedido);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                mensaje = "Pedido eliminado correctamente"
            });
        }

        [HttpPost("orquestar")]
        public async Task<IActionResult> CrearPedidoOrquestado([FromBody] CrearPedidoRequest request)
        {
            var pedido = new Pedido
            {
                Producto = request.Producto,
                Estado = "PENDIENTE"
            };

            _context.Pedidos.Add(pedido);
            await _context.SaveChangesAsync();

            var client = _httpClientFactory.CreateClient();

            try
            {
                var inventarioResponse = await client.PostAsync(
                    "http://localhost:5001/api/inventario/reservar",
                    new StringContent("{}", System.Text.Encoding.UTF8, "application/json")
                );

                if (!inventarioResponse.IsSuccessStatusCode)
                    throw new Exception("Error en inventario");

                var pagoResponse = await client.PostAsync(
                    "http://localhost:5002/api/pagos/procesar",
                    new StringContent("{}", System.Text.Encoding.UTF8, "application/json")
                );

                if (!pagoResponse.IsSuccessStatusCode)
                    throw new Exception("Error en pago");

                var notifResponse = await client.PostAsync(
                    "http://localhost:5003/api/notificaciones/enviar",
                    new StringContent("{}", System.Text.Encoding.UTF8, "application/json")
                );

                if (!notifResponse.IsSuccessStatusCode)
                {
                    Console.WriteLine("Error en notificación (no crítico)");
                }

                pedido.Estado = "COMPLETADO";
                await _context.SaveChangesAsync();

                return Ok(new
                {
                    mensaje = "Pedido completado correctamente",
                    pedido
                });
            }
            catch (Exception ex)
{
    try
    {
        await client.PostAsync(
            "http://localhost:5001/api/inventario/liberar",
            new StringContent("{}", System.Text.Encoding.UTF8, "application/json")
        );
    }
    catch
    {
        // Si inventario tampoco está disponible, no truena aquí
    }

    pedido.Estado = "CANCELADO";
    await _context.SaveChangesAsync();

    return StatusCode(500, new
    {
        mensaje = "Falló la orquestación",
        error = ex.Message,
        pedido
    });
}
            }
        }
    }

