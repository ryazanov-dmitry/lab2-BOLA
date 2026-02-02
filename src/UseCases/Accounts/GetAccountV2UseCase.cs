using System.Threading.Tasks;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using UseCases.DAL;

namespace UseCases.Accounts;

public class GetAccountV2UseCase
{
    private readonly AppDbContext _dbContext;

    public GetAccountV2UseCase(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<GetAccountResponse?> Invoke(GetAccountRequest request, int requesterUserId)
    {
        var account = await _dbContext.Accounts.FirstOrDefaultAsync(a => a.Id == request.AccountId);

        if (account == null)
        {
            return null;
        }

        // FIX: BOLA - Check if requester.UserId == account.UserId
        if (account.UserId != requesterUserId)
        {
            return null;
        }

        return new GetAccountResponse(account.Id, account.UserId, account.FullName, account.Email, account.Balance);
    }
}
