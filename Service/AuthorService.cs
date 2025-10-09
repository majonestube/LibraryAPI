

using Library.Data;
using Library.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

public class AuthorService(LibraryDbContext db) : IAuthorService
{
  private readonly LibraryDbContext _db = db;

  public async Task<List<AuthorDto>> GetAllAuthors()
  {
    var authors = await _db.Authors
      .Select(a => new AuthorDto
      {
        AuthorId = a.AuthorId,
        FirstName = a.FirstName,
        LastName = a.LastName
      })
      .ToListAsync();

    return authors;
  }

  public async Task Save(AuthorDto author)
  {
    var existingAuthor = await _db.Authors
      .FirstOrDefaultAsync(a => a.AuthorId == author.AuthorId);

    if (existingAuthor != null)
    {
      existingAuthor.FirstName = author.FirstName;
      existingAuthor.LastName = author.LastName;
    }
    else
    {
      var newAuthor = new Author
      {
        FirstName = author.FirstName,
        LastName = author.LastName
      };
      _db.Authors.Add(newAuthor);
    }

    await _db.SaveChangesAsync();
  }

  public async Task<bool> DeleteAuthor(int id)
  {
    var author = await _db.Authors.FindAsync(id);
    if (author == null)
      return false;

    _db.Authors.Remove(author);
    await _db.SaveChangesAsync();
    return true;
  }

}