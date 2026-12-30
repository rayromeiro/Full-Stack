using Full_Stack_2.Models.ViewModels;
using Full_Stack_2.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Full_Stack_2.Controllers;

public class LivrosController(ILivroService service) : Controller
{
    public async Task<IActionResult> Index(string? filtro) => View(await service.ObterTodosAsync(filtro));

    public IActionResult Create() => View(new LivroViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LivroViewModel livro)
    {
        if (!ModelState.IsValid) return View(livro);
        try
        {
            await service.SalvarAsync(livro);
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Não foi possível salvar. Verifique se o valor de ISBN já está cadastrado.");
            return View(livro);
        }
        TempData["Sucesso"] = "Livro cadastrado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var livro = await service.ObterPorIdAsync(id);
        return livro is null ? NotFound() : View(livro);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, LivroViewModel livro)
    {
        if (id != livro.Id) return BadRequest();
        if (!ModelState.IsValid) return View(livro);
        if (await service.ObterPorIdAsync(id) is null) return NotFound();
        try
        {
            await service.SalvarAsync(livro);
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Não foi possível salvar. Verifique se o valor de ISBN já está cadastrado.");
            return View(livro);
        }
        TempData["Sucesso"] = "Livro atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var livro = await service.ObterPorIdAsync(id);
        return livro is null ? NotFound() : View(livro);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            if (!await service.ExcluirAsync(id)) return NotFound();
            TempData["Sucesso"] = "Livro excluído com sucesso.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Erro"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
