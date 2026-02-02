using System;

namespace Core.Entities;

public class Transaction
{
    public int Id { get; private set; }
    public int AccountId { get; private set; }
    public decimal Amount { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public DateTime Timestamp { get; private set; }

    private Transaction() { }

    public Transaction(int accountId, decimal amount, string description)
    {
        AccountId = accountId;
        Amount = amount;
        Description = description;
        Timestamp = DateTime.UtcNow;
    }
}
