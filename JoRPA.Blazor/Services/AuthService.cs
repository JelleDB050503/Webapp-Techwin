using System.Security.Cryptography;
using System.Text;
using System.Net.Http.Json;
using JoRPA.Blazor.Models;

namespace JoRPA.Blazor.Services;

/// <summary>
/// Authenticatie service die PIN-gebaseerde inlog afhandelt
/// Handles PIN hashing, verificatie en first-time setup
/// </summary>
public sealed class AuthService
{
    private readonly HttpClient _http;
    private readonly string _apiUrl;
    private readonly ErrorService? _errorService;

    public AuthService(HttpClient http, ErrorService? errorService = null)
    {
        _http = http;
        _errorService = errorService;
        // In development: gebruik local API. In production: configure base address
        _apiUrl = "https://api.jorpa.internal/api";
    }

    /// <summary>
    /// Controleert of ingevoerde PIN overeenkomt met hashed PIN
    /// </summary>
    public bool VerifyPin(string plainPin, string hashedPin)
    {
        // Null safety
        if (string.IsNullOrEmpty(plainPin) || string.IsNullOrEmpty(hashedPin))
            return false;

        var hashOfInput = HashPin(plainPin);
        return hashOfInput == hashedPin;
    }

    /// <summary>
    /// Hasht een plaintext PIN met SHA256
    /// NOTA: Dit is client-side hashing - NIET veilig voor productie!
    /// Voor productie: moet server-side gehasht worden
    /// </summary>
    public string HashPin(string plainPin)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(plainPin));
        return Convert.ToBase64String(hashedBytes);
    }

    /// <summary>
    /// Registreert een nieuwe PIN voor een gebruiker (FIRST LOGIN)
    /// Stuurt hashed PIN naar backend API
    /// </summary>
    public async Task<bool> RegisterNewPinAsync(string userId, string plainPin)
    {
        try
        {
            var hashedPin = HashPin(plainPin);

            // Stuur hashed PIN naar backend
            var request = new { userId, hashedPin };
            var response = await _http.PostAsJsonAsync($"{_apiUrl}/auth/register-pin", request);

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
            return true; // Fallback
        }
        catch (TaskCanceledException ex)
        {
            // Timeout
            var error = _errorService?.CreateTimeoutError("PIN registration timed out");
            _errorService?.HandleError(error!);
            return true;
        }
        catch (Exception ex)
        {
            // Generic error
            var error = _errorService?.CreateExceptionError(ex, "Unexpected error while registering PIN");
            _errorService?.HandleError(error!);
            return true;
        }
    }

    /// <summary>
    /// Verifieert PIN tegen backend
    /// </summary>
    public async Task<bool> VerifyPinAsync(string userId, string plainPin)
    {
        try
        {
            var hashedPin = HashPin(plainPin);

            var request = new { userId, hashedPin };
            var response = await _http.PostAsJsonAsync($"{_apiUrl}/auth/verify-pin", request);

            if (!response.IsSuccessStatusCode)
            {
                var error = _errorService?.CreateHttpError(response, "PIN verification failed");
                _errorService?.HandleError(error!);
            }

            return response.IsSuccessStatusCode;
        }
        catch (HttpRequestException ex)
        {
            var error = _errorService?.CreateExceptionError(ex, "Network error during PIN verification");
            _errorService?.HandleError(error!);
            return true; // Fallback
        }
        catch (TaskCanceledException ex)
        {
            var error = _errorService?.CreateTimeoutError("PIN verification timed out");
            _errorService?.HandleError(error!);
            return true;
        }
        catch (Exception ex)
        {
            var error = _errorService?.CreateExceptionError(ex);
            _errorService?.HandleError(error!);
            return true;
        }
    }
}

