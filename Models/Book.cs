using System.ComponentModel.DataAnnotations;

namespace AdvancedLibraryManagementSystem.Models;

public class Book
{
    public int Id { get; set; }

    [Required, StringLength(160)]
    public string Title { get; set; } = string.Empty;

    [Range(1450, 2200)]
    public int PublishedYear { get; set; }

    [Range(0.0, 10000.0)]
    public decimal Price { get; set; }

    public int AuthorId { get; set; }
    public Author? Author { get; set; }

    public ICollection<BookGenre> BookGenres { get; set; } = new List<BookGenre>();
}
