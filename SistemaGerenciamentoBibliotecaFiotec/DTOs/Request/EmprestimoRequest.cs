using System.ComponentModel.DataAnnotations;

namespace SistemaGerenciamentoBibliotecaFiotec.DTOs.Request
{
    public class EmprestimoRequest
    {
        [Required]
        public Guid LivroId { get; set; }

        [Required]
        public Guid ClienteId { get; set; }
    }
}
