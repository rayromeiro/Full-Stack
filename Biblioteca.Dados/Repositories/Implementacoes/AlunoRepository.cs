using Full_Stack_2.Data;
using Full_Stack_2.Models;
using Full_Stack_2.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Full_Stack_2.Repositories.Implementacoes;

public class AlunoRepository(BibliotecaContext context) : IAlunoRepository
{
    public Task<List<Aluno>> ObterTodosAsync() => context.Alunos.AsNoTracking().OrderBy(a => a.Nome).ToListAsync();
    public Task<Aluno?> ObterPorIdAsync(int id) => context.Alunos.FindAsync(id).AsTask();

    public async Task AdicionarAsync(Aluno aluno)
    {
        context.Alunos.Add(aluno);
        await context.SaveChangesAsync();
    }

    public async Task AtualizarAsync(Aluno aluno)
    {
        // Copia os valores para a entidade já rastreada, evitando conflito de instâncias
        var atual = await context.Alunos.FindAsync(aluno.Id)
            ?? throw new InvalidOperationException("Registro não encontrado.");
        context.Entry(atual).CurrentValues.SetValues(aluno);
        await context.SaveChangesAsync();
    }

    public async Task ExcluirAsync(Aluno aluno)
    {
        context.Alunos.Remove(aluno);
        await context.SaveChangesAsync();
    }
}
