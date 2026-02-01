using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using UseCases.Accounts;
using UseCases.DAL;
using Xunit;

namespace UseCases.Tests.Accounts;

public class CreateAccountUseCaseTests
{
    private readonly string _connectionString = "Host=localhost;Port=5432;Database=bola_test_db;Username=bola_user;Password=bola_password";

    private async Task<AppDbContext> CreateDbContextAsync()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_connectionString)
            .Options;

        var context = new AppDbContext(options);
        // EnsureCreated only, assuming DB exists or willing to recreate.
        // For tests we might want EnsureDeleted to start fresh if not parallel.
        await context.Database.EnsureCreatedAsync(); 
        return context;
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task Invoke_ShouldCreateUserAndAccount()
    {
        // Arrange
        using var context = await CreateDbContextAsync();
        // Cleanup old test data if possible, or use unique names
        var suffix = System.Guid.NewGuid().ToString().Substring(0, 5);
        var request = new CreateAccountRequest($"user_{suffix}", "pass", $"User {suffix}", $"user{suffix}@example.com");
        var useCase = new CreateAccountUseCase(context);

        // Act
        var result = await useCase.Invoke(request);

        // Assert
        Assert.True(result.AccountId > 0);
        
        var account = await context.Accounts.FindAsync(result.AccountId);
        Assert.NotNull(account);
        Assert.Equal(request.FullName, account.FullName);
        Assert.Equal(100m, account.Balance); // Bonus check

        var user = await context.Users.FindAsync(account.UserId);
        Assert.NotNull(user);
        Assert.Equal(request.Username, user.Username);
    }
}
