using System.Net.Http.Json;
using JoRPA.Blazor.Models;

namespace JoRPA.Blazor.Services;

/// <summary>
/// Authenticatie service die PIN-gebaseerde inlog afhandelt
/// Sends authentication requests to backend API for secure server-side PIN hashing
/// </summary>
public sealed class AuthService
{
    private readonly HttpClient _http;
    private readonly IConfiguration? _config;
    private readonly ErrorService? _errorService;

    public AuthService(HttpClient http, IConfiguration? config = null, ErrorService? errorService = null)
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
    /// Verifieert PIN tegen backend (of lokaal in test mode voor admin)
    /// Sends plaintext PIN over HTTPS - backend validates securely
    /// In development, falls back to local verification for admin user
    ///
    /// TODO: In de toekomst moet PIN-verificatie helemaal naar backend gaan (geen lokale fallback)
    /// </summary>
    public async Task<bool> VerifyPinAsync(string userId, string plainPin)
    {
        try
        {
#if DEBUG
            System.Diagnostics.Debug.WriteLine($"AuthService.VerifyPinAsync - UserId: {userId}, PIN: {plainPin}");
#endif

            // TEST MODE: Local verification for admin user (DEBUG only)
            // Admin PIN: 1234 (SHA256 hash: 03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4)
#if DEBUG
            if (userId == "0") // Admin user ID
            {
                System.Diagnostics.Debug.WriteLine($"✓ Test mode: Verifying admin PIN locally");

                // Calculate SHA256 hash of entered PIN
                using (var sha256 = System.Security.Cryptography.SHA256.Create())
                {
                    var hashedBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(plainPin));
                    var hashedPin = System.Convert.ToHexString(hashedBytes).ToLower();

                    System.Diagnostics.Debug.WriteLine($"  Entered PIN: '{plainPin}'");
                    System.Diagnostics.Debug.WriteLine($"  Entered PIN hash: {hashedPin}");
                    System.Diagnostics.Debug.WriteLine($"  Expected PIN: '1234'");
                    System.Diagnostics.Debug.WriteLine($"  Expected hash: 03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4");

                    // Check if PIN matches admin PIN
                    bool pinMatches = hashedPin == "03ac674216f3e15c761ee1a5e255f067953623c8b388b4459e13f978d7c846f4";

                    if (pinMatches)
                    {
                        System.Diagnostics.Debug.WriteLine($"✓ Admin PIN verified successfully (local test mode)");
                        return true;
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"✗ Admin PIN verification failed - hash mismatch");
                        return false;
                    }
                }
            }
#endif

            // Production: Send to backend
#if DEBUG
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

