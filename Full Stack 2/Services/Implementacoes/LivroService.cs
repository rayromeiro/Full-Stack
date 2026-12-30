using AutoMapper;
using Full_Stack_2.Models;
using Full_Stack_2.Models.ViewModels;
using Full_Stack_2.Repositories.Interfaces;
using Full_Stack_2.Services.Interfaces;

namespace Full_Stack_2.Services.Implementacoes;

public class LivroService(
    ILivroRepository repository,
    IEmprestimoRepository emprestimoRepository,
    IMapper mapper) : ILivroService
{
    public async Task<List<LivroViewModel>> ObterTodosAsync(string? filtro = null) =>
        mapper.Map<List<LivroViewModel>>(await repository.ObterTodosAsync(filtro));

    public async Task<LivroViewModel?> ObterPorIdAsync(int id) =>
        mapper.Map<LivroViewModel?>(await repository.ObterPorIdAsync(id));

    public async Task SalvarAsync(LivroViewModel viewModel)
    {
        var livro = mapper.Map<Livro>(viewModel);
        if (livro.Id == 0)
            await repository.AdicionarAsync(livro);
        else
            await repository.AtualizarAsync(livro);
    }

    public async Task<bool> ExcluirAsync(int id)
    {
        var livro = await repository.ObterPorIdAsync(id);
        if (livro is null) return false;

        var emprestimos = await emprestimoRepository.ObterTodosAsync();
        if (emprestimos.Any(e => e.IdLivro == id && e.DataDevolucao == null))
            throw new InvalidOperationException("Não é possível excluir o livro com empréstimo ativo.");

        await repository.ExcluirAsync(livro);
        return true;
    }
}
