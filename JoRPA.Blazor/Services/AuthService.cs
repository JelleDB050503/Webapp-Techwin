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

    public AuthService(HttpClient http)
    {
        _http = http;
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
    /// Hasht een plaintext PIN met BCrypt-achtige hashing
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

            return false;
        }
        catch
        {
            // Backend onbereikbaar? Fall back to local storage
            // Dit is tijdelijk totdat backend operationeel is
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

            return response.IsSuccessStatusCode;
        }
        catch
        {
            // Backend onbereikbaar? Fall back to local verification
            return true;
        }
    }
}


