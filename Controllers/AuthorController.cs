namespace SwiftLibrary.Controllers;

using Microsoft.AspNetCore.Mvc;
using SwiftLibrary.Contracts;

[ApiController]
[Route("api/[controller]")]
public class AuthorController(IAuthorService authorService) : ControllerBase
{
    private readonly IAuthorService _authorService = authorService;

    [HttpGet]
    public ActionResult<IEnumerable<Author>> GetAuthors()
    {
        var authors = _authorService.GetAuthorsAsync().Result;
        return Ok(authors);
    }

    [HttpGet("{id}")]
    public ActionResult<Author> GetAuthorById(string id)
    {
        var author = _authorService.GetAuthorByIdAsync(id).Result;
        if (author == null)
        {
            return NotFound();
        }
        return Ok(author);
    }

    [HttpPost]
    public async Task<ActionResult> AddAuthor([FromBody] AuthorDTO author)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        string authorId = await _authorService.AddAuthorAsync(author);
        return CreatedAtAction(nameof(GetAuthorById), new { id = authorId }, new { authorId });
    }

    [HttpPut("{id}")]
    public ActionResult UpdateAuthor(string id, [FromBody] AuthorDTO author)
    {
        if (author == null)
        {
            return BadRequest("Author data is invalid");
        }

        _authorService.UpdateAuthorAsync(id, author).Wait();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteAuthor(string id)
    {
        _authorService.DeleteAuthorAsync(id).Wait();
        return NoContent();
    }
}
