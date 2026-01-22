namespace SistemaGerenciamentoBibliotecaFiotec.DTOs.Response
{
    public class LivroResponse
    {
        public Guid Id { get; set; }
        public string Isbn { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int Quantidade { get; set; }
    }

}
