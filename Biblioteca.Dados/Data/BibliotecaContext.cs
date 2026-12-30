using Microsoft.EntityFrameworkCore;
using Full_Stack_2.Models;

namespace Full_Stack_2.Data
{
    /// <summary>
    /// Contexto de banco de dados para o sistema de gerenciamento de empréstimos da biblioteca
    /// </summary>
    public class BibliotecaContext : DbContext
    {
        public BibliotecaContext()
        {
        }

        public BibliotecaContext(DbContextOptions<BibliotecaContext> options) : base(options)
        {
        }

        public DbSet<Aluno> Alunos { get; set; }
        public DbSet<Livro> Livros { get; set; }
        public DbSet<Emprestimo> Emprestimos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // String de conexão padrão - pode ser sobrescrita via injeção de dependência
                optionsBuilder.UseSqlServer(
                    "Server=(localdb)\\mssqllocaldb;Database=BibliotecaDb;Trusted_Connection=true;TrustServerCertificate=true;"
                );
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurações das entidades
            ConfigurarAluno(modelBuilder);
            ConfigurarLivro(modelBuilder);
            ConfigurarEmprestimo(modelBuilder);
        }

        private void ConfigurarAluno(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Aluno>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Nome)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(e => e.Matricula)
                    .IsRequired()
                    .HasMaxLength(20);

                // Matrícula deve ser única
                entity.HasIndex(e => e.Matricula)
                    .IsUnique()
                    .HasDatabaseName("IX_Alunos_Matricula_Unica");

                entity.Property(e => e.DataNascimento);

                // Relacionamento: Um aluno pode ter muitos empréstimos
                entity.HasMany(a => a.Emprestimos)
                    .WithOne(e => e.Aluno)
                    .HasForeignKey(e => e.IdAluno)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private void ConfigurarLivro(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Livro>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Titulo)
                    .IsRequired()
                    .HasMaxLength(255);

                entity.Property(e => e.Autor)
                    .HasMaxLength(100);

                entity.Property(e => e.ISBN)
                    .IsRequired()
                    .HasMaxLength(20);

                // ISBN deve ser único
                entity.HasIndex(e => e.ISBN)
                    .IsUnique()
                    .HasDatabaseName("IX_Livros_ISBN_Unico");

                entity.Property(e => e.QuantidadeDisponivel);

                // Relacionamento: Um livro pode ter muitos empréstimos
                entity.HasMany(l => l.Emprestimos)
                    .WithOne(e => e.Livro)
                    .HasForeignKey(e => e.IdLivro)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }

        private void ConfigurarEmprestimo(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Emprestimo>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.IdAluno)
                    .IsRequired();

                entity.Property(e => e.IdLivro)
                    .IsRequired();

                entity.Property(e => e.DataEmprestimo)
                    .IsRequired();

                entity.Property(e => e.DataDevolucao)
                    .IsRequired(false); // Pode ser nulo

                // Índice composto para melhorar consultadas
                entity.HasIndex(e => new { e.IdAluno, e.DataEmprestimo })
                    .HasDatabaseName("IX_Emprestimos_Aluno_Data");

                // Relacionamentos com cascata de exclusão
                entity.HasOne(e => e.Aluno)
                    .WithMany(a => a.Emprestimos)
                    .HasForeignKey(e => e.IdAluno)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Livro)
                    .WithMany(l => l.Emprestimos)
                    .HasForeignKey(e => e.IdLivro)
                    .IsRequired()
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
