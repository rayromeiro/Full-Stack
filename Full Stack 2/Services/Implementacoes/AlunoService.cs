using AutoMapper;
using Full_Stack_2.Models;
using Full_Stack_2.Models.ViewModels;
using Full_Stack_2.Repositories.Interfaces;
using Full_Stack_2.Services.Interfaces;

namespace Full_Stack_2.Services.Implementacoes;

public class AlunoService(
    IAlunoRepository repository,
    IEmprestimoRepository emprestimoRepository,
    IMapper mapper) : IAlunoService
{
    public async Task<List<AlunoViewModel>> ObterTodosAsync() =>
        mapper.Map<List<AlunoViewModel>>(await repository.ObterTodosAsync());

    public async Task<AlunoViewModel?> ObterPorIdAsync(int id) =>
        mapper.Map<AlunoViewModel?>(await repository.ObterPorIdAsync(id));

    public async Task SalvarAsync(AlunoViewModel viewModel)
    {
        var aluno = mapper.Map<Aluno>(viewModel);
        if (aluno.Id == 0)
            await repository.AdicionarAsync(aluno);
        else
            await repository.AtualizarAsync(aluno);
    }

    public async Task<bool> ExcluirAsync(int id)
    {
        var aluno = await repository.ObterPorIdAsync(id);
        if (aluno is null) return false;

        var emprestimos = await emprestimoRepository.ObterTodosAsync();
        if (emprestimos.Any(e => e.IdAluno == id && e.DataDevolucao == null))
            throw new InvalidOperationException("Não é possível excluir o aluno com empréstimo ativo.");

        await repository.ExcluirAsync(aluno);
        return true;
    }
}
