using Full_Stack_2.Models;

namespace Full_Stack_2.Repositories.Interfaces;

public interface IEmprestimoRepository
{
    Task<List<Emprestimo>> ObterTodosAsync();
    Task<Emprestimo?> ObterPorIdAsync(int id);
    Task AdicionarAsync(Emprestimo emprestimo);
    Task<bool> AtualizarAsync(Emprestimo emprestimo);
    Task<bool> RegistrarDevolucaoAsync(int id, DateTime dataDevolucao);
    Task<bool> ExcluirAsync(Emprestimo emprestimo);
}
