using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Full_Stack_2.Models
{
    [Table("Alunos")]
    public class Aluno
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 1, ErrorMessage = "O nome deve ter entre 1 e 100 caracteres")]
        public string Nome { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Matricula { get; set; } = string.Empty;

        public DateTime DataNascimento { get; set; }

        // Relacionamento: Um aluno pode ter vários empréstimos
        public ICollection<Emprestimo> Emprestimos { get; set; } = new List<Emprestimo>();
    }
}
