using System.Threading.Tasks;
using Core.Entities;
using UseCases.DAL;

namespace UseCases.Accounts;

public record CreateAccountRequest(string Username, string Password, string FullName, string Email);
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
        var account = new Account(user.Id, request.FullName, request.Email, 100); // 100 bonus balance
        _dbContext.Accounts.Add(account);
        await _dbContext.SaveChangesAsync();

        return new CreateAccountResponse(account.Id);
    }
}
