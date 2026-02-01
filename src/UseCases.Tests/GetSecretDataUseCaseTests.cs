using System.Threading.Tasks;
using Core.Entities;
using Microsoft.EntityFrameworkCore;
using UseCases.DAL;
using UseCases.Secrets;
using Xunit;

namespace UseCases.Tests.Secrets;

public class GetSecretDataUseCaseTests
{
    private readonly string _connectionString = "Host=localhost;Port=5432;Database=bola_test_db;Username=bola_user;Password=bola_password";

    public GetSecretDataUseCaseTests()
    {
        // Ideally we'd use Testcontainers, but for this lab we use the running docker instance.
        // We hope bola_user has permissions to create bola_test_db.
    }

    private async Task<AppDbContext> CreateDbContextAsync()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseNpgsql(_connectionString)
            .Options;

        var context = new AppDbContext(options);
        await context.Database.EnsureDeletedAsync();
        await context.Database.EnsureCreatedAsync();
        return context;
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task Invoke_ShouldReturnSecret_WhenIdExists()
    {
        // Arrange
        using var context = await CreateDbContextAsync();
        var user = new User("testuser", "password");
        context.Users.Add(user);
        await context.SaveChangesAsync();

        var secret = new SecretData(user.Id, "Top Secret");
        context.Secrets.Add(secret);
        await context.SaveChangesAsync();

        var useCase = new GetSecretDataUseCase(context);
        var request = new GetSecretDataRequest(secret.Id);

        // Act
        var result = await useCase.Invoke(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Top Secret", result.Value);
        Assert.Equal(secret.Id, result.Id);
        Assert.Equal(user.Id, result.OwnerId);
    }

    [Fact]
    [Trait("Category", "Integration")]
    public async Task Invoke_ShouldReturnNull_WhenIdDoesNotExist()
    {
        // Arrange
        using var context = await CreateDbContextAsync();
        var useCase = new GetSecretDataUseCase(context);
        var request = new GetSecretDataRequest(999);

        // Act
        var result = await useCase.Invoke(request);

        // Assert
        Assert.Null(result);
    }
}
