using Microsoft.EntityFrameworkCore;
using SistemaGerenciamentoBibliotecaFiotec.DTOs;
using SistemaGerenciamentoBibliotecaFiotec.DTOs.Response;
using SistemaGerenciamentoBibliotecaFiotec.Infrastructure.Data;

namespace SistemaGerenciamentoBibliotecaFiotec.Application.Services
{
    public class RelatorioService
    {
        private readonly BibliotecaContext _context;

        public RelatorioService(BibliotecaContext context)
        {
            _context = context;
        }

        
        public async Task<IEnumerable<LivroResponse>> ObterLivrosBaixoEstoqueAsync()
        {
            var livros = await _context.Livros
                .Where(l => l.Quantidade < 3)
                .ToListAsync();

            return livros.Select(l => new LivroResponse
            {
                Id = l.Id,
                Isbn = l.Isbn,
                Titulo = l.Titulo,
                Autor = l.Autor,
                Quantidade = l.Quantidade
            });
        }

        
        public async Task<IEnumerable<EmprestimoResponse>> ObterEmprestimosPorPeriodoAsync(DateTime inicio, DateTime fim)
        {
            var emprestimos = await _context.Emprestimos
                .Include(e => e.Livro)
                .Include(e => e.Cliente)
                .Where(e => e.DataEmprestimo >= inicio && e.DataEmprestimo <= fim)
                .ToListAsync();

            return emprestimos.Select(e => new EmprestimoResponse
            {
                EmprestimoId = e.Id,
                ClienteId = e.ClienteId,
                ClienteNome = e.Cliente.Nome,
                LivroId = e.LivroId,
                LivroTitulo = e.Livro.Titulo,
                DataEmprestimo = e.DataEmprestimo,
                DataDevolucao = e.DataDevolucao
            });
        }

        
        public async Task<IEnumerable<AcervoResponse>> RelatorioAcervoAsync()
        {
            var livros = await _context.Livros.ToListAsync();

            return livros.Select(l => new AcervoResponse
            {
                Titulo = l.Titulo,
                Autor = l.Autor,
                QuantidadeTotal = l.Quantidade,
                Disponivel = l.Quantidade > 0,
                Status = l.Quantidade > 0 ? "Disponível" : "Indisponível"
            });
        }
    }
}
