namespace LibraryAPI.Answer;

public class AccountInfo
{
    public string Username { get; set; } = null!;
    public string Email { get; set; } = null!;
    public ICollection<string> Roles { get; set; }= new List<string>();
}