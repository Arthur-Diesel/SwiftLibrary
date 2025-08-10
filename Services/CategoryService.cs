namespace SwiftLibrary.Services;

using MongoDB.Driver;
using System.Collections.Generic;
using SwiftLibrary.Contracts;
using SwiftLibrary.Models;
using SwiftLibrary.Data;

public class CategoryService : ICategoryService
{
    private readonly IMongoCollection<Category> _categoriesCollection;
    
    public CategoryService(SwiftLibraryDBContext context)
    {
        _categoriesCollection = context.CategoriesCollection;
    }
    
    public async Task<IEnumerable<Category>> GetCategoriesAsync()
    {
        var cursor = await _categoriesCollection.FindAsync(category => true);
        return await cursor.ToListAsync();
    }

    public async Task<Category> GetCategoryByIdAsync(string id)
    {
        var cursor = await _categoriesCollection.FindAsync(category => category._id == id);
        return await cursor.FirstOrDefaultAsync();
    }

    public async Task<string> AddCategoryAsync(CategoryDTO category)
    {
        var newCategory = new Category(category.Name);
        await _categoriesCollection.InsertOneAsync(newCategory);
        return newCategory._id;
    }

    public async Task UpdateCategoryAsync(string id, CategoryDTO category)
    {
        var updatedCategory = new Category(category.Name)
        {
            _id = id
        };
        await _categoriesCollection.ReplaceOneAsync(c => c._id == id, updatedCategory);
    }

    public async Task DeleteCategoryAsync(string id)
    {
        await _categoriesCollection.DeleteOneAsync(c => c._id == id);
    }
}