using System.ComponentModel.DataAnnotations;

namespace Full_Stack_2.Models.ViewModels;

public class AlunoViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o nome do aluno.")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "O nome deve ter entre 2 e 100 caracteres.")]
    [Display(Name = "Nome")]
    public string Nome { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe a matrícula.")]
    [StringLength(20, ErrorMessage = "A matrícula deve ter no máximo 20 caracteres.")]
    [Display(Name = "Matrícula")]
    public string Matricula { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [Display(Name = "Data de nascimento")]
    public DateTime DataNascimento { get; set; } = DateTime.Today;
}
