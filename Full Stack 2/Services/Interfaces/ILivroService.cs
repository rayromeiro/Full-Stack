using Full_Stack_2.Models.ViewModels;

namespace Full_Stack_2.Services.Interfaces;

public interface ILivroService
{
    Task<List<LivroViewModel>> ObterTodosAsync(string? filtro = null);
    Task<LivroViewModel?> ObterPorIdAsync(int id);
    Task SalvarAsync(LivroViewModel livro);
    Task<bool> ExcluirAsync(int id);
}
