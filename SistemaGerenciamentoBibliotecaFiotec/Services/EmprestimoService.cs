using Microsoft.EntityFrameworkCore;
using SistemaGerenciamentoBibliotecaFiotec.DTOs.Request;
using SistemaGerenciamentoBibliotecaFiotec.DTOs.Response;
using SistemaGerenciamentoBibliotecaFiotec.Entities;
using SistemaGerenciamentoBibliotecaFiotec.Infrastructure.Data;

public class EmprestimoService
{
    private readonly BibliotecaContext _context;

    public EmprestimoService(BibliotecaContext context)
    {
        _context = context;
    }

    public async Task<EmprestimoResponse> RegistrarEmprestimoAsync(EmprestimoRequest request)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        var livro = await _context.Livros.FindAsync(request.LivroId)
                    ?? throw new InvalidOperationException("Livro não encontrado");

        if (livro.Quantidade <= 0)
            throw new InvalidOperationException("Não é possível emprestar. Estoque insuficiente.");

        var cliente = await _context.Clientes.FindAsync(request.ClienteId)
                      ?? throw new InvalidOperationException("Cliente não encontrado");

        var emprestimo = new Emprestimo
        {
            Id = Guid.NewGuid(),
            LivroId = livro.Id,
            ClienteId = cliente.Id,
            DataEmprestimo = DateTime.UtcNow
        };

        _context.Emprestimos.Add(emprestimo);
        livro.Quantidade--;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return new EmprestimoResponse
        {
            EmprestimoId = emprestimo.Id,
            ClienteId = cliente.Id,
            ClienteNome = cliente.Nome,
            LivroId = livro.Id,
            LivroTitulo = livro.Titulo,
            DataEmprestimo = emprestimo.DataEmprestimo
        };
    }

    public async Task<EmprestimoResponse> RegistrarDevolucaoAsync(DevolucaoRequest request)
    {
        using var transaction = await _context.Database.BeginTransactionAsync();

        var emprestimo = await _context.Emprestimos
            .Include(e => e.Livro)
            .Include(e => e.Cliente)
            .FirstOrDefaultAsync(e => e.Id == request.EmprestimoId)
            ?? throw new InvalidOperationException("Empréstimo não encontrado");

        if (emprestimo.DataDevolucao != null)
            throw new InvalidOperationException("Este empréstimo já foi devolvido.");

        emprestimo.DataDevolucao = DateTime.UtcNow;
        emprestimo.Livro.Quantidade++;

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return new EmprestimoResponse
        {
            EmprestimoId = emprestimo.Id,
            ClienteId = emprestimo.ClienteId,
            ClienteNome = emprestimo.Cliente.Nome,
            LivroId = emprestimo.LivroId,
            LivroTitulo = emprestimo.Livro.Titulo,
            DataEmprestimo = emprestimo.DataEmprestimo,
            DataDevolucao = emprestimo.DataDevolucao
        };
    }

    public async Task<IEnumerable<EmprestimoResponse>> ListarEmprestimosAsync()
    {
        var emprestimos = await _context.Emprestimos
            .Include(e => e.Livro)
            .Include(e => e.Cliente)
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
}
