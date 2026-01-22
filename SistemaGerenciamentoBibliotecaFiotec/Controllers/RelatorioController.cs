using Microsoft.AspNetCore.Mvc;
using SistemaGerenciamentoBibliotecaFiotec.Application.Services;
using SistemaGerenciamentoBibliotecaFiotec.DTOs.Response;

namespace SistemaGerenciamentoBibliotecaFiotec.Controllers
{
    [ApiController]
    [Route("api/relatorios")]
    public class RelatorioController : ControllerBase
    {
        private readonly RelatorioService _service;

        public RelatorioController(RelatorioService service)
        {
            _service = service;
        }

        
        [HttpGet("livros-baixo-estoque")]
        public async Task<IActionResult> LivrosBaixoEstoque()
        {
            try
            {
                var resultado = await _service.ObterLivrosBaixoEstoqueAsync();
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        
        [HttpGet("emprestimos")]
        public async Task<IActionResult> EmprestimosPorPeriodo([FromQuery] DateTime inicio, [FromQuery] DateTime fim)
        {
            try
            {
                var resultado = await _service.ObterEmprestimosPorPeriodoAsync(inicio, fim);
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        
        [HttpGet("acervo-geral")]
        public async Task<IActionResult> AcervoGeral()
        {
            try
            {
                var resultado = await _service.RelatorioAcervoAsync();
                return Ok(resultado);
            }
            catch (Exception ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }
    }
}
