using Microsoft.AspNetCore.Mvc;

namespace MSInventario.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventarioController : ControllerBase
    {
        [HttpPost("reservar")]
        public IActionResult Reservar()
        {
            Console.WriteLine("Stock reservado correctamente");

            return Ok(new
            {
                mensaje = "Stock reservado"
            });
        }

        [HttpPost("liberar")]
        public IActionResult Liberar()
        {
            Console.WriteLine("Stock liberado (compensación)");

            return Ok(new
            {
                mensaje = "Stock liberado"
            });
        }
    }
}