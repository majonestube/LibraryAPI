using Library.Services;
using Library.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using SQLitePCL;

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

            if (books.Count == 0)
                return NoContent();
            return Ok(books);
        }
        catch
        {
            return NotFound();
        }
    }

    [HttpGet("byauthor/{authorId}")]
    public async Task<IActionResult> GetBooksByAuthor(int authorId)
    {
        var books = await _bookService.GetBooksByAuthor(authorId);
        return books.Count != 0 ? Ok(books) : NotFound();
    }

    [HttpGet("bycategory/{categoryId}")]
    public async Task<IActionResult> GetBooksByCategory(int categoryId)
    {
        var books = await _bookService.GetBooksByCategory(categoryId);
        return books.Count != 0 ? Ok(books) : NotFound();
    }

    [HttpGet("{id}")]
    public IActionResult GetBook(int id)
    {
        var book = _bookService.GetBookById(id);
        return book != null ? Ok(book) : NotFound();
    }

    [HttpPost]
    public async Task<IActionResult> AddBook([FromBody] BookInputDto bookDto)
    {
        await _bookService.Save(bookDto);
        return Ok("Book created");
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateBook(int id, BookInputDto book)
    {
        if (id != book.BookId)
        {
            return BadRequest("Ids do not match");
        }

        await _bookService.Save(book);
    
        return Ok("Book updated");
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var success = await _bookService.DeleteBook(id);
        return success ? NoContent() : NotFound();
    }

    
}
