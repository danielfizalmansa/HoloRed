using HoloRed.Application.Interfaces;
using HoloRed.Domain;
using Microsoft.AspNetCore.Mvc;

namespace HoloRed.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class FlotaController : ControllerBase
    {
        private readonly IFlotaService _flotaService;

        public FlotaController(IFlotaService flotaService)
        {
            _flotaService = flotaService;
        }

        [HttpPost("atraque")]
        public async Task<IActionResult> SolicitarAtraque([FromBody] SolicitudAtraque solicitud)
        {
            var concedido = await _flotaService.SolicitarAtraqueAsync(solicitud);
            if (!concedido)
                return Conflict(new { error = $"Bahía {solicitud.NumeroBahia} en {solicitud.Crucero} ya está ocupada." });

            return Ok(new { mensaje = $"Atraque concedido. Nave {solicitud.CodigoNave} en bahía {solicitud.NumeroBahia}." });
        }

        [HttpDelete("atraque/{crucero}/{numeroBahia:int}")]
        public async Task<IActionResult> LiberarAtraque(string crucero, int numeroBahia)
        {
            var liberado = await _flotaService.LiberarAtraqueAsync(crucero, numeroBahia);
            if (!liberado)
                return NotFound(new { error = $"Bahía {numeroBahia} en {crucero} no estaba ocupada." });

            return Ok(new { mensaje = $"Bahía {numeroBahia} en {crucero} liberada." });
        }
    }
}
