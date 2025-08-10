using SwiftLibrary.Models;

namespace SwiftLibrary.Contracts;

public interface ICategoryService
{
    public Task<IEnumerable<Category>> GetCategoriesAsync();
    public Task<Category> GetCategoryByIdAsync(string id);
    public Task<string> AddCategoryAsync(CategoryDTO category);
    public Task UpdateCategoryAsync(string id, CategoryDTO category);
    public Task DeleteCategoryAsync(string id);
}