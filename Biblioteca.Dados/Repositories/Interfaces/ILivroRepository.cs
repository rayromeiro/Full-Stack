using Full_Stack_2.Models;

namespace Full_Stack_2.Repositories.Interfaces;

public interface ILivroRepository
{
    Task<List<Livro>> ObterTodosAsync(string? filtro = null);
    Task<Livro?> ObterPorIdAsync(int id);
    Task AdicionarAsync(Livro livro);
    Task AtualizarAsync(Livro livro);
    Task<bool> TentarReservarExemplarAsync(int idLivro);
    Task LiberarExemplarAsync(int idLivro);
    Task ExcluirAsync(Livro livro);
}
