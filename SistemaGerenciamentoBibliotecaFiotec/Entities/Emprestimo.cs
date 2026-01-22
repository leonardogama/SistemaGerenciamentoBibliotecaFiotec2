namespace SistemaGerenciamentoBibliotecaFiotec.Entities
{
    public class Emprestimo
    {
        public Guid Id { get; set; }

        public Guid LivroId {  get; set; }

        public Guid ClienteId { get; set; }

        public Livro Livro { get; set; }

        public Cliente Cliente { get; set; }
        public DateTime DataEmprestimo { get; set; }
        public DateTime DataDevolucao { get; set; }




    }
}
