using Microsoft.AspNetCore.Mvc;

namespace MSNotificaciones.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificacionesController : ControllerBase
    {
        private static bool falloForzado = false;

        [HttpPost("enviar")]
        public IActionResult Enviar()
        {
            if (falloForzado)
            {
                Console.WriteLine("❌ Notificación fallida (simulada)");
                return StatusCode(500, new
                {
                    mensaje = "Error al enviar notificación"
                });
            }

            Console.WriteLine("✅ Notificación enviada correctamente");

            return Ok(new
            {
                mensaje = "Notificación enviada"
            });
        }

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