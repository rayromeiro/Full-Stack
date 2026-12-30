using Full_Stack_2.Models.ViewModels;
using Full_Stack_2.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Full_Stack_2.Controllers;

public class EmprestimosController(IEmprestimoService service) : Controller
{
    public async Task<IActionResult> Index() => View(await service.ObterTodosAsync());

    public async Task<IActionResult> Create() => View(await service.PrepararNovoAsync());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EmprestimoViewModel emprestimo)
    {
        if (!ModelState.IsValid)
        {
            await RecarregarOpcoesAsync(emprestimo);
            return View(emprestimo);
        }

        try
        {
            await service.RealizarAsync(emprestimo);
            TempData["Sucesso"] = "Empréstimo registrado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await RecarregarOpcoesAsync(emprestimo);
            return View(emprestimo);
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var emprestimo = await service.ObterPorIdAsync(id);
        if (emprestimo is null) return NotFound();
        if (emprestimo.DataDevolucao is not null) return BadRequest();

        await RecarregarOpcoesAsync(emprestimo);
        return View(emprestimo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EmprestimoViewModel emprestimo)
    {
        if (id != emprestimo.Id) return BadRequest();
        if (!ModelState.IsValid)
        {
            await RecarregarOpcoesAsync(emprestimo);
            return View(emprestimo);
        }

        try
        {
            await service.AtualizarAsync(emprestimo);
            TempData["Sucesso"] = "Empréstimo atualizado com sucesso.";
            return RedirectToAction(nameof(Index));
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await RecarregarOpcoesAsync(emprestimo);
            return View(emprestimo);
        }
    }

    public async Task<IActionResult> Delete(int id)
    {
        var emprestimo = await service.ObterPorIdAsync(id);
        return emprestimo is null ? NotFound() : View(emprestimo);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        if (!await service.ExcluirAsync(id)) return NotFound();
        TempData["Sucesso"] = "Empréstimo excluído com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Devolver(int id)
    {
        try
        {
            if (!await service.DevolverAsync(id)) return NotFound();
            TempData["Sucesso"] = "Devolução registrada com sucesso.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Erro"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }

    private async Task RecarregarOpcoesAsync(EmprestimoViewModel emprestimo)
    {
        var opcoes = await service.PrepararNovoAsync(emprestimo.IdLivro);
        emprestimo.Alunos = opcoes.Alunos;
        emprestimo.Livros = opcoes.Livros;
    }
}
