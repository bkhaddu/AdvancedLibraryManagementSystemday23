using AdvancedLibraryManagementSystem.Models;
using AdvancedLibraryManagementSystem.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace AdvancedLibraryManagementSystem.Controllers;

public class AuthorsController : Controller
{
    private readonly IAuthorRepository _repository;

    public AuthorsController(IAuthorRepository repository)
    {
        _repository = repository;
    }

    public async Task<IActionResult> Index() => View(await _repository.GetAllAsync());

    public IActionResult Create() => View(new Author());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Author author)
    {
        if (!ModelState.IsValid) return View(author);
        await _repository.AddAsync(author);
        await _repository.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var author = await _repository.GetByIdAsync(id);
        return author is null ? NotFound() : View(author);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Author author)
    {
        if (id != author.Id) return NotFound();
        if (!ModelState.IsValid) return View(author);
        _repository.Update(author);
        await _repository.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var author = await _repository.GetByIdAsync(id);
        if (author is null) return NotFound();
        _repository.Delete(author);
        await _repository.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
