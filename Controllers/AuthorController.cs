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
}