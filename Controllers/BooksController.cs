using AdvancedLibraryManagementSystem.Models;
using AdvancedLibraryManagementSystem.Repositories;
using AdvancedLibraryManagementSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AdvancedLibraryManagementSystem.Controllers;

public class BooksController : Controller
{
    private readonly IBookRepository _bookRepository;
    private readonly IAuthorRepository _authorRepository;
    private readonly IGenreRepository _genreRepository;
    private readonly ILogger<BooksController> _logger;

    public BooksController(IBookRepository bookRepository, IAuthorRepository authorRepository, IGenreRepository genreRepository, ILogger<BooksController> logger)
    {
        _bookRepository = bookRepository;
        _authorRepository = authorRepository;
        _genreRepository = genreRepository;
        _logger = logger;
    }

    public async Task<IActionResult> Index(string? search, int? authorId, int? genreId, string? sortBy, int page = 1, int pageSize = 5)
    {
        var result = await _bookRepository.GetPagedAsync(search, authorId, genreId, sortBy, page, pageSize);
        ViewBag.Authors = await _authorRepository.GetAllAsync();
        ViewBag.Genres = await _genreRepository.GetAllAsync();
        ViewBag.Search = search;
        ViewBag.AuthorId = authorId;
        ViewBag.GenreId = genreId;
        ViewBag.SortBy = sortBy;
        return View(result);
    }

    public async Task<IActionResult> Details(int id)
    {
        var book = await _bookRepository.GetDetailsByIdAsync(id);
        if (book is null) return NotFound();
        return View(book);
    }

    [HttpGet]
    public async Task<IActionResult> CreateOrEdit(int? id)
    {
        var vm = id.HasValue ? await BuildFromExistingAsync(id.Value) : await BuildEmptyAsync();
        if (vm is null) return NotFound();
        return PartialView("_BookForm", vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateOrEdit(BookFormViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateLookupsAsync(model);
            return BadRequest(new { success = false, message = "Validation failed." });
        }

        try
        {
            if (model.Id == 0)
            {
                var book = new Book
                {
                    Title = model.Title,
                    PublishedYear = model.PublishedYear,
                    Price = model.Price,
                    AuthorId = model.AuthorId,
                    BookGenres = model.GenreIds.Select(g => new BookGenre { GenreId = g }).ToList()
                };
                await _bookRepository.AddAsync(book);
            }
            else
            {
                var existing = await _bookRepository.GetByIdAsync(model.Id);
                if (existing is null) return NotFound(new { success = false, message = "Book not found." });

                existing.Title = model.Title;
                existing.PublishedYear = model.PublishedYear;
                existing.Price = model.Price;
                existing.AuthorId = model.AuthorId;
                await _bookRepository.UpdateBookGenresAsync(existing, model.GenreIds);
                _bookRepository.Update(existing);
            }

            await _bookRepository.SaveChangesAsync();
            return Json(new { success = true, message = "Book saved successfully." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while saving book.");
            return StatusCode(500, new { success = false, message = "Unable to save book at the moment." });
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            var book = await _bookRepository.GetByIdAsync(id);
            if (book is null) return NotFound(new { success = false, message = "Book not found." });
            _bookRepository.Delete(book);
            await _bookRepository.SaveChangesAsync();
            return Json(new { success = true, message = "Book deleted." });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while deleting book {BookId}", id);
            return StatusCode(500, new { success = false, message = "Unable to delete book." });
        }
    }

    private async Task<BookFormViewModel?> BuildFromExistingAsync(int id)
    {
        var book = await _bookRepository.GetByIdAsync(id);
        if (book is null) return null;
        var vm = BookFormViewModel.FromBook(book);
        await PopulateLookupsAsync(vm);
        return vm;
    }

    private async Task<BookFormViewModel> BuildEmptyAsync()
    {
        var vm = new BookFormViewModel { PublishedYear = DateTime.UtcNow.Year };
        await PopulateLookupsAsync(vm);
        return vm;
    }

    private async Task PopulateLookupsAsync(BookFormViewModel vm)
    {
        vm.Authors = (await _authorRepository.GetAllAsync())
            .Select(a => new SelectListItem(a.Name, a.Id.ToString()))
            .ToList();

        vm.Genres = (await _genreRepository.GetAllAsync())
            .Select(g => new SelectListItem(g.Name, g.Id.ToString()))
            .ToList();
    }
}
