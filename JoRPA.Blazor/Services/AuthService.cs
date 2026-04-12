using System.Net.Http.Json;
using JoRPA.Blazor.Models;

namespace JoRPA.Blazor.Services;

/// <summary>
/// Authenticatie service die PIN-gebaseerde inlog afhandelt
/// Sends authentication requests to backend API for secure server-side PIN hashing
/// </summary>
public class AuthService
{
    private readonly IHttpClientWrapper _http;
    private readonly IConfiguration? _config;
    private readonly IErrorService? _errorService;

    public AuthService(IHttpClientWrapper http, IConfiguration? config = null, IErrorService? errorService = null)
    {
        _http = http;
        _config = config;
        _errorService = errorService;
    }

    /// <summary>
    /// Gets the API base URL from configuration
    /// </summary>
    private string GetApiUrl()
    {
        // Try to get from configuration first
        if (_config != null)
        {
            var baseUrl = _config["ApiSettings:BaseUrl"];
            if (!string.IsNullOrEmpty(baseUrl))
                return baseUrl;
        }

        // Development/fallback handling
#if DEBUG
        // In debug mode, use localhost as fallback
        return "http://localhost:8000";
#else
        // In production, configuration is required
        throw new InvalidOperationException("ApiSettings:BaseUrl is required in production. Please configure the API base URL in appsettings.json.");
#endif
    }

    /// <summary>
    /// Registreert een nieuwe PIN voor een gebruiker (FIRST LOGIN)
    /// Sends plaintext PIN over HTTPS to backend for secure server-side hashing
    /// </summary>
    public async Task<bool> RegisterNewPinAsync(string userId, string plainPin)
    {
        try
        {
            // Send plaintext PIN over HTTPS - backend handles hashing securely
            var request = new { userId, pin = plainPin };
            var apiUrl = GetApiUrl();
            var response = await _http.PostAsJsonAsync($"{apiUrl}/api/auth/register-pin", request);

            if (response.IsSuccessStatusCode)
            {
                return true;
            }

            // Log HTTP error
            var error = _errorService?.CreateHttpError(response, "Failed to register PIN");
            _errorService?.HandleError(error!);
            return false;
        }
        catch (HttpRequestException ex)
        {
            // Network error
            var error = _errorService?.CreateExceptionError(ex, "Network error while registering PIN");
            _errorService?.HandleError(error!);
            return false;
        }
        catch (TaskCanceledException)
        {
            // Timeout
            var error = _errorService?.CreateTimeoutError("PIN registration timed out");
            _errorService?.HandleError(error!);
            return false;
        }
        catch (Exception ex)
        {
            // Generic error
            var error = _errorService?.CreateExceptionError(ex, "Unexpected error while registering PIN");
            _errorService?.HandleError(error!);
            return false;
        }
    }

    /// <summary>
    /// Verifieert PIN tegen backend
    /// Sends plaintext PIN over HTTPS - backend validates securely
    /// PIN verification is always handled server-side for security
    /// </summary>
    public async Task<bool> VerifyPinAsync(string userId, string plainPin)
    {
        try
        {
#if DEBUG
            System.Diagnostics.Debug.WriteLine($"AuthService.VerifyPinAsync - UserId: {userId}, PIN: {plainPin}");
            System.Diagnostics.Debug.WriteLine($"Sending PIN verification to backend API...");
#endif
            try
            {
                // Send PIN verification request to backend
                var request = new { userId, pin = plainPin };
                var apiUrl = GetApiUrl();
                var endpoint = $"{apiUrl}/api/auth/verify-pin";

#if DEBUG
                System.Diagnostics.Debug.WriteLine($"  Endpoint: {endpoint}");
#endif
                var response = await _http.PostAsJsonAsync(endpoint, request);

#if DEBUG
                System.Diagnostics.Debug.WriteLine($"  Response status: {response.StatusCode}");
#endif

                if (!response.IsSuccessStatusCode)
                {
#if DEBUG
                    var responseContent = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"  Error response: {responseContent}");
#endif

                    var error = _errorService?.CreateHttpError(response, "PIN verification failed");
                    _errorService?.HandleError(error!);
                }
#if DEBUG
                else
                {
                    System.Diagnostics.Debug.WriteLine($"✓ PIN verified by backend");
                }
#endif

                return response.IsSuccessStatusCode;
            }
            catch (HttpRequestException ex)
            {
#if DEBUG
                System.Diagnostics.Debug.WriteLine($"✗ Network error: {ex.Message}");
#endif
                var error = _errorService?.CreateExceptionError(ex, "Network error during PIN verification");
                _errorService?.HandleError(error!);
                return false;
            }
            catch (TaskCanceledException)
            {
#if DEBUG
                System.Diagnostics.Debug.WriteLine($"✗ Timeout during PIN verification");
#endif
                var error = _errorService?.CreateTimeoutError("PIN verification timed out");
                _errorService?.HandleError(error!);
                return false;
            }
            catch (Exception ex)
            {
#if DEBUG
                System.Diagnostics.Debug.WriteLine($"✗ Exception: {ex.Message}");
#endif
                var error = _errorService?.CreateExceptionError(ex);
                _errorService?.HandleError(error!);
                return false;
            }
        }
        catch (Exception ex)
        {
            var error = _errorService?.CreateExceptionError(ex, "Unexpected error in PIN verification");
            _errorService?.HandleError(error!);
            return false;
        }
    }
}

