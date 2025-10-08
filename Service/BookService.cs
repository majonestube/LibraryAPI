using Library.Data;
using Library.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace Library.Services;

public class BookService : IBookService
{
    private readonly LibraryDbContext _db;

    public BookService(LibraryDbContext db)
    {
        _db = db;
    }

    public async Task<List<Book>> GetAllBooks()
    {
        return await _db.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .ToListAsync();
    }

    public List<Book> GetBooksByAuthor(int authorId)
    {
        return _db.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .Where(b => b.AuthorId == authorId)
            .ToList();
    }

    public List<Book> GetBooksByCategory(int categoryId)
    {
        return _db.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .Where(b => b.CategoryId == categoryId)
            .ToList();
    }

    public Book? GetBookById(int id)
    {
        return _db.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .FirstOrDefault(b => b.BookId == id);
    }

    public Book AddBook(Book book)
    {
        _db.Books.Add(book);
        _db.SaveChanges();
        return book;
    }

    public bool DeleteBook(int id)
    {
        var book = _db.Books.Find(id);
        if (book == null) return false;

        _db.Books.Remove(book);
        _db.SaveChanges();
        return true;
    }
}