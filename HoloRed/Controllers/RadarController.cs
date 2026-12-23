using HoloRed.Application.Interfaces;
using HoloRed.Domain;
using Microsoft.AspNetCore.Mvc;

namespace HoloRed.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class RadarController : ControllerBase
    {
        private readonly IRadarService _radarService;

        public RadarController(IRadarService radarService)
        {
            _radarService = radarService;
        }

        [HttpPut("baliza/{codigoNave}")]
        public async Task<IActionResult> ActualizarBaliza(string codigoNave, [FromBody] EstadoNave estado)
        {
            if (string.IsNullOrWhiteSpace(codigoNave))
                return BadRequest(new { error = "El código de nave es obligatorio." });

            await _radarService.ActualizarEstadoAsync(codigoNave, estado);
            return Ok(new { mensaje = $"Baliza de {codigoNave} actualizada a '{estado}'", ttl = "10 minutos" });
        }

        [HttpGet("baliza/{codigoNave}")]
        public async Task<IActionResult> ObtenerBaliza(string codigoNave)
        {
            var estado = await _radarService.ObtenerEstadoAsync(codigoNave);
            if (estado is null)
                return NotFound(new { error = $"La nave {codigoNave} no está en el radar." });

            return Ok(new { codigoNave, estado });
        }
    }
}
