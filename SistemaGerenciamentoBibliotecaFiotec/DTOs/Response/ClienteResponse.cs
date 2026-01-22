namespace SistemaGerenciamentoBibliotecaFiotec.DTOs.Response
{
    public class ClienteResponse
    {
        public Guid Id { get; set; }
        public string Nome { get; set; }
        public string Cpf { get; set; }
        public string Email { get; set; }
        public string Matricula { get; set; }
        public DateTime DataCadastro { get; set; }
    }
}
