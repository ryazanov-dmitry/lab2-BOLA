using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using UseCases.Accounts;
using UseCases.DAL;
using Xunit;

namespace UseCases.Tests.Accounts;

public class CreateAccountUseCaseTests
{
    private readonly string _connectionString = "BOLA_Test_DB";

    private async Task<AppDbContext> CreateDbContextAsync()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(_connectionString)
            .Options;

        var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync(); 
        return context;
    }

    [Fact]
    public async Task Invoke_ShouldCreateUserAndAccount()
    {
        // Arrange
        using var context = await CreateDbContextAsync();
        // Cleanup old test data if possible, or use unique names
        var suffix = System.Guid.NewGuid().ToString().Substring(0, 5);
        var request = new CreateAccountRequest($"user_{suffix}", "pass");
        var useCase = new CreateAccountUseCase(context);

        // Act
        var result = await useCase.Invoke(request);

        // Assert
        Assert.True(result.AccountId > 0);
        
        var account = await context.Accounts.FindAsync(result.AccountId);
        Assert.NotNull(account);
        Assert.Equal(request.Username, account.FullName); // Check default fullName
        Assert.Equal(100m, account.Balance); // Bonus check

        var user = await context.Users.FindAsync(account.UserId);
        Assert.NotNull(user);
        Assert.Equal(request.Username, user.Username);
    }
}
