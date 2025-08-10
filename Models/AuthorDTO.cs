using System.ComponentModel.DataAnnotations;
public class AuthorDTO
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [DataType(DataType.Date)]
    [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
    [Range(typeof(DateTime), "1900-01-01", "2100-12-31", ErrorMessage = "Date of Birth must be between 1900 and 2100.")]
    public DateTime? DateOfBirth { get; set; } = null;
}
