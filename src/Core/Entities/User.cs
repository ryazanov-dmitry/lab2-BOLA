namespace Core.Entities;

public class User
{
    public int Id { get; private set; }
    public string Username { get; private set; } = string.Empty;
    public string Password { get; private set; } = string.Empty;

    private User() { }

    public User(string username, string password)
    {
        Username = username;
        Password = password;
    }
}
