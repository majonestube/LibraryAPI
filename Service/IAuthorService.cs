

using Library.Models.Entities;

public interface IAuthorService
{
  Task<List<AuthorDto>> GetAllAuthors();
  Task Save(AuthorDto author);
  Task<bool> DeleteAuthor(int id);
}