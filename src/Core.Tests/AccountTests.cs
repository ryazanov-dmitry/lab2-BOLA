using Core.Entities;
using Xunit;

namespace Core.Tests.Entities;

public class AccountTests
{
    [Fact]
    public void Constructor_ShouldSetPropertiesCorrectly()
    {
        // Arrange
        var userId = 1;
        var fullName = "John Doe";
        var email = "john@example.com";
        var balance = 150m;

        // Act
        var account = new Account(userId, fullName, email, balance);

        // Assert
        Assert.Equal(userId, account.UserId);
        Assert.Equal(fullName, account.FullName);
        Assert.Equal(email, account.Email);
        Assert.Equal(balance, account.Balance);
    }
}
