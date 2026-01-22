using System.ComponentModel.DataAnnotations;

namespace SistemaGerenciamentoBibliotecaFiotec.DTOs.Request
{
    public class ClienteRequest
    {
        [Required]
        public string Nome { get; set; }

        [Required]
        [StringLength(11, MinimumLength = 11, ErrorMessage = "CPF deve ter 11 caracteres")]
        public string Cpf { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Matricula { get; set; }
    }
}
