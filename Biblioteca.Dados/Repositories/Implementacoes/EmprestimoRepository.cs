using Full_Stack_2.Data;
using Full_Stack_2.Models;
using Full_Stack_2.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Full_Stack_2.Repositories.Implementacoes;

public class EmprestimoRepository(BibliotecaContext context) : IEmprestimoRepository
{
    public Task<List<Emprestimo>> ObterTodosAsync() => context.Emprestimos
        .AsNoTracking()
        .Include(e => e.Aluno)
        .Include(e => e.Livro)
        .OrderByDescending(e => e.DataEmprestimo)
        .ToListAsync();

    public Task<Emprestimo?> ObterPorIdAsync(int id) => context.Emprestimos
        .Include(e => e.Aluno)
        .Include(e => e.Livro)
        .FirstOrDefaultAsync(e => e.Id == id);

    public async Task AdicionarAsync(Emprestimo emprestimo)
    {
        context.Emprestimos.Add(emprestimo);
        await context.SaveChangesAsync();
    }

    public async Task<bool> AtualizarAsync(Emprestimo emprestimo)
    {
        var linhasAfetadas = await context.Emprestimos
            .Where(e => e.Id == emprestimo.Id && e.DataDevolucao == null)
            .ExecuteUpdateAsync(operacao => operacao
                .SetProperty(e => e.IdAluno, emprestimo.IdAluno)
                .SetProperty(e => e.IdLivro, emprestimo.IdLivro)
                .SetProperty(e => e.DataEmprestimo, emprestimo.DataEmprestimo));

        return linhasAfetadas == 1;
    }

    public async Task<bool> RegistrarDevolucaoAsync(int id, DateTime dataDevolucao)
    {
        var linhasAfetadas = await context.Emprestimos
            .Where(e => e.Id == id && e.DataDevolucao == null)
            .ExecuteUpdateAsync(operacao => operacao
                .SetProperty(e => e.DataDevolucao, dataDevolucao));

        return linhasAfetadas == 1;
    }

    public async Task<bool> ExcluirAsync(Emprestimo emprestimo)
    {
        var linhasAfetadas = await context.Emprestimos
            .Where(e => e.Id == emprestimo.Id && e.DataDevolucao == emprestimo.DataDevolucao)
            .ExecuteDeleteAsync();

        return linhasAfetadas == 1;
    }
}
