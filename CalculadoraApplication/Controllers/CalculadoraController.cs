using CalculadoraApplication.Service;
using CalculadoraApplication.Models.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CalculadoraApplication.Controllers
{
    /// <summary>
    /// Controller responsável por cálculos geométricos
    /// </summary>
    [ApiController]
    [Route("api/v1/calculos")]
    public class CalculadoraController : ControllerBase
    {
        private readonly ICalculadoraService _calculadoraService;

        /// <summary>
        /// Construtor do CalculadoraController
        /// </summary>
        /// <param name="calculadoraService">Serviço de cálculos</param>
        public CalculadoraController(ICalculadoraService calculadoraService)
        {
            _calculadoraService = calculadoraService;
        }

        /// <summary>
        /// Calcula a área de uma forma geométrica
        /// </summary>
        /// <param name="forma">Objeto representando uma forma geométrica (círculo, retângulo, etc.)</param>
        /// <returns>Área da forma geométrica</returns>
        /// <remarks>
        /// Exemplo de requisição para círculo:
        /// 
        ///     POST /api/v1/calculos/area
        ///     {
        ///         "tipo": "circulo",
        ///         "raio": 10
        ///     }
        ///     
        /// Exemplo de requisição para retângulo:
        /// 
        ///     POST /api/v1/calculos/area
        ///     {
        ///         "tipo": "retangulo",
        ///         "base": 10,
        ///         "altura": 5
        ///     }
        /// </remarks>
        /// <response code="200">Retorna a área calculada com sucesso</response>
        /// <response code="400">Se a forma não implementar ICalculos2D ou dados inválidos</response>
        [HttpPost("area")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult CalcularArea([FromBody] object forma)
        {
            if (forma is ICalculos2D forma2D)
            {
                var area = _calculadoraService.CalcularArea(forma2D);
                return Ok(new { Area = area });
            }
            return BadRequest("Forma não implementa ICalculos2D.");
        }

        /// <summary>
        /// Calcula o perímetro de uma forma geométrica
        /// </summary>
        /// <param name="forma">Objeto representando uma forma geométrica 2D (círculo, retângulo, etc.)</param>
        /// <returns>Perímetro da forma geométrica</returns>
        /// <remarks>
        /// Exemplo de requisição para círculo:
        /// 
        ///     POST /api/v1/calculos/perimetro
        ///     {
        ///         "tipo": "circulo",
        ///         "raio": 10
        ///     }
        ///     
        /// Exemplo de requisição para retângulo:
        /// 
        ///     POST /api/v1/calculos/perimetro
        ///     {
        ///         "tipo": "retangulo",
        ///         "base": 10,
        ///         "altura": 5
        ///     }
        /// </remarks>
        /// <response code="200">Retorna o perímetro calculado com sucesso</response>
        /// <response code="400">Se a forma não implementar ICalculos2D ou dados inválidos</response>
        [HttpPost("perimetro")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult CalcularPerimetro([FromBody] object forma)
        {
            if (forma is ICalculos2D forma2D)
            {
                var perimetro = _calculadoraService.CalcularPerimetro(forma2D);
                return Ok(new { Perimetro = perimetro });
            }
            return BadRequest("Forma não implementa ICalculos2D.");
        }

        /// <summary>
        /// Calcula o volume de uma forma geométrica
        /// </summary>
        /// <param name="forma">Objeto representando uma forma geométrica 3D (esfera, cubo, etc.)</param>
        /// <returns>Volume da forma geométrica</returns>
        /// <remarks>
        /// Exemplo de requisição para esfera:
        /// 
        ///     POST /api/v1/calculos/volume
        ///     {
        ///         "tipo": "esfera",
        ///         "raio": 10
        ///     }
        /// </remarks>
        /// <response code="200">Retorna o volume calculado com sucesso</response>
        /// <response code="400">Se a forma não implementar ICalculos3D ou dados inválidos</response>
        [HttpPost("volume")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public IActionResult CalcularVolume([FromBody] object forma)
        {
            if (forma is ICalculos3D forma3D)
            {
                var volume = _calculadoraService.CalcularVolume(forma3D);
                return Ok(new { Volume = volume });
            }
            return BadRequest("Forma não implementa ICalculos3D.");
        }
    }
}