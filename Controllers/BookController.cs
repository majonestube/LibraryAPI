using Library.Services;
using Library.Models.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Library.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookController : ControllerBase
{
    private readonly IBookService _bookService;

    public BookController(IBookService bookService)
    {
        _bookService = bookService;
    }

    [HttpGet]
    public IActionResult GetBooks() => Ok(_bookService.GetAllBooks());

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