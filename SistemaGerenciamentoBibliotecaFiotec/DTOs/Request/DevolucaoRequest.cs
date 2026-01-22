using System.ComponentModel.DataAnnotations;

namespace SistemaGerenciamentoBibliotecaFiotec.DTOs.Request
{
    public class DevolucaoRequest
    {
        [Required]
        public Guid EmprestimoId { get; set; }
    }
}
