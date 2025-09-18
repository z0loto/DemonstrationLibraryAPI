namespace LibraryAPI.Models
{
    public class Book
    {
        public string Name { get; set; } = string.Empty;

        public string Author { get; set; } = string.Empty;

        public string Genre { get; set; } = string.Empty;

        public int Id { get; set; }
        public int Pages { get; set; }
    }
}
