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

        return new CreateAccountResponse(account.Id);
    }
}
