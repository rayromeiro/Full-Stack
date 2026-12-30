using System.ComponentModel.DataAnnotations;

namespace Full_Stack_2.Models.ViewModels;

public class LivroViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Informe o título.")]
    [StringLength(255)]
    [Display(Name = "Título")]
    public string Titulo { get; set; } = string.Empty;

    [StringLength(100)]
    [Display(Name = "Autor")]
    public string Autor { get; set; } = string.Empty;

    [Required(ErrorMessage = "Informe o ISBN.")]
    [StringLength(20)]
    [Display(Name = "ISBN")]
    public string ISBN { get; set; } = string.Empty;

    [Range(0, 100000, ErrorMessage = "A quantidade disponível não pode ser negativa.")]
    [Display(Name = "Quantidade disponível")]
    public int QuantidadeDisponivel { get; set; }
}
