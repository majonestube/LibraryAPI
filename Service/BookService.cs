using Library.Data;
using Library.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Services;

public class BookService(LibraryDbContext db) : IBookService
{
    private readonly LibraryDbContext _db = db;

    public async Task<List<BookOutputDto>> GetAllBooks()
    {
        var bookOutputDtos = await _db.Books
        .Include(b => b.Author)
        .Include(b => b.Category)
        .Select(b => new BookOutputDto
        {
            Title = b.Title,
            Description = b.Description,
            Year = b.Year,
            AuthorName = b.Author.FirstName + " " + b.Author.LastName,
            CategoryName = b.Category.CategoryName
        })
        .ToListAsync();

        return bookOutputDtos;
    }

    public async Task<List<BookOutputDto>> GetBooksByAuthor(int authorId)
    {
        var bookOutputDtos = await _db.Books
        .Include(b => b.Author)
        .Include(b => b.Category)
        .Where(b => b.AuthorId == authorId)
        .Select(b => new BookOutputDto
        {
            Title = b.Title,
            Description = b.Description,
            Year = b.Year,
            AuthorName = b.Author.FirstName + " " + b.Author.LastName,
            CategoryName = b.Category.CategoryName
        })
        .ToListAsync();

        return bookOutputDtos;
    }

    public async Task<List<BookOutputDto>> GetBooksByCategory(int categoryId)
    {
        var bookOutputDtos = await _db.Books
        .Include(b => b.Author)
        .Include(b => b.Category)
        .Where(b => b.CategoryId == categoryId)
        .Select(b => new BookOutputDto
        {
            Title = b.Title,
            Description = b.Description,
            Year = b.Year,
            AuthorName = b.Author.FirstName + " " + b.Author.LastName,
            CategoryName = b.Category.CategoryName
        })
        .ToListAsync();

        return bookOutputDtos;
    }

    public async Task<BookOutputDto> GetBookById(int id)
    {
        var bookDto = await _db.Books
            .Where(b => b.BookId == id)
            .Select(b => new BookOutputDto
            {
                Title = b.Title,
                Description = b.Description,
                Year = b.Year,
                AuthorName = b.Author.FirstName + " " + b.Author.LastName,
                CategoryName = b.Category.CategoryName
            })
            .FirstOrDefaultAsync();

        return bookDto;
    }

    public async Task Save(BookInputDto book)
    {
        var existingBook = await _db.Books
            .FirstOrDefaultAsync(b => b.BookId == book.BookId);

        if (existingBook != null)
        {
            existingBook.Title = book.Title;
            existingBook.Description = book.Description;
            existingBook.Year = book.Year;
            existingBook.CategoryId = book.CategoryId;
            existingBook.AuthorId = book.AuthorId;
        }
        else
        {
            var newBook = new Book
            {
                Title = book.Title,
                Description = book.Description,
                Year = book.Year,
                CategoryId = book.CategoryId,
                AuthorId = book.AuthorId
            };
            _db.Books.Add(newBook);
        }

        await _db.SaveChangesAsync();
    }

    public async Task<bool> DeleteBook(int id)
    {
        var book = await _db.Books.FindAsync(id);
        if (book == null)
            return false;

        _db.Books.Remove(book);
        await _db.SaveChangesAsync();

        return true;
    }

}