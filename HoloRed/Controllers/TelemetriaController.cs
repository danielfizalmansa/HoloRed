using HoloRed.Application.Interfaces;
using HoloRed.Domain;
using Microsoft.AspNetCore.Mvc;

namespace HoloRed.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class TelemetriaController : ControllerBase
    {
        private readonly ITelemetriaService _telemetriaService;

        public TelemetriaController(ITelemetriaService telemetriaService)
        {
            _telemetriaService = telemetriaService;
        }

        [HttpPost("impacto")]
        public async Task<IActionResult> RegistrarImpacto([FromBody] RegistrarImpactoRequest request)
        {
            var impacto = await _telemetriaService.RegistrarImpactoAsync(request);
            return CreatedAtAction(
                nameof(ObtenerHistorial),
                new { sectorId = impacto.SectorId, fecha = impacto.Fecha },
                impacto);
        }

        [HttpGet("historial/{sectorId}")]
        public async Task<IActionResult> ObtenerHistorial(
            string sectorId,
            [FromQuery] DateOnly fecha,
            [FromQuery] int limite = 500)
        {
            if (string.IsNullOrWhiteSpace(sectorId))
                return BadRequest(new { error = "El sectorId es obligatorio." });

            var historial = await _telemetriaService.ObtenerHistorialAsync(sectorId, fecha, limite);
            return Ok(historial);
        }
    }
}
