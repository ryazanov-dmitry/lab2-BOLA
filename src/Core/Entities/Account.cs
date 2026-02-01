namespace Core.Entities;

public class Account
{
    public int Id { get; private set; }
    public int UserId { get; private set; }
    public string FullName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public decimal Balance { get; private set; }

    private Account() { }

    public Account(int userId, string fullName, string email, decimal balance)
    {
        UserId = userId;
        FullName = fullName;
        Email = email;
        Balance = balance;
    }
}
