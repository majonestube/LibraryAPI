using Library.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Data;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
        : base(options)
    {
    }

    public DbSet<Book> Books { get; set; }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Category> Categories { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<Author>().ToTable("Authors");
        builder.Entity<Category>().ToTable("Categories");
        builder.Entity<Book>().ToTable("Books")
            .HasOne(b => b.Author)
            .WithMany(a => a.Books)
            .HasForeignKey(b => b.AuthorId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Entity<Book>()
            .HasOne(b => b.Category)
            .WithMany(a => a.Books)
            .HasForeignKey(b => b.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        // SEEDING AUTHORS
        builder.Entity<Author>().HasData(
            new Author { AuthorId = 1, FirstName = "Roald", LastName = "Dahl" },
            new Author { AuthorId = 2, FirstName = "Agatha", LastName = "Christie" },
            new Author { AuthorId = 3, FirstName = "Mindy", LastName = "Kaling" }
        );
        
        // SEEDING CATEGORIES
        builder.Entity<Category>().HasData(
            new Category { CategoryId = 1, CategoryName = "Crime" },
            new Category { CategoryId = 2, CategoryName = "Humour" },
            new Category { CategoryId = 3, CategoryName = "Children's books" }
        );
        
        // SEEDING BOOKS
        builder.Entity<Book>().HasData(
            new Book {BookId = 1, AuthorId = 1, CategoryId = 3, Title = "Charlie and the Chocolate Factory", Year = 1964, Description = "Chaos ensues when the whacky candy inventor Willy Wonka releases chocolate containing golden tickets to visit hos factory."},
            new Book {BookId = 2, AuthorId = 1, CategoryId = 3, Title = "BFG", Year = 1982, Description = "Ten year old Sofie is kidnapped by the Big Friendly Giant."},
            new Book {BookId = 3, AuthorId = 1, CategoryId = 3, Title = "Matilda", Year = 1988, Description = "Matilda is much smarter than her family and everyone around her. In addition, she has some special powers..."},
            new Book {BookId = 4, AuthorId = 1, CategoryId = 1, Title = "Lamb to the Slaughter", Year = 1953, Description = "Mary Maloney was waiting for her husband to come home from work. Now and again she would glance up at the clock, but without anxiety, merely to please herself."},
            
            new Book {BookId = 5, AuthorId = 2, CategoryId = 1, Title = "Murder on the Orient Express", Year = 1934, Description = "When a murder is committed on a stranded train, the suspect list becomes very limited."},
            new Book {BookId = 6, AuthorId = 2, CategoryId = 1, Title = "The Mysterious Affair at Styles", Year = 1920, Description = "Meet the extraordinary detective Hercule Poirot."},
            
            new Book {BookId = 7, AuthorId = 3, CategoryId = 2, Title = "Why Not Me?", Year = 2015, Description = "The book consists mainly of humorous observational essays based on Kaling's life."},
            new Book {BookId = 8, AuthorId = 3, CategoryId = 2, Title = "Is Everyone Hanging Out Without Me? (And Other Concerns)", Year = 2011, Description = "Mindy invites readers on a tour of her life and her unscientific observations on romance, friendship, and Hollywood."}
        );
    }
}