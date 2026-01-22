namespace SistemaGerenciamentoBibliotecaFiotec.DTOs.Response
{
    public class AcervoResponse
    {
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public int QuantidadeTotal { get; set; }
        public bool Disponivel { get; set; }
        public string Status { get; set; }
    }
}
