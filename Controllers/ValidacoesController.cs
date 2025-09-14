using GeoMasterApi.DTOs;
using GeoMasterApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace GeoMasterApi.Controllers
{
    [ApiController]
    [Route("api/v1/validacoes")]
    [Produces("application/json")]
    [ApiExplorerSettings(GroupName = "v1")]
    [Tags("Validacoes")]
    public class ValidacoesController : ControllerBase
    {
        private readonly ICalculadoraService _service;

        public ValidacoesController(ICalculadoraService service) => _service = service;

        /// <summary>Verifica se a forma interna cabe na forma externa.</summary>
        [HttpPost("forma-contida")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public IActionResult FormaContida([FromBody] FormaContidaRequestDto dto)
        {
            if (!ModelState.IsValid)
                return ValidationProblem(ModelState);

            try
            {
                var externa = _service.CreateShape(dto.Externa);
                var interna  = _service.CreateShape(dto.Interna);

                var contida = _service.FormaContida(externa, interna);
                return Ok(new { contida });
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
