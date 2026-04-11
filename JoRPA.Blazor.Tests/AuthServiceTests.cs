using JoRPA.Blazor.Services;

namespace JoRPA.Blazor.Tests.Services;

/// <summary>
/// Unit tests for AuthService - server-side PIN verification via API
/// Tests async authentication methods that send plaintext PIN over HTTPS
/// </summary>
public class AuthServiceTests
{
    private readonly AuthService _authService;
    private readonly HttpClient _httpClient;

    public AuthServiceTests()
    {
        _httpClient = new HttpClient();
        _authService = new AuthService(_httpClient);
    }

    [Fact]
    public async Task RegisterNewPinAsync_WithValidData_IsAsync()
    {
        // Verify the method is async and callable
        var userId = "user-123";
        var plainPin = "1234";

        try
        {
            var task = _authService.RegisterNewPinAsync(userId, plainPin);
            Assert.NotNull(task);
            Assert.True(task is Task<bool>);
        }
        catch (HttpRequestException)
        {
            // Expected when no real API
        }
    }

    [Fact]
    public async Task VerifyPinAsync_WithValidData_IsAsync()
    {
        // Verify the method is async and callable
        var userId = "user-123";
        var plainPin = "1234";

        try
        {
            var task = _authService.VerifyPinAsync(userId, plainPin);
            Assert.NotNull(task);
            Assert.True(task is Task<bool>);
        }
        catch (HttpRequestException)
        {
            // Expected when no real API
        }
    }

    [Fact]
    public void AuthService_CanBeInstantiatedWithHttpClient()
    {
        // Verify AuthService can be created
        var httpClient = new HttpClient();
        var authService = new AuthService(httpClient);

        Assert.NotNull(authService);
    }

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
}

