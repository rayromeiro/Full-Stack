using AutoMapper;
using Full_Stack_2.Data;
using Full_Stack_2.Models;
using Full_Stack_2.Models.ViewModels;
using Full_Stack_2.Repositories.Interfaces;
using Full_Stack_2.Services.Interfaces;

namespace Full_Stack_2.Services.Implementacoes;

public class EmprestimoService(
    IEmprestimoRepository emprestimoRepository,
    IAlunoRepository alunoRepository,
    ILivroRepository livroRepository,
    BibliotecaContext context,
    IMapper mapper) : IEmprestimoService
{
    public async Task<List<EmprestimoViewModel>> ObterTodosAsync() =>
        mapper.Map<List<EmprestimoViewModel>>(await emprestimoRepository.ObterTodosAsync());

    public async Task<EmprestimoViewModel> PrepararNovoAsync(int? livroSelecionadoId = null)
    {
        var viewModel = new EmprestimoViewModel();
        await CarregarOpcoesAsync(viewModel, livroSelecionadoId);
        return viewModel;
    }

    public async Task<EmprestimoViewModel?> ObterPorIdAsync(int id) =>
        mapper.Map<EmprestimoViewModel?>(await emprestimoRepository.ObterPorIdAsync(id));

    public async Task RealizarAsync(EmprestimoViewModel viewModel)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();

        if (await alunoRepository.ObterPorIdAsync(viewModel.IdAluno) is null)
            throw new InvalidOperationException("O aluno selecionado não foi encontrado.");

        if (!await livroRepository.TentarReservarExemplarAsync(viewModel.IdLivro))
        {
            if (await livroRepository.ObterPorIdAsync(viewModel.IdLivro) is null)
                throw new InvalidOperationException("O livro selecionado não foi encontrado.");

            throw new InvalidOperationException("Este livro não possui exemplares disponíveis para empréstimo.");
        }

        var emprestimo = mapper.Map<Emprestimo>(viewModel);
        emprestimo.DataEmprestimo = DateTime.Today;
        emprestimo.DataDevolucao = null;
        await emprestimoRepository.AdicionarAsync(emprestimo);
        await transaction.CommitAsync();
    }

    public async Task AtualizarAsync(EmprestimoViewModel viewModel)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();
        var emprestimo = await emprestimoRepository.ObterPorIdAsync(viewModel.Id)
            ?? throw new InvalidOperationException("O empréstimo selecionado não foi encontrado.");

        if (emprestimo.DataDevolucao is not null)
            throw new InvalidOperationException("Não é possível editar um empréstimo já devolvido.");

        if (await alunoRepository.ObterPorIdAsync(viewModel.IdAluno) is null)
            throw new InvalidOperationException("O aluno selecionado não foi encontrado.");

        if (viewModel.IdLivro != emprestimo.IdLivro)
        {
            if (!await livroRepository.TentarReservarExemplarAsync(viewModel.IdLivro))
            {
                if (await livroRepository.ObterPorIdAsync(viewModel.IdLivro) is null)
                    throw new InvalidOperationException("O livro selecionado não foi encontrado.");

                throw new InvalidOperationException("Este livro não possui exemplares disponíveis para empréstimo.");
            }

            await livroRepository.LiberarExemplarAsync(emprestimo.IdLivro);
        }

        emprestimo.IdAluno = viewModel.IdAluno;
        emprestimo.IdLivro = viewModel.IdLivro;
        emprestimo.DataEmprestimo = viewModel.DataEmprestimo;
        if (!await emprestimoRepository.AtualizarAsync(emprestimo))
            throw new InvalidOperationException("Não foi possível editar um empréstimo já devolvido.");

        await transaction.CommitAsync();
    }

    public async Task<bool> DevolverAsync(int id)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();
        var emprestimo = await emprestimoRepository.ObterPorIdAsync(id);
        if (emprestimo is null) return false;
        if (emprestimo.DataDevolucao is not null)
            throw new InvalidOperationException("Este empréstimo já foi devolvido.");

        if (!await emprestimoRepository.RegistrarDevolucaoAsync(id, DateTime.Today))
            throw new InvalidOperationException("Este empréstimo já foi devolvido.");

        await livroRepository.LiberarExemplarAsync(emprestimo.IdLivro);
        await transaction.CommitAsync();
        return true;
    }

    public async Task<bool> ExcluirAsync(int id)
    {
        await using var transaction = await context.Database.BeginTransactionAsync();
        var emprestimo = await emprestimoRepository.ObterPorIdAsync(id);
        if (emprestimo is null) return false;

        if (!await emprestimoRepository.ExcluirAsync(emprestimo)) return false;

        if (emprestimo.DataDevolucao is null)
            await livroRepository.LiberarExemplarAsync(emprestimo.IdLivro);

        await transaction.CommitAsync();
        return true;
    }

    private async Task CarregarOpcoesAsync(EmprestimoViewModel viewModel, int? livroSelecionadoId = null)
    {
        viewModel.Alunos = (await alunoRepository.ObterTodosAsync())
            .Select(a => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem(a.Nome, a.Id.ToString()));
        viewModel.Livros = (await livroRepository.ObterTodosAsync())
            .Where(l => l.QuantidadeDisponivel > 0 || l.Id == livroSelecionadoId)
            .Select(l => new Microsoft.AspNetCore.Mvc.Rendering.SelectListItem($"{l.Titulo} ({l.QuantidadeDisponivel} disponíveis)", l.Id.ToString()));
    }
}
