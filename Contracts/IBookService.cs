using SwiftLibrary.Models;

namespace SwiftLibrary.Contracts;

public interface IBookService
{
    public Task<IEnumerable<Book>> GetBooksAsync();
    public Task<IEnumerable<Book>> GetAvailableBooksAsync();
    public Task<IEnumerable<Book>> GetBooksByAuthorAsync(string author);
    public Task<IEnumerable<Book>> GetBooksByTitleAsync(string title);
    public Task<IEnumerable<Book>> GetBooksByYearAsync(int year);
    public Task<Book> GetBookByIdAsync(string id);
    public Task<string> AddBookAsync(BookDTO book);
    public Task UpdateBookAsync(string id, BookDTO book);
    public Task DeleteBookAsync(string id);
}