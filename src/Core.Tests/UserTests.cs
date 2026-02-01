using Core.Entities;
using Xunit;

namespace Core.Tests.Entities;

public class UserTests
{
    [Fact]
    public void Constructor_ShouldSetPropertiesCorrectly()
    {
        // Arrange
        var username = "alice";
        var password = "password123";

        // Act
        var user = new User(username, password);

        // Assert
        Assert.Equal(username, user.Username);
        Assert.Equal(password, user.Password);
    }
}
