namespace SwiftLibrary.Contracts;

using SwiftLibrary.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
public interface IAuthorService
{
    public Task<IEnumerable<Author>> GetAuthorsAsync();
    public Task<Author> GetAuthorByIdAsync(string id);
    public Task<string> AddAuthorAsync(AuthorDTO author);
    public Task UpdateAuthorAsync(string id, AuthorDTO author);
    public Task DeleteAuthorAsync(string id);
}