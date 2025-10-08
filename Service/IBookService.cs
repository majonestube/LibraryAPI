using Library.Models.Entities;
using System.Collections.Generic;

namespace Library.Services;

public interface IBookService
{
    Task<List<Book>> GetAllBooks();
    List<Book> GetBooksByAuthor(int authorId);
    List<Book> GetBooksByCategory(int categoryId);
    Book? GetBookById(int id);
    Book AddBook(Book book);
    bool DeleteBook(int id);
}
