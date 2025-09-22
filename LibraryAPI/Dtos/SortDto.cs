namespace LibraryAPI.Dtos;

public class SortDto
{
    public bool Descending { get; set; }
    public string SortAttribute { get; set; } = string.Empty;
    public string Genre { get;set; } = string.Empty;
    public string Author { get;set; } = string.Empty;
    public int Pages { get; set; } = 0;
}