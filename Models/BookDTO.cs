using System.ComponentModel.DataAnnotations;

namespace SwiftLibrary.Models;

public class BookDTO
{
    [Required]
    [StringLength(100)]
    public string Title { get; set; } = string.Empty;
    public string? AuthorID { get; set; } = null!;
    [Range(1000, 2100, ErrorMessage = "Year Published must be a valid year.")]
    public int? YearPublished { get; set; } = null;
    public List<string> CategoriesIDs { get; set; } = new List<string>();
}