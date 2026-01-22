using Microsoft.EntityFrameworkCore;
using SistemaGerenciamentoBibliotecaFiotec.DTOs.Request;
using SistemaGerenciamentoBibliotecaFiotec.DTOs.Response;
using SistemaGerenciamentoBibliotecaFiotec.Entities;
using SistemaGerenciamentoBibliotecaFiotec.Infrastructure.Data;

public class ClienteService
{
    private readonly BibliotecaContext _context;

    public ClienteService(BibliotecaContext context)
    {
        _context = context;
    }

    public async Task<ClienteResponse> CriarClienteAsync(ClienteRequest request)
    {
        // Verifica duplicidade apenas no CPF
        if (await _context.Clientes.AnyAsync(c => c.Cpf == request.Cpf))
            throw new InvalidOperationException("Cliente já cadastrado com este CPF.");

        var cliente = new Cliente
        {
            Id = Guid.NewGuid(),
            Nome = request.Nome,
            Cpf = request.Cpf,
            Email = request.Email,
            Matricula = request.Matricula,
            DataCadastro = DateTime.UtcNow
        };

        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();

        return new ClienteResponse
        {
            Id = cliente.Id,
            Nome = cliente.Nome,
            Cpf = cliente.Cpf,
            Email = cliente.Email,
            Matricula = cliente.Matricula,
            DataCadastro = cliente.DataCadastro
        };
    }

    public async Task<IEnumerable<ClienteResponse>> ListarClientesAsync()
    {
        var clientes = await _context.Clientes.ToListAsync();
        return clientes.Select(c => new ClienteResponse
        {
            Id = c.Id,
            Nome = c.Nome,
            Cpf = c.Cpf,
            Email = c.Email,
            Matricula = c.Matricula,
            DataCadastro = c.DataCadastro
        });
    }

    public async Task AtualizarClienteAsync(Guid id, ClienteRequest request)
    {
        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente == null)
            throw new KeyNotFoundException("Cliente não encontrado.");

        cliente.Nome = request.Nome;
        cliente.Cpf = request.Cpf;
        cliente.Email = request.Email;
        cliente.Matricula = request.Matricula;

        _context.Entry(cliente).State = EntityState.Modified;
        await _context.SaveChangesAsync();
    }

    public async Task RemoverClienteAsync(Guid id)
    {
        var cliente = await _context.Clientes.FindAsync(id);
        if (cliente == null)
            throw new KeyNotFoundException("Cliente não encontrado.");

        _context.Clientes.Remove(cliente);
        await _context.SaveChangesAsync();
    }
}
