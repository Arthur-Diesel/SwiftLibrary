using MongoDB.Driver;
using SwiftLibrary.Models;
using SwiftLibrary.Settings;

namespace SwiftLibrary.Data;

public class SwiftLibraryDBContext
{
    private readonly IMongoCollection<Book> _booksCollection;
    private readonly IMongoCollection<Category> _categoriesCollection;
    private readonly IMongoCollection<Author> _authorsCollection;

    public virtual IMongoCollection<Book> BooksCollection { get { return _booksCollection; } }
    public virtual IMongoCollection<Category> CategoriesCollection { get { return _categoriesCollection; } }
    public virtual IMongoCollection<Author> AuthorsCollection { get { return _authorsCollection; } }

    public SwiftLibraryDBContext(SwiftLibraryDBSettings settings)
    {
        var mongoClientSettings = MongoClientSettings.FromConnectionString(settings.ConnectionString);
        var client = new MongoClient(mongoClientSettings);
        var database = client.GetDatabase("SwiftLibrary");

        _booksCollection = database.GetCollection<Book>("books");
        _categoriesCollection = database.GetCollection<Category>("categories");
        _authorsCollection = database.GetCollection<Author>("authors");
    }
}