namespace SistemaGerenciamentoBibliotecaFiotec.Entities
{
    public class Cliente
    {
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public string Cpf { get; set; }
        public string Email { get; set; }
        public string Matricula {  get; set; }
        public DateTime DataCadastro {  get; set; }

        public ICollection<Emprestimo> Emprestimos { get; set; } = new List<Emprestimo>();

    }
}
