using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SwiftLibrary.Models;

public class Book
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string _id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public Author? Author { get; set; } = null!;
    public int? YearPublished { get; set; } = null;
    public bool IsAvailable { get; set; } = false;

    [BsonRepresentation(BsonType.String)]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [BsonRepresentation(BsonType.String)]
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [BsonRepresentation(BsonType.String)]
    public DateTime LastBorrowedAt { get; set; } = DateTime.MinValue;
    public List<Category> Categories { get; set; } = new List<Category>();

    public Book(string title, Author? author = null, int? yearPublished = null, List<Category>? categories = null)
    {
        Title = title;
        Author = author;
        YearPublished = yearPublished;
        IsAvailable = true;
        if (categories != null)
        {
            Categories = categories;
        }
    }
}