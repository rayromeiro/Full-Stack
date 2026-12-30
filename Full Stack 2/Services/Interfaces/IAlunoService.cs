using Full_Stack_2.Models.ViewModels;

namespace Full_Stack_2.Services.Interfaces;

public interface IAlunoService
{
    Task<List<AlunoViewModel>> ObterTodosAsync();
    Task<AlunoViewModel?> ObterPorIdAsync(int id);
    Task SalvarAsync(AlunoViewModel aluno);
    Task<bool> ExcluirAsync(int id);
}
