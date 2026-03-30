using JoRPA.Blazor.Services;

namespace JoRPA.Blazor.Tests.Services;

/// <summary>
/// Unit tests voor AuthService PIN hashing en verificatie
/// </summary>
public class AuthServiceTests
{
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        var httpClient = new HttpClient();
        _authService = new AuthService(httpClient);
    }

    #region HashPin Tests

    [Fact]
    public void HashPin_WithValidPin_ReturnsBase64String()
    {
        // Arrange
        string pin = "5678";

        // Act
        string hash = _authService.HashPin(pin);

        // Assert
        Assert.NotNull(hash);
        Assert.NotEmpty(hash);
        Assert.Equal(44, hash.Length); // SHA256 Base64 = 44 chars
    }

    [Fact]
    public void HashPin_WithSamePin_ReturnsSameHash()
    {
        // Arrange & Act
        string hash1 = _authService.HashPin("1234");
        string hash2 = _authService.HashPin("1234");

        // Assert
        Assert.Equal(hash1, hash2);
    }

    [Fact]
    public void HashPin_WithDifferentPins_ReturnsDifferentHashes()
    {
        // Act
        string hash1 = _authService.HashPin("1234");
        string hash2 = _authService.HashPin("5678");

        // Assert
        Assert.NotEqual(hash1, hash2);
    }

    [Theory]
    [InlineData("0000")]
    [InlineData("1111")]
    [InlineData("9999")]
    [InlineData("5555")]
    public void HashPin_WithVariousPins_ReturnsValidHash(string pin)
    {
        // Act
        string hash = _authService.HashPin(pin);

        // Assert
        Assert.NotNull(hash);
        Assert.Equal(44, hash.Length);
    }

    #endregion

    #region VerifyPin Tests

    [Fact]
    public void VerifyPin_WithCorrectPin_ReturnsTrue()
    {
        // Arrange
        string plainPin = "5678";
        string hash = _authService.HashPin(plainPin);

        // Act
        bool result = _authService.VerifyPin(plainPin, hash);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void VerifyPin_WithIncorrectPin_ReturnsFalse()
    {
        // Arrange
        string correctPin = "5678";
        string wrongPin = "1234";
        string hash = _authService.HashPin(correctPin);

        // Act
        bool result = _authService.VerifyPin(wrongPin, hash);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void VerifyPin_WithEmptyPin_ReturnsFalse()
    {
        // Arrange
        string hash = _authService.HashPin("5678");

        // Act
        bool result = _authService.VerifyPin(string.Empty, hash);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void VerifyPin_WithNullPin_ReturnsFalse()
    {
        // Arrange
        string hash = _authService.HashPin("5678");

        // Act
        bool result = _authService.VerifyPin(null!, hash);

        // Assert
        Assert.False(result);
    }

    [Theory]
    [InlineData("5678", "1234")]
    [InlineData("0000", "9999")]
    [InlineData("1111", "2222")]
    public void VerifyPin_WithMismatchedPins_ReturnsFalse(string correctPin, string wrongPin)
    {
        // Arrange
        string hash = _authService.HashPin(correctPin);

        // Act
        bool result = _authService.VerifyPin(wrongPin, hash);

        // Assert
        Assert.False(result);
    }

    #endregion

    #region Security Tests

    [Fact]
    public void HashPin_IsOneWayFunction_CannotReverseHash()
    {
        // Arrange
        string pin = "5678";

        // Act
        string hash = _authService.HashPin(pin);

        // Assert - Hash should not be same as original PIN
        Assert.NotEqual(pin, hash);
    }

    [Fact]
    public void HashPin_ProducesConsistentOutput()
    {
        // Arrange
        string pin = "1234";

        // Act
        var hashes = Enumerable.Range(0, 10)
            .Select(_ => _authService.HashPin(pin))
            .Distinct()
            .Count();

        // Assert - All hashes should be identical
        Assert.Equal(1, hashes);
    }

    #endregion
}
