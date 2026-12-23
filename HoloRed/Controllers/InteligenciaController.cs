using HoloRed.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HoloRed.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class InteligenciaController : ControllerBase
    {
        private readonly IInteligenciaService _inteligenciaService;

        public InteligenciaController(IInteligenciaService inteligenciaService)
        {
            _inteligenciaService = inteligenciaService;
        }

        [HttpGet("{faccion}/traidores")]
        public async Task<IActionResult> ObtenerTraidores(string faccion)
        {
            if (string.IsNullOrWhiteSpace(faccion))
                return BadRequest(new { error = "La facción es obligatoria." });

            var traidores = await _inteligenciaService.ObtenerTraidoresAsync(faccion);
            return Ok(new { faccion, traidores });
        }
    }
}
