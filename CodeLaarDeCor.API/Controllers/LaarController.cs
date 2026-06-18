using CodeLaarDeCor.API.Domains;
using CodeLaarDeCor.API.Interfaces;
using CodeLaarDeCor.API.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CodeLaarDeCor.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LaarController : ControllerBase
    {
        private readonly ILaarRepository _LaarRepository;

        public LaarController(ILaarRepository laarRepository)
        {
            _LaarRepository = laarRepository;
        }


        [HttpGet]
        public async Task<IActionResult> Get()
        {
            try
            {
                var decoracao = await _LaarRepository.ListarTodosAsync();
                return Ok(decoracao);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao listar as decorações", erro = ex.Message });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var decoracao = await _LaarRepository.BuscarPorIdAsync(id);

                if (decoracao == null)
                    return NotFound(new { mensagem = "Decoração não encontrada" });

                return Ok(decoracao);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao obter a decoração", erro = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, LaarRequestViewModel request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var resultado = await _LaarRepository.AtualizarAsync(id, request);

                if (!resultado)
                    return NotFound(new { mensagem = "Decoração não encontrada" });

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao atualizar a decoração", erro = ex.Message });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Post(LaarRequestViewModel request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var novaDecoracao = await _LaarRepository.CadastrarAsync(request);
                return CreatedAtAction(nameof(GetById), new { id = novaDecoracao.Id }, novaDecoracao);

            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao cadastrar a decoração", erro = ex.Message });

            }
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var resultado = await _LaarRepository.RemoverAsync(id);
                if (!resultado)
                    return NotFound(new { mensagem = "Decoração não encontrada" });
                return NoContent();

            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao deletar a decoração", erro = ex.Message });
            }

        }
    }
}
