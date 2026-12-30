using Full_Stack_2.Data;
using Full_Stack_2.Models;
using Full_Stack_2.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Full_Stack_2.Repositories.Implementacoes;

public class LivroRepository(BibliotecaContext context) : ILivroRepository
{
    public Task<List<Livro>> ObterTodosAsync(string? filtro = null)
    {
        var consulta = context.Livros.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(filtro))
            consulta = consulta.Where(l => l.Titulo.Contains(filtro));
        return consulta.OrderBy(l => l.Titulo).ToListAsync();
    }

    public Task<Livro?> ObterPorIdAsync(int id) => context.Livros.FindAsync(id).AsTask();

    public async Task AdicionarAsync(Livro livro)
    {
        context.Livros.Add(livro);
        await context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Livro livro)
    {
        // Copia os valores para a entidade já rastreada, evitando conflito de instâncias
        var atual = await context.Livros.FindAsync(livro.Id)
            ?? throw new InvalidOperationException("Registro não encontrado.");
        context.Entry(atual).CurrentValues.SetValues(livro);
        await context.SaveChangesAsync();
    }

    public async Task<bool> TentarReservarExemplarAsync(int idLivro)
    {
        var linhasAfetadas = await context.Livros
            .Where(l => l.Id == idLivro && l.QuantidadeDisponivel > 0)
            .ExecuteUpdateAsync(operacao => operacao
                .SetProperty(l => l.QuantidadeDisponivel, l => l.QuantidadeDisponivel - 1));

        return linhasAfetadas == 1;
    }

    public async Task LiberarExemplarAsync(int idLivro)
    {
        var linhasAfetadas = await context.Livros
            .Where(l => l.Id == idLivro)
            .ExecuteUpdateAsync(operacao => operacao
                .SetProperty(l => l.QuantidadeDisponivel, l => l.QuantidadeDisponivel + 1));

        if (linhasAfetadas != 1)
            throw new InvalidOperationException("Não foi possível atualizar o estoque do livro.");
    }

    public async Task ExcluirAsync(Livro livro)
    {
        context.Livros.Remove(livro);
        await context.SaveChangesAsync();
    }
}
