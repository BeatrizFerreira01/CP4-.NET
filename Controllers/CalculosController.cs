using GeoMasterApi.DTOs;
using GeoMasterApi.Models;
using GeoMasterApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace GeoMasterApi.Controllers
{
    [ApiController]
    [Route("api/v1/calculos")]
    [Produces("application/json")]
    [ApiExplorerSettings(GroupName = "v1")]
    [Tags("Calculos")]
    public class CalculosController : ControllerBase
    {
        private readonly ICalculadoraService _service;

        public CalculosController(ICalculadoraService service) => _service = service;

        /// <summary>Calcula a área da forma.</summary>
        [HttpPost("area")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult Area([FromBody] ShapeRequestDto dto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            try
            {
                var shape = _service.CreateShape(dto);
                if (shape is ICalculos2D s2d)
                    return Ok(new { area = s2d.CalcularArea() });

                return BadRequest(new { error = "Área se aplica apenas a formas 2D." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = "Erro interno ao processar a solicitação." });
            }
        }

        /// <summary>Calcula o perímetro da forma 2D.</summary>
        [HttpPost("perimetro")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult Perimetro([FromBody] ShapeRequestDto dto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            try
            {
                var shape = _service.CreateShape(dto);
                if (shape is ICalculos2D s2d)
                    return Ok(new { perimetro = s2d.CalcularPerimetro() });

                return BadRequest(new { error = "Perímetro se aplica apenas a formas 2D." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = "Erro interno ao processar a solicitação." });
            }
        }

        /// <summary>Calcula o volume da forma 3D.</summary>
        [HttpPost("volume")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult Volume([FromBody] ShapeRequestDto dto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            try
            {
                var shape = _service.CreateShape(dto);
                if (shape is ICalculos3D s3d)
                    return Ok(new { volume = s3d.CalcularVolume() });

                return BadRequest(new { error = "Volume se aplica apenas a formas 3D." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = "Erro interno ao processar a solicitação." });
            }
        }

        /// <summary>Calcula a área superficial da forma 3D.</summary>
        [HttpPost("area-superficial")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult AreaSuperficial([FromBody] ShapeRequestDto dto)
        {
            if (!ModelState.IsValid) return ValidationProblem(ModelState);

            try
            {
                var shape = _service.CreateShape(dto);
                if (shape is ICalculos3D s3d)
                    return Ok(new { areaSuperficial = s3d.CalcularAreaSuperficial() });

                return BadRequest(new { error = "Área superficial se aplica apenas a formas 3D." });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { error = "Erro interno ao processar a solicitação." });
            }
        }
    }
}
