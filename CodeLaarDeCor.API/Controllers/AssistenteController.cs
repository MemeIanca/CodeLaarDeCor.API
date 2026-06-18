using CodeLaarDeCor.API.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CodeLaarDeCor.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssistenteController : ControllerBase
    {

        private readonly AssistenteService _assistenteService;

        public AssistenteController(AssistenteService assistenteService)
        {
            _assistenteService = assistenteService;
        }

        [HttpPost]
        public async Task<IActionResult> Perguntar([FromBody] string texto)
        {
            if (string.IsNullOrEmpty(texto))
                return BadRequest("Texto não pode ser vazio.");
            try
            {
                var resposta = await _assistenteService.PerguntarAsync(texto);
                return Ok(resposta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro ao processar a pergunta: {ex.Message}");
            }
        }
    }
}
