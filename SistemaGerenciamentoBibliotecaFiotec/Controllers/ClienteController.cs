using Microsoft.AspNetCore.Mvc;
using SistemaGerenciamentoBibliotecaFiotec.DTOs.Request;
using SistemaGerenciamentoBibliotecaFiotec.DTOs.Response;
using SistemaGerenciamentoBibliotecaFiotec.Application.Services;

namespace SistemaGerenciamentoBibliotecaFiotec.Controllers
{
    [ApiController]
    [Route("api/clientes")]
    public class ClienteController : ControllerBase
    {
        private readonly ClienteService _service;

        public ClienteController(ClienteService service)
        {
            _service = service;
        }

        // GET: api/clientes
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var clientes = await _service.ListarClientesAsync();
            return Ok(clientes);
        }

        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            try
            {
                var clientes = await _service.ListarClientesAsync();
                var cliente = clientes.FirstOrDefault(c => c.Id == id);
                if (cliente == null)
                    return NotFound();

                return Ok(cliente);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] ClienteRequest request)
        {
            try
            {
                var cliente = await _service.CriarClienteAsync(request);
                return CreatedAtAction(nameof(GetById), new { id = cliente.Id }, cliente);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message); // CPF duplicado
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(Guid id, [FromBody] ClienteRequest request)
        {
            try
            {
                await _service.AtualizarClienteAsync(id, request);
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

        
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _service.RemoverClienteAsync(id);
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
