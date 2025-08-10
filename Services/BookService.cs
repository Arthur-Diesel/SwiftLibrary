namespace SwiftLibrary.Services;

using SwiftLibrary.Data;
using SwiftLibrary.Models;
using MongoDB.Driver;
using System.Collections.Generic;
using SwiftLibrary.Contracts;

public class BookService : IBookService
{
    private readonly IMongoCollection<Book> _booksCollection;
    private readonly IMongoCollection<Author> _authorsCollection;
    private readonly IMongoCollection<Category> _categoriesCollection;

    public BookService(SwiftLibraryDBContext context)
    {
        _authorsCollection = context.AuthorsCollection;
        _booksCollection = context.BooksCollection;
        _categoriesCollection = context.CategoriesCollection;
    }

    public async Task<IEnumerable<Book>> GetBooksAsync()
    {
        var cursor = await _booksCollection.FindAsync(book => true);
        return await cursor.ToListAsync();
    }

    public async Task<IEnumerable<Book>> GetAvailableBooksAsync()
    {
        var cursor = await _booksCollection.FindAsync(book => book.IsAvailable);
        return await cursor.ToListAsync();
    }

    public async Task<IEnumerable<Book>> GetBooksByAuthorAsync(string author)
    {
        var cursor = await _booksCollection.FindAsync(book => book.Author != null && book.Author.Name.Contains(author));
        return await cursor.ToListAsync();
    }

    public async Task<IEnumerable<Book>> GetBooksByTitleAsync(string title)
    {
        var cursor = await _booksCollection.FindAsync(book => book.Title.Contains(title));
        return await cursor.ToListAsync();
    }

    public async Task<IEnumerable<Book>> GetBooksByYearAsync(int year)
    {
        var cursor = await _booksCollection.FindAsync(book => book.YearPublished == year);
        return await cursor.ToListAsync();
    }

    public async Task<Book> GetBookByIdAsync(string id)
    {
        var cursor = await _booksCollection.FindAsync(book => book._id == id);
        return await cursor.FirstOrDefaultAsync();
    }

    public async Task<string> AddBookAsync(BookDTO book)
    {
        var author = await _authorsCollection.Find(a => a._id == book.AuthorID).FirstOrDefaultAsync();
        var categories = await _categoriesCollection.Find(c => book.CategoriesIDs != null && c._id != null && book.CategoriesIDs.Contains(c._id)).ToListAsync();

        var newBook = new Book(book.Title, author, book.YearPublished, categories);
        await _booksCollection.InsertOneAsync(newBook);
        return newBook._id;
    }

    public async Task UpdateBookAsync(string id, BookDTO book)
    {
        var author = await _authorsCollection.Find(a => a._id == book.AuthorID).FirstOrDefaultAsync();
        var categories = await _categoriesCollection.Find(c => book.CategoriesIDs != null && c._id != null && book.CategoriesIDs.Contains(c._id)).ToListAsync();

        var updatedBook = new Book(book.Title, author, book.YearPublished, categories)
        {
            _id = id
        };
        await _booksCollection.ReplaceOneAsync(b => b._id == id, updatedBook);
    }

    public async Task DeleteBookAsync(string id)
    {
        await _booksCollection.DeleteOneAsync(book => book._id == id);
    }
}