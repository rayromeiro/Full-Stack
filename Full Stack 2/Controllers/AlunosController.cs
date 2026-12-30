using Full_Stack_2.Models.ViewModels;
using Full_Stack_2.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Full_Stack_2.Controllers;

public class AlunosController(IAlunoService service) : Controller
{
    public async Task<IActionResult> Index() => View(await service.ObterTodosAsync());

    public IActionResult Create() => View(new AlunoViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AlunoViewModel aluno)
    {
        if (!ModelState.IsValid) return View(aluno);
        try
        {
            await service.SalvarAsync(aluno);
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Não foi possível salvar. Verifique se o valor de matrícula já está cadastrado.");
            return View(aluno);
        }
        TempData["Sucesso"] = "Aluno cadastrado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var aluno = await service.ObterPorIdAsync(id);
        return aluno is null ? NotFound() : View(aluno);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AlunoViewModel aluno)
    {
        if (id != aluno.Id) return BadRequest();
        if (!ModelState.IsValid) return View(aluno);
        if (await service.ObterPorIdAsync(id) is null) return NotFound();
        try
        {
            await service.SalvarAsync(aluno);
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError(string.Empty, "Não foi possível salvar. Verifique se o valor de matrícula já está cadastrado.");
            return View(aluno);
        }
        TempData["Sucesso"] = "Aluno atualizado com sucesso.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var aluno = await service.ObterPorIdAsync(id);
        return aluno is null ? NotFound() : View(aluno);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            if (!await service.ExcluirAsync(id)) return NotFound();
            TempData["Sucesso"] = "Aluno excluído com sucesso.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["Erro"] = ex.Message;
        }
        return RedirectToAction(nameof(Index));
    }
}
