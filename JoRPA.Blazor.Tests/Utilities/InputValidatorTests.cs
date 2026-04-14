using JoRPA.Blazor.Utilities;

namespace JoRPA.Blazor.Tests.Utilities;

/// <summary>
/// Unit tests for InputValidator utility
/// Tests validation and sanitization methods
/// </summary>
public class InputValidatorTests
{
    [Theory]
    [InlineData("1234")]
    [InlineData("0000")]
    [InlineData("9999")]
    public void IsValidPin_WithValidPin_ReturnsTrue(string pin)
    {
        // Act
        var result = InputValidator.IsValidPin(pin);

        // Assert
        Assert.True(result);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("12")]
    [InlineData("12345")]
    [InlineData("abcd")]
    [InlineData("12a4")]
    public void IsValidPin_WithInvalidPin_ReturnsFalse(string? pin)
    {
        // Act
        var result = InputValidator.IsValidPin(pin);

        // Assert
        Assert.False(result);
    }

    [Theory]
    [InlineData("1234", "1234")]
    [InlineData("5678", "5678")]
    public void PinsMatch_WithMatchingPins_ReturnsTrue(string pin1, string pin2)
    {
        // Act
        var result = InputValidator.PinsMatch(pin1, pin2);

        // Assert
        Assert.True(result);
    }

    [Theory]
    [InlineData("1234", "5678")]
    [InlineData("", "1234")]
    [InlineData("1234", "")]
    [InlineData(null, "1234")]
    [InlineData("1234", null)]
    public void PinsMatch_WithNonMatchingPins_ReturnsFalse(string? pin1, string? pin2)
    {
        // Act
        var result = InputValidator.PinsMatch(pin1!, pin2!);

        // Assert
        Assert.False(result);
    }

    [Theory]
    [InlineData("Normal Text", "Normal Text")]
    [InlineData("", "")]
    [InlineData("   spaces   ", "   spaces   ")]
    public void SanitizeInput_WithCleanInput_ReturnsSame(string input, string expected)
    {
        // Act
        var result = InputValidator.SanitizeInput(input);

        // Assert
        Assert.Equal(expected, result);
    }

    [Theory]
    [InlineData("<script>alert('xss')</script>", "scriptalertxss/script")]
    [InlineData("test'quote", "testquote")]
    [InlineData("test\"quote", "testquote")]
    public void SanitizeInput_WithDangerousCharacters_Removes(string input, string expected)
    {
        // Act
        var result = InputValidator.SanitizeInput(input);

        // Assert
        Assert.Equal(expected, result);
    }

    [Fact]
    public void SanitizeInput_WithNull_ReturnsEmpty()
    {
        // Act
        var result = InputValidator.SanitizeInput(null);

        // Assert
        Assert.Empty(result);
    }

    [Theory]
    [InlineData("test@example.com")]
    [InlineData("user.name@domain.co.uk")]
    [InlineData("email+tag@example.com")]
    public void IsValidEmail_WithValidEmail_ReturnsTrue(string email)
    {
        // Uitvoeren
        var result = InputValidator.IsValidEmail(email);

        // Controleren
        Assert.True(result);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("not-an-email")]
    [InlineData("@example.com")]
    [InlineData("user@")]
    public void IsValidEmail_WithInvalidEmail_ReturnsFalse(string? email)
    {
        // Act
        var result = InputValidator.IsValidEmail(email);

        // Assert
        Assert.False(result);
    }

    [Theory]
    [InlineData("+32123456789")]
    [InlineData("+3212345678")]
    [InlineData("0123456789")]
    [InlineData("012345678")]
    public void IsValidPhoneNumber_WithValidPhone_ReturnsTrue(string phone)
    {
        // Act
        var result = InputValidator.IsValidPhoneNumber(phone);

        // Assert
        Assert.True(result);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("123")]
    [InlineData("+33123456789")] // French number
    [InlineData("abc")]
    public void IsValidPhoneNumber_WithInvalidPhone_ReturnsFalse(string? phone)
    {
        // Act
        var result = InputValidator.IsValidPhoneNumber(phone);

        // Assert
        Assert.False(result);
    }

    [Theory]
    [InlineData("1234")]
    [InlineData("0000")]
    [InlineData("9999")]
    public void IsValidPostalCode_WithValidCode_ReturnsTrue(string postalCode)
    {
        // Act
        var result = InputValidator.IsValidPostalCode(postalCode);

        // Assert
        Assert.True(result);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("123")]
    [InlineData("12345")]
    [InlineData("abcd")]
    public void IsValidPostalCode_WithInvalidCode_ReturnsFalse(string? postalCode)
    {
        // Act
        var result = InputValidator.IsValidPostalCode(postalCode);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsWithinLength_WithValidLength_ReturnsTrue()
    {
        // Act
        var result = InputValidator.IsWithinLength("hello", 10);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsWithinLength_ExactLength_ReturnsTrue()
    {
        // Act
        var result = InputValidator.IsWithinLength("hello", 5);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsWithinLength_ExceedsLength_ReturnsFalse()
    {
        // Act
        var result = InputValidator.IsWithinLength("hello", 3);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsWithinLength_WithNull_ReturnsTrue()
    {
        // Act
        var result = InputValidator.IsWithinLength(null, 10);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsWithinRange_WithValidRange_ReturnsTrue()
    {
        // Act
        var result = InputValidator.IsWithinRange(5, 0, 10);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsWithinRange_MinBoundary_ReturnsTrue()
    {
        // Act
        var result = InputValidator.IsWithinRange(0, 0, 10);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsWithinRange_MaxBoundary_ReturnsTrue()
    {
        // Act
        var result = InputValidator.IsWithinRange(10, 0, 10);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public void IsWithinRange_BelowMin_ReturnsFalse()
    {
        // Act
        var result = InputValidator.IsWithinRange(-1, 0, 10);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void IsWithinRange_AboveMax_ReturnsFalse()
    {
        // Act
        var result = InputValidator.IsWithinRange(11, 0, 10);

        // Assert
        Assert.False(result);
    }

    [Theory]
    [InlineData("https://www.example.com")]
    [InlineData("http://example.com")]
    [InlineData("https://example.com/path?query=value")]
    public void IsValidUrl_WithValidUrl_ReturnsTrue(string url)
    {
        // Act
        var result = InputValidator.IsValidUrl(url);

        // Assert
        Assert.True(result);
    }

    [Theory]
    [InlineData("")]
    [InlineData(null)]
    [InlineData("not-a-url")]
    public void IsValidUrl_WithInvalidUrl_ReturnsFalse(string? url)
    {
        // Act
        var result = InputValidator.IsValidUrl(url);

        // Assert
        Assert.False(result);
    }
}



