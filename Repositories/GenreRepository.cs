using AdvancedLibraryManagementSystem.Data;
using AdvancedLibraryManagementSystem.Models;

namespace AdvancedLibraryManagementSystem.Repositories;

public class GenreRepository : GenericRepository<Genre>, IGenreRepository
{
    public GenreRepository(LibraryDbContext context) : base(context)
    {
    }
}
