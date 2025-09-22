using System.ComponentModel.DataAnnotations;

namespace LibraryAPI.Answer;

public class Book
{
    [Required]
    public string Name { get; set; } = string.Empty;
    [Required]
    public string Author { get; set; } = string.Empty;
    [Required]
    public string Genre { get; set; } = string.Empty;
    [Required]
    public int Pages { get; set; }
}