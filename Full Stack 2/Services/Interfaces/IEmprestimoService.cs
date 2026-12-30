using Full_Stack_2.Models.ViewModels;

namespace Full_Stack_2.Services.Interfaces;

public interface IEmprestimoService
{
    Task<List<EmprestimoViewModel>> ObterTodosAsync();
    Task<EmprestimoViewModel> PrepararNovoAsync(int? livroSelecionadoId = null);
    Task<EmprestimoViewModel?> ObterPorIdAsync(int id);
    Task RealizarAsync(EmprestimoViewModel emprestimo);
    Task AtualizarAsync(EmprestimoViewModel emprestimo);
    Task<bool> DevolverAsync(int id);
    Task<bool> ExcluirAsync(int id);
}
