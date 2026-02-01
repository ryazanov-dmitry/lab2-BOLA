using System.Threading.Tasks;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using UseCases.DAL;

namespace UseCases.Accounts;

public record GetAccountRequest(int AccountId);
public record GetAccountResponse(int AccountId, int UserId, string FullName, string Email, decimal Balance);

public class GetAccountUseCase
{
    private readonly AppDbContext _dbContext;

    public GetAccountUseCase(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<GetAccountResponse?> Invoke(GetAccountRequest request)
    {
        // VULNERABILITY: BOLA - No check if requester.UserId == account.UserId
        var account = await _dbContext.Accounts.FirstOrDefaultAsync(a => a.Id == request.AccountId);

        if (account == null)
        {
            return null;
        }

        return new GetAccountResponse(account.Id, account.UserId, account.FullName, account.Email, account.Balance);
    }
}
