

namespace SistemaGerenciamentoBibliotecaFiotec.Entities
{
    public class Livro
    {
        public Guid Id { get; set; }
        public string Isbn { get; set; }
        public string Autor {  get; set; }
        public string Titulo { get; set; }
        public int Quantidade { get; set; }

        public ICollection<Emprestimo> Emprestimos { get; set; } = new List<Emprestimo>();


    }
}
