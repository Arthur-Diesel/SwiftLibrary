namespace SwiftLibrary.Services;

using MongoDB.Driver;
using System.Collections.Generic;
using SwiftLibrary.Contracts;
using SwiftLibrary.Models;
using SwiftLibrary.Data;

public class AuthorService : IAuthorService
{
    private readonly IMongoCollection<Author> _authorsCollection;
    
    public AuthorService(SwiftLibraryDBContext context)
    {
        _authorsCollection = context.AuthorsCollection;
    }
    
    public async Task<IEnumerable<Author>> GetAuthorsAsync()
    {
        var cursor = await _authorsCollection.FindAsync(author => true);
        return await cursor.ToListAsync();
    }

    public async Task<Author> GetAuthorByIdAsync(string id)
    {
        var cursor = await _authorsCollection.FindAsync(author => author._id == id);
        return await cursor.FirstOrDefaultAsync();
    }

    public async Task<string> AddAuthorAsync(AuthorDTO author)
    {
        var newAuthor = new Author(author.Name, author.DateOfBirth);  
        await _authorsCollection.InsertOneAsync(newAuthor);
        return newAuthor._id;
    }

    public async Task UpdateAuthorAsync(string id, AuthorDTO author)
    {
        var updatedAuthor = new Author(author.Name, author.DateOfBirth)
        {
            _id = id
        };
        await _authorsCollection.ReplaceOneAsync(a => a._id == id, updatedAuthor);
    }

    public async Task DeleteAuthorAsync(string id)
    {
        await _authorsCollection.DeleteOneAsync(a => a._id == id);
    }
}