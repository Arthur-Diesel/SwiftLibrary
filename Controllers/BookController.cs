namespace SwiftLibrary.Controllers;

using Microsoft.AspNetCore.Mvc;
using SwiftLibrary.Models;
using SwiftLibrary.Contracts;

[ApiController]
[Route("api/[controller]")]
public class BookController(IBookService bookService) : ControllerBase
{
    private readonly IBookService _bookService = bookService;

    [HttpGet]
    public ActionResult<IEnumerable<Book>> GetBooks()
    {
        var books = _bookService.GetBooksAsync().Result;
        return Ok(books);
    }

    [HttpGet("{id}")]
    public ActionResult<Book> GetBookById(string id)
    {
        var book = _bookService.GetBookByIdAsync(id).Result;
        if (book == null)
        {
            return NotFound();
        }
        return Ok(book);
    }

    [HttpPost]
    public async Task<ActionResult> AddBook([FromBody] BookDTO book)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        string bookId = await _bookService.AddBookAsync(book);
        return CreatedAtAction(nameof(GetBookById), new { id = bookId }, new { bookId });
    }

    [HttpPut("{id}")]
    public ActionResult UpdateBook(string id, [FromBody] BookDTO book)
    {
        if (book == null)
        {
            return BadRequest("Book data is invalid");
        }

        _bookService.UpdateBookAsync(id, book).Wait();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteBook(string id)
    {
        _bookService.DeleteBookAsync(id).Wait();
        return NoContent();
    }

    [HttpGet("available")]
    public ActionResult<IEnumerable<Book>> GetAvailableBooks()
    {
        var books = _bookService.GetAvailableBooksAsync().Result;
        return Ok(books);
    }

    [HttpGet("author/{author}")]
    public ActionResult<IEnumerable<Book>> GetBooksByAuthor(string author)
    {
        var books = _bookService.GetBooksByAuthorAsync(author).Result;
        return Ok(books);
    }

    [HttpGet("title/{title}")]
    public ActionResult<IEnumerable<Book>> GetBooksByTitle(string title)
    {
        var books = _bookService.GetBooksByTitleAsync(title).Result;
        return Ok(books);
    }

    [HttpGet("year/{year}")]
    public ActionResult<IEnumerable<Book>> GetBooksByYear(int year)
    {
        var books = _bookService.GetBooksByYearAsync(year).Result;
        return Ok(books);
    }
}
