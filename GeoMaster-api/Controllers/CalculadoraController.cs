using GeoMaster_api.DTO;
using GeoMaster_api.Interfaces;
using GeoMaster_api.Models;
using Microsoft.AspNetCore.Mvc;

namespace GeoMaster_api.Controllers
{
    [ApiController]
    [Route("api/v1/calculos/[controller]")]
    public class CalculosController : ControllerBase
    {
        private readonly ICalculadoraService _calculadoraService;

        public CalculosController(ICalculadoraService calculadoraService)
        {
            _calculadoraService = calculadoraService;
        }

        /// <summary>
        /// Calcula a área de uma forma 2D.
        /// </summary>
        /// <remarks>
        /// Este endpoint aceita uma requisição JSON contendo o tipo e as dimensões de uma forma 2D e retorna sua área calculada.
        /// Exemplo de requisição para um círculo:
        ///
        ///     POST /api/v1/calculos/area
        ///     {
        ///        "tipoForma": "Circulo",
        ///        "raio": 5
        ///     }
        ///
        /// </remarks>
        /// <param name="request">O objeto de requisição com os dados da forma.</param>
        /// <returns>A área calculada da forma.</returns>
        /// <response code="200">Retorna a área calculada com sucesso.</response>
        /// <response code="400">Se a requisição for inválida ou o cálculo não puder ser realizado.</response>
        [HttpPost("area")]
        [ProducesResponseType(typeof(double), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public IActionResult CalcularArea([FromBody] CalculoRequisicao request)
        {

            var resultado = _calculadoraService.CalcularArea(request);
            return Ok(resultado);
        }

        /// <summary>
        /// Calcula o perímetro de uma forma 2D.
        /// </summary>
        /// <remarks>
        /// Este endpoint aceita uma requisição JSON contendo o tipo e as dimensões de uma forma 2D e retorna seu perímetro.
        /// </remarks>
        /// <param name="request">O objeto de requisição com os dados da forma.</param>
        /// <returns>O perímetro calculado da forma.</returns>
        /// <response code="200">Retorna o perímetro calculado com sucesso.</response>
        /// <response code="400">Se a requisição for inválida ou o cálculo não puder ser realizado.</response>
        [HttpPost("perimetro")]
        [ProducesResponseType(typeof(double), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public IActionResult CalcularPerimetro([FromBody] CalculoRequisicao request)
        {
            var resultado = _calculadoraService.CalcularPerimetro(request);
            return Ok(resultado);
        }

        /// <summary>
        /// Calcula o volume de uma forma 3D.
        /// </summary>
        /// <remarks>
        /// Este endpoint aceita uma requisição JSON para uma forma 3D e retorna seu volume calculado.
        /// Exemplo de requisição para uma esfera:
        ///
        ///     POST /api/v1/calculos/volume
        ///     {
        ///        "tipoForma": "Esfera",
        ///        "raio": 10
        ///     }
        ///
        /// </remarks>
        /// <param name="request">O objeto de requisição com os dados da forma.</param>
        /// <returns>O volume calculado da forma.</returns>
        /// <response code="200">Retorna o volume calculado com sucesso.</response>
        /// <response code="400">Se a requisição for inválida ou o cálculo não puder ser realizado.</response>
        [HttpPost("volume")]
        [ProducesResponseType(typeof(double), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public IActionResult CalcularVolume([FromBody] CalculoRequisicao request)
        {
            var resultado = _calculadoraService.CalcularVolume(request);
            return Ok(resultado);
        }

        /// <summary>
        /// Calcula a área superficial de uma forma 3D.
        /// </summary>
        /// <remarks>
        /// Este endpoint aceita uma requisição JSON contendo o tipo e as dimensões de uma forma 3D e retorna sua área superficial calculada.
        /// Exemplo de requisição para uma esfera:
        ///
        ///     POST /api/v1/calculos/area-superficial
        ///     {
        ///        "tipoForma": "Esfera",
        ///        "raio": 10
        ///     }
        ///
        /// </remarks>
        /// <param name="request">O objeto de requisição com os dados da forma.</param>
        /// <returns>A área superficial calculada da forma.</returns>
        /// <response code="200">Retorna a área superficial calculada com sucesso.</response>
        /// <response code="400">Se a requisição for inválida ou o cálculo não puder ser realizado (ex: para uma forma 2D).</response>
        [HttpPost("area-superficial")]
        [ProducesResponseType(typeof(double), 200)]
        [ProducesResponseType(400)]
        [ProducesResponseType(500)]
        public IActionResult CalcularAreaSuperficial([FromBody] CalculoRequisicao request)
        {
            var resultado = _calculadoraService.CalcularAreaSuperficial(request);
            return Ok(resultado);
        }
    }
}