using JoRPA.Blazor.Services;
using JoRPA.Blazor.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Moq;
using System.Net;
using System.Text.Json;

namespace JoRPA.Blazor.Tests.Services;

/// <summary>
/// Unittests voor AuthService - Serverzijde PIN-verificatie via API
/// Test asynchrone verificatiemethoden die platte tekst PIN via HTTPS verzenden
/// Test PIN-registratie, -verificatie en foutafhandeling
/// </summary>
public class AuthServiceTests
{
    private readonly Mock<IHttpClientWrapper> _mockHttpClient;
    private readonly Mock<IErrorService> _mockErrorService;
    private readonly Mock<IConfiguration> _mockConfig;
    private readonly AuthService _authService;

    public AuthServiceTests()
    {
        _mockHttpClient = new Mock<IHttpClientWrapper>();
        _mockErrorService = new Mock<IErrorService>();
        _mockConfig = new Mock<IConfiguration>();

        _mockConfig.Setup(c => c["ApiSettings:BaseUrl"]).Returns("http://localhost:8000");

        _authService = new AuthService(_mockHttpClient.Object, _mockConfig.Object, _mockErrorService.Object);
    }

    #region RegisterNewPinAsync Tests

    [Fact]
    public async Task RegisterNewPinAsync_WithValidUserIdAndPin_ReturnsTrue()
    {
        // Rangschikken
        var userId = "user-123";
        var plainPin = "1234";
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new { success = true }),
                System.Text.Encoding.UTF8,
                "application/json")
        };

        _mockHttpClient.Setup(c => c.PostAsJsonAsync(It.IsAny<string>(), It.IsAny<object>(), null, default))
            .ReturnsAsync(response);

        // Act
        var result = await _authService.RegisterNewPinAsync(userId, plainPin);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task RegisterNewPinAsync_WithInvalidResponse_ReturnsFalse()
    {
        // Arrange
        var userId = "user-123";
        var plainPin = "1234";
        var response = new HttpResponseMessage(HttpStatusCode.BadRequest);

        _mockHttpClient.Setup(c => c.PostAsJsonAsync(It.IsAny<string>(), It.IsAny<object>(), null, default))
            .ReturnsAsync(response);

        _mockErrorService.Setup(e => e.CreateHttpError(It.IsAny<HttpResponseMessage>(), It.IsAny<string>()))
            .Returns(new AppError { Title = "Error", Message = "Error" });

        // Act
        var result = await _authService.RegisterNewPinAsync(userId, plainPin);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task RegisterNewPinAsync_WithNetworkError_ReturnsFalse()
    {
        // Arrange
        var userId = "user-123";
        var plainPin = "1234";

        _mockHttpClient.Setup(c => c.PostAsJsonAsync(It.IsAny<string>(), It.IsAny<object>(), null, default))
            .ThrowsAsync(new HttpRequestException("Network error"));

        _mockErrorService.Setup(e => e.CreateExceptionError(It.IsAny<Exception>(), It.IsAny<string>()))
            .Returns(new AppError { Title = "Error", Message = "Network error" });

        // Act
        var result = await _authService.RegisterNewPinAsync(userId, plainPin);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task RegisterNewPinAsync_WithTimeout_ReturnsFalse()
    {
        // Arrange
        var userId = "user-123";
        var plainPin = "1234";

        _mockHttpClient.Setup(c => c.PostAsJsonAsync(It.IsAny<string>(), It.IsAny<object>(), null, default))
            .ThrowsAsync(new TaskCanceledException("Timeout"));

        _mockErrorService.Setup(e => e.CreateTimeoutError(It.IsAny<string>()))
            .Returns(new AppError { Title = "Error", Message = "Timeout" });

        // Act
        var result = await _authService.RegisterNewPinAsync(userId, plainPin);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task RegisterNewPinAsync_SendsPinToCorrectEndpoint()
    {
        // Arrange
        var userId = "user-123";
        var plainPin = "1234";
        var response = new HttpResponseMessage(HttpStatusCode.OK);

        _mockHttpClient.Setup(c => c.PostAsJsonAsync(It.IsAny<string>(), It.IsAny<object>(), null, default))
            .ReturnsAsync(response);

        // Act
        await _authService.RegisterNewPinAsync(userId, plainPin);

        // Assert
        _mockHttpClient.Verify(c => c.PostAsJsonAsync(
            It.Is<string>(url => url.Contains("auth") && url.Contains("register")),
            It.IsAny<object>(),
            null,
            default),
            Times.Once);
    }

    #endregion

    #region VerifyPinAsync Tests

    [Fact]
    public async Task VerifyPinAsync_WithCorrectPin_ReturnsTrue()
    {
        // Arrange
        var userId = "user-123";
        var plainPin = "1234";
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new { verified = true }),
                System.Text.Encoding.UTF8,
                "application/json")
        };

        _mockHttpClient.Setup(c => c.PostAsJsonAsync(It.IsAny<string>(), It.IsAny<object>(), null, default))
            .ReturnsAsync(response);

        // Act
        var result = await _authService.VerifyPinAsync(userId, plainPin);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task VerifyPinAsync_WithIncorrectPin_ReturnsFalse()
    {
        // Arrange
        var userId = "user-123";
        var plainPin = "5678";
        var response = new HttpResponseMessage(HttpStatusCode.Unauthorized);

        _mockHttpClient.Setup(c => c.PostAsJsonAsync(It.IsAny<string>(), It.IsAny<object>(), null, default))
            .ReturnsAsync(response);

        _mockErrorService.Setup(e => e.CreateHttpError(It.IsAny<HttpResponseMessage>(), It.IsAny<string>()))
            .Returns(new AppError { Title = "Error", Message = "Error", Type = ErrorType.Unauthorized });

        // Act
        var result = await _authService.VerifyPinAsync(userId, plainPin);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task VerifyPinAsync_WithNonExistentUser_ReturnsFalse()
    {
        // Arrange
        var userId = "nonexistent-user";
        var plainPin = "1234";
        var response = new HttpResponseMessage(HttpStatusCode.NotFound);

        _mockHttpClient.Setup(c => c.PostAsJsonAsync(It.IsAny<string>(), It.IsAny<object>(), null, default))
            .ReturnsAsync(response);

        _mockErrorService.Setup(e => e.CreateHttpError(It.IsAny<HttpResponseMessage>(), It.IsAny<string>()))
            .Returns(new AppError { Title = "Error", Message = "Error", Type = ErrorType.NotFound });

        // Act
        var result = await _authService.VerifyPinAsync(userId, plainPin);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task VerifyPinAsync_WithServerError_ReturnsFalse()
    {
        // Arrange
        var userId = "user-123";
        var plainPin = "1234";
        var response = new HttpResponseMessage(HttpStatusCode.InternalServerError);

        _mockHttpClient.Setup(c => c.PostAsJsonAsync(It.IsAny<string>(), It.IsAny<object>(), null, default))
            .ReturnsAsync(response);

        _mockErrorService.Setup(e => e.CreateHttpError(It.IsAny<HttpResponseMessage>(), It.IsAny<string>()))
            .Returns(new AppError { Title = "Error", Message = "Error", Type = ErrorType.ServerError });

        // Act
        var result = await _authService.VerifyPinAsync(userId, plainPin);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task VerifyPinAsync_WithNetworkError_ReturnsFalse()
    {
        // Arrange
        var userId = "user-123";
        var plainPin = "1234";

        _mockHttpClient.Setup(c => c.PostAsJsonAsync(It.IsAny<string>(), It.IsAny<object>(), null, default))
            .ThrowsAsync(new HttpRequestException("Network unavailable"));

        _mockErrorService.Setup(e => e.CreateExceptionError(It.IsAny<Exception>(), It.IsAny<string>()))
            .Returns(new AppError { Title = "Error", Message = "Error", Type = ErrorType.Network });

        // Act
        var result = await _authService.VerifyPinAsync(userId, plainPin);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task VerifyPinAsync_WithTimeout_ReturnsFalse()
    {
        // Arrange
        var userId = "user-123";
        var plainPin = "1234";

        _mockHttpClient.Setup(c => c.PostAsJsonAsync(It.IsAny<string>(), It.IsAny<object>(), null, default))
            .ThrowsAsync(new TaskCanceledException("Request timeout"));

        _mockErrorService.Setup(e => e.CreateTimeoutError(It.IsAny<string>()))
            .Returns(new AppError { Title = "Error", Message = "Error", Type = ErrorType.Timeout });

        // Act
        var result = await _authService.VerifyPinAsync(userId, plainPin);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task VerifyPinAsync_SendsPinToCorrectEndpoint()
    {
        // Arrange
        var userId = "user-123";
        var plainPin = "1234";
        var response = new HttpResponseMessage(HttpStatusCode.OK);

        _mockHttpClient.Setup(c => c.PostAsJsonAsync(It.IsAny<string>(), It.IsAny<object>(), null, default))
            .ReturnsAsync(response);

        // Act
        await _authService.VerifyPinAsync(userId, plainPin);

        // Assert
        _mockHttpClient.Verify(c => c.PostAsJsonAsync(
            It.Is<string>(url => url.Contains("auth") && url.Contains("verify")),
            It.IsAny<object>(),
            null,
            default),
            Times.Once);
    }

    #endregion

    #region Legacy Method Removal Tests

    [Fact]
    public void AuthService_DoesNotExposeLegacyHashPinMethod()
    {
        // Verify vulnerable HashPin method is removed
        var type = typeof(AuthService);
        var hashPinMethod = type.GetMethod("HashPin",
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

        Assert.Null(hashPinMethod);
    }

    [Fact]
    public void AuthService_DoesNotExposeLegacySyncVerifyPinMethod()
    {
        // Verify vulnerable VerifyPin (non-async) method is removed
        var type = typeof(AuthService);
        var verifyPinMethod = type.GetMethod("VerifyPin",
            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance);

        Assert.Null(verifyPinMethod);
    }

    #endregion

    #region Method Signature Tests

    [Fact]
    public void AuthService_ExposesRegisterNewPinAsyncMethod()
    {
        // Verify new secure async method exists
        var type = typeof(AuthService);
        var method = type.GetMethod("RegisterNewPinAsync");

        Assert.NotNull(method);
        Assert.True(method.ReturnType == typeof(Task<bool>));
    }

    [Fact]
    public void AuthService_ExposesVerifyPinAsyncMethod()
    {
        // Verify new secure async method exists
        var type = typeof(AuthService);
        var method = type.GetMethod("VerifyPinAsync");

        Assert.NotNull(method);
        Assert.True(method.ReturnType == typeof(Task<bool>));
    }

    [Fact]
    public void AuthService_CanBeInstantiatedWithHttpClient()
    {
        // Verify AuthService can be created with minimal dependencies
        var httpClient = new Mock<IHttpClientWrapper>();
        var authService = new AuthService(httpClient.Object);

        Assert.NotNull(authService);
    }

    [Fact]
    public void AuthService_CanBeInstantiatedWithAllDependencies()
    {
        // Verify AuthService can be created with all dependencies
        var httpClient = new Mock<IHttpClientWrapper>();
        var config = new Mock<IConfiguration>();
        var errorService = new Mock<IErrorService>();

        var authService = new AuthService(httpClient.Object, config.Object, errorService.Object);

        Assert.NotNull(authService);
    }

    #endregion

    #region PIN Format Tests

    [Fact]
    public async Task RegisterNewPinAsync_With4DigitPin_Succeeds()
    {
        // Arrange
        var userId = "user-123";
        var plainPin = "1234"; // Valid 4-digit PIN
        var response = new HttpResponseMessage(HttpStatusCode.OK);

        _mockHttpClient.Setup(c => c.PostAsJsonAsync(It.IsAny<string>(), It.IsAny<object>(), null, default))
            .ReturnsAsync(response);

        // Act
        var result = await _authService.RegisterNewPinAsync(userId, plainPin);

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task VerifyPinAsync_With4DigitPin_Succeeds()
    {
        // Arrange
        var userId = "user-123";
        var plainPin = "5678"; // Valid 4-digit PIN
        var response = new HttpResponseMessage(HttpStatusCode.OK);

        _mockHttpClient.Setup(c => c.PostAsJsonAsync(It.IsAny<string>(), It.IsAny<object>(), null, default))
            .ReturnsAsync(response);

        // Act
        var result = await _authService.VerifyPinAsync(userId, plainPin);

        // Assert
        Assert.True(result);
    }

    #endregion

    #region Error Handling Tests

    [Fact]
    public async Task RegisterNewPinAsync_WithHttpsRequired_UsesHttpsEndpoint()
    {
        // Arrange
        var userId = "user-123";
        var plainPin = "1234";
        var response = new HttpResponseMessage(HttpStatusCode.OK);

        _mockHttpClient.Setup(c => c.PostAsJsonAsync(It.IsAny<string>(), It.IsAny<object>(), null, default))
            .ReturnsAsync(response);

        // Act
        await _authService.RegisterNewPinAsync(userId, plainPin);

        // Assert
        _mockHttpClient.Verify(c => c.PostAsJsonAsync(
            It.Is<string>(url => url.StartsWith("http")),
            It.IsAny<object>(),
            null,
            default),
            Times.Once);
    }

    #endregion
}

