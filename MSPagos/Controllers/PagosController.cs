using Microsoft.AspNetCore.Mvc;

namespace MSPagos.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PagosController : ControllerBase
    {
        // 👉 VARIABLE PARA SIMULAR ERROR
        private static bool falloForzado = false;

        [HttpPost("procesar")]
        public IActionResult ProcesarPago()
        {
            if (falloForzado)
            {
                Console.WriteLine("❌ Pago fallido (simulado)");
                return StatusCode(500, new
                {
                    mensaje = "Error en el pago"
                });
            }

            Console.WriteLine("✅ Pago procesado correctamente");

            return Ok(new
            {
                mensaje = "Pago realizado"
            });
        }

        // 👉 ENDPOINT PARA ACTIVAR/DESACTIVAR FALLA
        [HttpPost("toggle-fallo")]
        public IActionResult ToggleFallo()
        {
            falloForzado = !falloForzado;

            return Ok(new
            {
                falloActivado = falloForzado
            });
        }
    }
}