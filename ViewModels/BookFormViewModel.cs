using System.ComponentModel.DataAnnotations;
using AdvancedLibraryManagementSystem.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AdvancedLibraryManagementSystem.ViewModels;

public class BookFormViewModel
{
    public int Id { get; set; }

    [Required, StringLength(160)]
    public string Title { get; set; } = string.Empty;

    [Range(1450, 2200)]
    public int PublishedYear { get; set; }

    [Range(0.0, 10000.0)]
    public decimal Price { get; set; }

    [Required]
    public int AuthorId { get; set; }

    public List<int> GenreIds { get; set; } = new();

    public IReadOnlyList<SelectListItem> Authors { get; set; } = Array.Empty<SelectListItem>();
    public IReadOnlyList<SelectListItem> Genres { get; set; } = Array.Empty<SelectListItem>();

    public static BookFormViewModel FromBook(Book book)
    {
        return new BookFormViewModel
        {
            Id = book.Id,
            Title = book.Title,
            PublishedYear = book.PublishedYear,
            Price = book.Price,
            AuthorId = book.AuthorId,
            GenreIds = book.BookGenres.Select(bg => bg.GenreId).ToList()
        };
    }
}
