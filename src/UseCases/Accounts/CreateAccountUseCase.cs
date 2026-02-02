using System.Threading.Tasks;
using Core.Entities;
using UseCases.DAL;

namespace UseCases.Accounts;

public record CreateAccountRequest(string Username, string Password);
public record CreateAccountResponse(int AccountId);

public class CreateAccountUseCase
{
    private readonly AppDbContext _dbContext;

    public CreateAccountUseCase(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<CreateAccountResponse> Invoke(CreateAccountRequest request)
    {
        // 1. Create User
        var user = new User(request.Username, request.Password);
        _dbContext.Users.Add(user);
        await _dbContext.SaveChangesAsync();

        // 2. Create Account for User
        // Defaulting profile data for simplicity
        var account = new Account(user.Id, request.Username, $"{request.Username}@example.com", 100); 
        _dbContext.Accounts.Add(account);
        await _dbContext.SaveChangesAsync();

        // 3. Create Random Transactions
        var random = new System.Random();
        for (int i = 0; i < 5; i++)
        {
            var amount = random.Next(-100, 100);
            var transaction = new Transaction(account.Id, amount, $"Transaction {System.Guid.NewGuid().ToString().Substring(0, 8)}");
            _dbContext.Transactions.Add(transaction);
        }
        await _dbContext.SaveChangesAsync();


        return new CreateAccountResponse(account.Id);
    }
}
