namespace SwiftLibrary.Controllers;

using Microsoft.AspNetCore.Mvc;
using SwiftLibrary.Contracts;
using SwiftLibrary.Models;

[ApiController]
[Route("api/[controller]")]
public class CategoryController(ICategoryService categoryService) : ControllerBase
{
    private readonly ICategoryService _categoryService = categoryService;

    [HttpGet]
    public ActionResult<IEnumerable<Category>> GetCategories()
    {
        var categories = _categoryService.GetCategoriesAsync().Result;
        return Ok(categories);
    }

    [HttpGet("{id}")]
    public ActionResult<Category> GetCategoryById(string id)
    {
        var category = _categoryService.GetCategoryByIdAsync(id).Result;
        if (category == null)
        {
            return NotFound();
        }
        return Ok(category);
    }

    [HttpPost]
    public async Task<ActionResult> AddCategory([FromBody] CategoryDTO category)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        string categoryId = await _categoryService.AddCategoryAsync(category);
        return CreatedAtAction(nameof(GetCategoryById), new { id = categoryId }, new { categoryId });
    }

    [HttpPut("{id}")]
    public ActionResult UpdateCategory(string id, [FromBody] CategoryDTO category)
    {
        if (category == null)
        {
            return BadRequest("Category data is invalid");
        }

        _categoryService.UpdateCategoryAsync(id, category).Wait();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteCategory(string id)
    {
        _categoryService.DeleteCategoryAsync(id).Wait();
        return NoContent();
    }
}
