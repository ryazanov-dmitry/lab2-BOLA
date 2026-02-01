using System.Threading.Tasks;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using UseCases.Accounts;
using UseCases.DAL;
using Xunit;

namespace UseCases.Tests.Accounts;

public class GetAccountUseCaseTests
{
     private readonly string _connectionString = "Host=localhost;Port=5432;Database=bola_test_db;Username=bola_user;Password=bola_password";

    private async Task<AppDbContext> CreateDbContextAsync()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_connectionString)
            .Options;

        var context = new AppDbContext(options);
        await context.Database.EnsureCreatedAsync();
        return context;
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task Invoke_ShouldReturnAccount_WhenIdExists()
    {
        // Arrange
        using var context = await CreateDbContextAsync();
        var user = new User("get_user", "password");
        context.Users.Add(user);
        await context.SaveChangesAsync();

        var account = new Account(user.Id, "Get User", "get@example.com", 500);
        context.Accounts.Add(account);
        await context.SaveChangesAsync();

        var useCase = new GetAccountUseCase(context);
        var request = new GetAccountRequest(account.Id);

        // Act
        var result = await useCase.Invoke(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(account.Id, result.AccountId);
        Assert.Equal("Get User", result.FullName);
    }
}
