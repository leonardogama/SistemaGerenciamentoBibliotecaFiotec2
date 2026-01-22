using Microsoft.AspNetCore.Mvc;
using SistemaGerenciamentoBibliotecaFiotec.DTOs.Request;
using SistemaGerenciamentoBibliotecaFiotec.DTOs.Response;
using SistemaGerenciamentoBibliotecaFiotec.Application.Services;

namespace SistemaGerenciamentoBibliotecaFiotec.Controllers
{
    [ApiController]
    [Route("api/livros")]
    public class LivroController : ControllerBase
    {
        private readonly LivroService _service;

        public LivroController(LivroService service)
        {
            _service = service;
        }

        
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var livros = await _service.ListarLivrosAsync();
            return Ok(livros);
        }

        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var livros = await _service.ListarLivrosAsync();
                var livro = livros.FirstOrDefault(l => l.Id == id);
                if (livro == null)
                    return NotFound();

                return Ok(livro);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] LivroRequest request)
        {
            try
            {
                var livro = await _service.CriarLivroAsync(request);
                return CreatedAtAction(nameof(GetById), new { id = livro.Id }, livro);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message); 
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, [FromBody] LivroRequest request)
        {
            try
            {
                await _service.AtualizarLivroAsync(id, request);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message); 
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _service.RemoverLivroAsync(id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                return NotFound();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
