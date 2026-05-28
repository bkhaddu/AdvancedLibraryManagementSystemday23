using AdvancedLibraryManagementSystem.Data;
using AdvancedLibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace AdvancedLibraryManagementSystem.Repositories;

public class BookRepository : GenericRepository<Book>, IBookRepository
{
    public BookRepository(LibraryDbContext context) : base(context)
    {
    }

    public async Task<PagedResult<Book>> GetPagedAsync(string? search, int? authorId, int? genreId, string? sortBy, int page, int pageSize)
    {
        IQueryable<Book> query = Context.Books
            .AsNoTracking()
            .Include(b => b.Author)
            .Include(b => b.BookGenres)
            .ThenInclude(bg => bg.Genre);

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(b => b.Title.Contains(search));
        }

        if (authorId.HasValue)
        {
            query = query.Where(b => b.AuthorId == authorId.Value);
        }

        if (genreId.HasValue)
        {
            query = query.Where(b => b.BookGenres.Any(bg => bg.GenreId == genreId.Value));
        }

        query = sortBy?.ToLowerInvariant() switch
        {
            "year" => query.OrderByDescending(b => b.PublishedYear),
            "price" => query.OrderByDescending(b => b.Price),
            _ => query.OrderBy(b => b.Title)
        };

        var total = await query.CountAsync();
        var items = await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return new PagedResult<Book>(items, total, page, pageSize);
    }

    public async Task<Book?> GetDetailsByIdAsync(int id)
    {
        return await Context.Books
            .Include(b => b.Author)
            .Include(b => b.BookGenres)
            .ThenInclude(bg => bg.Genre)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public override async Task<Book?> GetByIdAsync(int id)
    {
        return await Context.Books
            .Include(b => b.BookGenres)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task UpdateBookGenresAsync(Book book, IEnumerable<int> genreIds)
    {
        var existing = book.BookGenres.Select(bg => bg.GenreId).ToHashSet();
        var incoming = genreIds.ToHashSet();

        var toRemove = book.BookGenres.Where(bg => !incoming.Contains(bg.GenreId)).ToList();
        foreach (var item in toRemove)
        {
            book.BookGenres.Remove(item);
        }

        var toAdd = incoming.Where(id => !existing.Contains(id));
        foreach (var id in toAdd)
        {
            book.BookGenres.Add(new BookGenre { BookId = book.Id, GenreId = id });
        }

        await Task.CompletedTask;
    }
}
