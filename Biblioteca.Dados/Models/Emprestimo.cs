using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Full_Stack_2.Models
{
    [Table("Emprestimos")]
    public class Emprestimo
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int IdAluno { get; set; }

        [Required]
        public int IdLivro { get; set; }

        [Required]
        public DateTime DataEmprestimo { get; set; }

        public DateTime? DataDevolucao { get; set; }

        // Relacionamentos (chaves estrangeiras)
        [ForeignKey(nameof(IdAluno))]
        public virtual Aluno Aluno { get; set; } = null!;

        [ForeignKey(nameof(IdLivro))]
        public virtual Livro Livro { get; set; } = null!;
    }
}
