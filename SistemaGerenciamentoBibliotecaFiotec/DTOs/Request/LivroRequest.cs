using System.ComponentModel.DataAnnotations;

namespace SistemaGerenciamentoBibliotecaFiotec.DTOs.Request
{
    public class LivroRequest
    {
        [Required]
        public string Isbn { get; set; }

        [Required]
        public string Titulo { get; set; }

        [Required]
        public string Autor { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Quantidade deve ser maior que zero")]
        public int Quantidade { get; set; }
    }
}
