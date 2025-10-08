using Library.Services;
using Library.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Library.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookController(IBookService bookService) : ControllerBase
{
    private readonly IBookService _bookService = bookService;

    [HttpGet]
    public async Task<IActionResult> GetBooks()
    {
        try
        {
            var books = await _bookService.GetAllBooks();

            if (!books.Any())
                return NoContent();
            return Ok(books);
        }
        catch
        {
            return NotFound();
        }
    }

    [HttpGet("byauthor/{authorId}")]
    public IActionResult GetBooksByAuthor(int authorId)
    {
        var books = _bookService.GetBooksByAuthor(authorId);
        return books.Any() ? Ok(books) : NotFound();
    }

    [HttpGet("bycategory/{categoryId}")]
    public IActionResult GetBooksByCategory(int categoryId)
    {
        var books = _bookService.GetBooksByCategory(categoryId);
        return books.Any() ? Ok(books) : NotFound();
    }

    [HttpGet("{id}")]
    public IActionResult GetBook(int id)
    {
        var book = _bookService.GetBookById(id);
        return book != null ? Ok(book) : NotFound();
    }

    [HttpPost]
    public IActionResult AddBook([FromBody] Book book) => Ok(_bookService.AddBook(book));

    [HttpDelete("{id}")]
    public IActionResult DeleteBook(int id)
    {
        return _bookService.DeleteBook(id) ? NoContent() : NotFound();
    }
}