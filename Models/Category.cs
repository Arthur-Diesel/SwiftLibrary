using System.ComponentModel.DataAnnotations;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SwiftLibrary.Models;

public class Category(string name)
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string _id { get; set; } = string.Empty;

    [BsonRepresentation(BsonType.String)]
    public string Name { get; set; } = name;
}