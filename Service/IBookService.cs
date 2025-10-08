using Library.Models.Entities;
using System.Collections.Generic;

namespace Library.Services;

public interface IBookService
{
    Task<List<BookOutputDto>> GetAllBooks();
    Task<List<BookOutputDto>> GetBooksByAuthor(int authorId);
    Task<List<BookOutputDto>> GetBooksByCategory(int categoryId);
    Task<BookOutputDto?> GetBookById(int id);
    Task Save(BookInputDto book);
    Task<bool> DeleteBook(int id);
}
