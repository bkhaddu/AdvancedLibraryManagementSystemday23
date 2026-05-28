using AdvancedLibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace AdvancedLibraryManagementSystem.Data;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Genre> Genres => Set<Genre>();
    public DbSet<BookGenre> BookGenres => Set<BookGenre>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<BookGenre>()
            .HasKey(bg => new { bg.BookId, bg.GenreId });

        modelBuilder.Entity<BookGenre>()
            .HasOne(bg => bg.Book)
            .WithMany(b => b.BookGenres)
            .HasForeignKey(bg => bg.BookId);

        modelBuilder.Entity<BookGenre>()
            .HasOne(bg => bg.Genre)
            .WithMany(g => g.BookGenres)
            .HasForeignKey(bg => bg.GenreId);

        modelBuilder.Entity<Author>().HasData(
            new Author { Id = 1, Name = "Robert C. Martin" },
            new Author { Id = 2, Name = "Martin Fowler" }
        );

        modelBuilder.Entity<Genre>().HasData(
            new Genre { Id = 1, Name = "Software Engineering" },
            new Genre { Id = 2, Name = "Architecture" },
            new Genre { Id = 3, Name = "Refactoring" }
        );

        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "Clean Code", PublishedYear = 2008, Price = 45, AuthorId = 1 },
            new Book { Id = 2, Title = "Refactoring", PublishedYear = 2018, Price = 55, AuthorId = 2 }
        );

        modelBuilder.Entity<BookGenre>().HasData(
            new BookGenre { BookId = 1, GenreId = 1 },
            new BookGenre { BookId = 1, GenreId = 2 },
            new BookGenre { BookId = 2, GenreId = 1 },
            new BookGenre { BookId = 2, GenreId = 3 }
        );
    }
}
