using Microsoft.AspNetCore.Mvc;

namespace Library.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorController(IAuthorService authorService) : ControllerBase
{
  private readonly IAuthorService _authorService = authorService;

  [HttpGet]
  public async Task<IActionResult> GetAuthors()
  {
    try
    {
      var authors = await _authorService.GetAllAuthors();

      if (authors.Count == 0)
        return NoContent();
      return Ok(authors);
    }
    catch
    {
      return NotFound();
    }
  }

  [HttpPost]
  public async Task<IActionResult> AddAuthor([FromBody] AuthorDto authorDto)
  {
    await _authorService.Save(authorDto);
    return Ok("Author created");
  }

  [HttpPut("{id:int}")]
  public async Task<IActionResult> UpdateAuthor(int id, AuthorDto authorDto)
  {
    if (id != authorDto.AuthorId)
    {
      return BadRequest("Ids do not match");
    }

    await _authorService.Save(authorDto);

    return Ok("Author updated");
  }

  [HttpDelete("{id:int}")]
  public async Task<IActionResult> DeleteAuthor(int id)
  {
    var success = await _authorService.DeleteAuthor(id);
    return success ? NoContent() : NotFound();
  }
}