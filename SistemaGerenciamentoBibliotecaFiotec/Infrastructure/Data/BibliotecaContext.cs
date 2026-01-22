using Microsoft.EntityFrameworkCore;
using SistemaGerenciamentoBibliotecaFiotec.Entities;

namespace SistemaGerenciamentoBibliotecaFiotec.Infrastructure.Data
{
    public class BibliotecaContext : DbContext
    {
        public BibliotecaContext(DbContextOptions<BibliotecaContext> options)
            : base(options)
        {
        }

        public DbSet<Livro> Livros { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Emprestimo> Emprestimos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            
            modelBuilder.Entity<Livro>(entity =>
            {
                entity.HasKey(l => l.Id);

                entity.Property(l => l.Isbn)
                      .IsRequired();

                entity.HasIndex(l => l.Isbn)
                      .IsUnique();

                entity.Property(l => l.Titulo)
                      .IsRequired();

                entity.Property(l => l.Autor)
                      .IsRequired();

                entity.Property(l => l.Quantidade)
                      .IsRequired();
            });

            
            modelBuilder.Entity<Cliente>(entity =>
            {
                entity.HasKey(c => c.Id);

                entity.Property(c => c.Nome)
                      .IsRequired();

                entity.Property(c => c.Cpf)
                      .IsRequired();

                entity.Property(c => c.Email)
                      .IsRequired();

                entity.Property(c => c.Matricula)
                      .IsRequired();

                entity.HasIndex(c => c.Cpf)
                      .IsUnique();
            });


            modelBuilder.Entity<Emprestimo>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.DataEmprestimo).IsRequired();

                entity.HasOne(e => e.Livro)
                      .WithMany(l => l.Emprestimos)
                      .HasForeignKey(e => e.LivroId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Cliente)
                      .WithMany(c => c.Emprestimos)
                      .HasForeignKey(e => e.ClienteId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

        }
    }
}
