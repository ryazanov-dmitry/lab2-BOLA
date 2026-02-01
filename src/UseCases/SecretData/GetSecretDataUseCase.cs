using UseCases.DAL;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace UseCases.Secrets;

public record GetSecretDataRequest(int SecretId);
public record GetSecretDataResponse(int Id, string Value, int OwnerId);

public class GetSecretDataUseCase
{
    private readonly AppDbContext _dbContext;

    public GetSecretDataUseCase(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<GetSecretDataResponse?> Invoke(GetSecretDataRequest request)
    {
        // VULNERABILITY: No check if the requester is authorized to view this secret!
        var secret = await _dbContext.Secrets.FirstOrDefaultAsync(s => s.Id == request.SecretId);
        
        if (secret == null)
        {
            return null;
        }

        return new GetSecretDataResponse(secret.Id, secret.SecretValue, secret.OwnerId);
    }
}
