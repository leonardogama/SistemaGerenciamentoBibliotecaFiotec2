namespace SistemaGerenciamentoBibliotecaFiotec.DTOs.Response
{
    public class EmprestimoResponse
    {
        public Guid EmprestimoId { get; set; }
        public Guid ClienteId { get; set; }
        public string ClienteNome { get; set; }
        public Guid LivroId { get; set; }
        public string LivroTitulo { get; set; }
        public DateTime DataEmprestimo { get; set; }
        public DateTime? DataDevolucao { get; set; }
    }
}
