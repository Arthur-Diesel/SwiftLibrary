using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

public class Author
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string _id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.String)]
    public DateTime? DateOfBirth { get; set; } = DateTime.MinValue;
    public Author(string name, DateTime? dateOfBirth = null)
    {
        Name = name;
        DateOfBirth = dateOfBirth;
    }
}
