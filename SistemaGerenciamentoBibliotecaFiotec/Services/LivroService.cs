using Microsoft.EntityFrameworkCore;
using SistemaGerenciamentoBibliotecaFiotec.DTOs.Request;
using SistemaGerenciamentoBibliotecaFiotec.DTOs.Response;
using SistemaGerenciamentoBibliotecaFiotec.Entities;
using SistemaGerenciamentoBibliotecaFiotec.Infrastructure.Data;

public class LivroService
{
    private readonly BibliotecaContext _context;

    public LivroService(BibliotecaContext context)
    {
        _context = context;
    }

    public async Task<LivroResponse> CriarLivroAsync(LivroRequest request)
    {
        if (request.Quantidade <= 0)
            throw new InvalidOperationException("Quantidade do livro deve ser maior que zero.");

        if (await _context.Livros.AnyAsync(l => l.Isbn == request.Isbn))
            throw new InvalidOperationException("Livro com ISBN já cadastrado.");

        var livro = new Livro
        {
            Id = Guid.NewGuid(),
            Isbn = request.Isbn,
            Titulo = request.Titulo,
            Autor = request.Autor,
            Quantidade = request.Quantidade
        };

        _context.Livros.Add(livro);
        await _context.SaveChangesAsync();

        return new LivroResponse
        {
            Id = livro.Id,
            Isbn = livro.Isbn,
            Titulo = livro.Titulo,
            Autor = livro.Autor,
            Quantidade = livro.Quantidade
        };
    }

    public async Task<IEnumerable<LivroResponse>> ListarLivrosAsync()
    {
        var livros = await _context.Livros.ToListAsync();
        return livros.Select(l => new LivroResponse
        {
            Id = l.Id,
            Isbn = l.Isbn,
            Titulo = l.Titulo,
            Autor = l.Autor,
            Quantidade = l.Quantidade
        });
    }

    public async Task AtualizarLivroAsync(Guid id, LivroRequest request)
    {
        var livro = await _context.Livros.FindAsync(id);
        if (livro == null)
            throw new KeyNotFoundException("Livro não encontrado.");

        if (request.Quantidade <= 0)
            throw new InvalidOperationException("Quantidade do livro deve ser maior que zero.");

        livro.Titulo = request.Titulo;
        livro.Autor = request.Autor;
        livro.Isbn = request.Isbn;
        livro.Quantidade = request.Quantidade;

        _context.Entry(livro).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task RemoverLivroAsync(Guid id)
    {
        var livro = await _context.Livros.FindAsync(id);
        if (livro == null)
            throw new KeyNotFoundException("Livro não encontrado.");

        _context.Livros.Remove(livro);
        await _context.SaveChangesAsync();
    }
}
