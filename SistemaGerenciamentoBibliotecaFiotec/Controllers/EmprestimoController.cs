using Microsoft.AspNetCore.Mvc;
using SistemaGerenciamentoBibliotecaFiotec.DTOs.Request;
using SistemaGerenciamentoBibliotecaFiotec.DTOs.Response;
using SistemaGerenciamentoBibliotecaFiotec.Application.Services;

namespace SistemaGerenciamentoBibliotecaFiotec.Controllers
{
    [ApiController]
    [Route("api/emprestimos")]
    public class EmprestimoController : ControllerBase
    {
        private readonly EmprestimoService _service;

        public EmprestimoController(EmprestimoService service)
        {
            _service = service;
        }

        
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var emprestimos = await _service.ListarEmprestimosAsync();
            return Ok(emprestimos);
        }

        
        [HttpPost]
        public async Task<IActionResult> Post([FromBody] EmprestimoRequest request)
        {
            try
            {
                var emprestimo = await _service.RegistrarEmprestimoAsync(request);
                return Ok(emprestimo);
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

       
        [HttpPost("devolucao")]
        public async Task<IActionResult> Devolver([FromBody] DevolucaoRequest request)
        {
            try
            {
                var emprestimo = await _service.RegistrarDevolucaoAsync(request);
                return Ok(emprestimo);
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
    }
}
