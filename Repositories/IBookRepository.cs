using AdvancedLibraryManagementSystem.Models;

namespace AdvancedLibraryManagementSystem.Repositories;

public record PagedResult<T>(IReadOnlyList<T> Items, int TotalCount, int Page, int PageSize);

public interface IBookRepository : IGenericRepository<Book>
{
    Task<PagedResult<Book>> GetPagedAsync(string? search, int? authorId, int? genreId, string? sortBy, int page, int pageSize);
    Task<Book?> GetDetailsByIdAsync(int id);
    Task UpdateBookGenresAsync(Book book, IEnumerable<int> genreIds);
}
