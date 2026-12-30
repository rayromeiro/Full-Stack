using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Full_Stack_2.Models.ViewModels;

public class EmprestimoViewModel
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecione um aluno válido.")]
    [Display(Name = "Aluno")]
    public int IdAluno { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecione um livro válido.")]
    [Display(Name = "Livro")]
    public int IdLivro { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Data do empréstimo")]
    public DateTime DataEmprestimo { get; set; } = DateTime.Today;

    [DataType(DataType.Date)]
    [Display(Name = "Data da devolução")]
    public DateTime? DataDevolucao { get; set; }

    public string? NomeAluno { get; set; }
    public string? TituloLivro { get; set; }
    public int QuantidadeDisponivel { get; set; }
    public IEnumerable<SelectListItem> Alunos { get; set; } = [];
    public IEnumerable<SelectListItem> Livros { get; set; } = [];
}
