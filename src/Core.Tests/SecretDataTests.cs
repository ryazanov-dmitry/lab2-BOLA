using Core.Entities;
using Xunit;

namespace Core.Tests.Entities;

public class SecretDataTests
{
    [Fact]
    public void Constructor_ShouldSetPropertiesCorrectly()
    {
        // Arrange
        var ownerId = 42;
        var value = "MySecret";

        // Act
        var secret = new SecretData(ownerId, value);

        // Assert
        Assert.Equal(ownerId, secret.OwnerId);
        Assert.Equal(value, secret.SecretValue);
    }
}
