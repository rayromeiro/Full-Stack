using Full_Stack_2.Models;

namespace Full_Stack_2.Repositories.Interfaces;

public interface IAlunoRepository
{
    Task<List<Aluno>> ObterTodosAsync();
    Task<Aluno?> ObterPorIdAsync(int id);
    Task AdicionarAsync(Aluno aluno);
    Task AtualizarAsync(Aluno aluno);
    Task ExcluirAsync(Aluno aluno);
}
