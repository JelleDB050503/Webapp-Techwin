using System.Net.Http.Json;
using JoRPA.Blazor.Services.Interfaces;

namespace JoRPA.Blazor.Services;

/// <summary>
/// JWT Token Manager - Beheert JWT-tokens voor API-authenticatie
///
/// Verantwoordelijkheden:
/// 1. Token bijhouden en opslaan in localStorage
/// 2. Token automatisch vernieuwen voor expiratie (15 minuten)
/// 3. Token beschikbaarheid controleren
/// 4. Token cleanup bij logout
///
/// Workflow:
/// - Bij startup: GetOrRefreshTokenAsync aanroepen
/// - Bij elke API-call: Token wordt automatisch aan Authorization header toegevoegd
/// - Bij expiratie: Automatisch vernieuwd (via HttpClientWrapper)
/// </summary>
public class JwtTokenManager
{
    private readonly HttpClient _httpClient;
    private readonly IErrorService _errorService;
    private readonly string _tokenEndpoint;
    private readonly int _tokenRefreshThresholdSeconds;

    // Token opslag in geheugen (localStorage zou beter zijn voor echte apps)
    private string? _currentToken;
    private DateTime _tokenExpiredAt = DateTime.MinValue;

    private const string TOKEN_STORAGE_KEY = "jwt_token";
    private const string TOKEN_EXPIRY_STORAGE_KEY = "jwt_token_expiry";

    public JwtTokenManager(
        HttpClient httpClient,
        IErrorService errorService,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _errorService = errorService;

        // Lees JWT configuratie uit appsettings.json
        _tokenEndpoint = configuration["JwtSettings:TokenEndpoint"] ?? "http://localhost:8000/auth/token";
        _tokenRefreshThresholdSeconds = int.Parse(
            configuration["JwtSettings:RefreshThresholdSeconds"] ?? "60"
        );
    }

    /// <summary>
    /// Haalt huidige token op of vernieuwt deze indien nodig
    /// Dit is de hoofdmethode die door HttpClientWrapper wordt aangeroepen
    /// </summary>
    public async Task<string?> GetOrRefreshTokenAsync()
    {
        // Check of token nog geldig is
        if (!string.IsNullOrEmpty(_currentToken) && !IsTokenExpired())
        {
            return _currentToken;
        }

        // Token is verlopen of niet beschikbaar - probeer te vernieuwen
        return await RefreshTokenAsync();
    }

    /// <summary>
    /// Vernieuwt het JWT token door een aanvraag naar de token endpoint te doen
    /// </summary>
    private async Task<string?> RefreshTokenAsync()
    {
        try
        {
            System.Diagnostics.Debug.WriteLine($"[JWT] Token vernieuwen via {_tokenEndpoint}");

            // Verzend request naar token endpoint (geen auth vereist voor inital token)
            var response = await _httpClient.PostAsync(_tokenEndpoint, null);

            if (!response.IsSuccessStatusCode)
            {
                var errorMsg = await response.Content.ReadAsStringAsync();
                _errorService.HandleError(_errorService.CreateHttpError(
                    response,
                    $"JWT token refresh mislukt: {errorMsg}"
                ));
                return null;
            }

            // Parse response - verwacht { "token": "...jwt..." } of direct JWT string
            var responseContent = await response.Content.ReadAsStringAsync();

            // Probeer eerst als JSON object met "token" veld
            if (responseContent.StartsWith("{"))
            {
                try
                {
                    using var jsonDoc = System.Text.Json.JsonDocument.Parse(responseContent);
                    var root = jsonDoc.RootElement;
                    if (root.TryGetProperty("token", out var tokenElement))
                    {
                        _currentToken = tokenElement.GetString();
                    }
                }
                catch
                {
                    // Fallback als JSON parsing faalt
                    _currentToken = responseContent.Trim('"');
                }
            }
            else
            {
                // Direct JWT token als response
                _currentToken = responseContent;
            }

            if (string.IsNullOrEmpty(_currentToken))
            {
                _errorService.HandleError(_errorService.CreateExceptionError(
                    new InvalidOperationException("JWT token response leeg"),
                    "JWT token endpoint retourneerde geen geldig token"
                ));
                return null;
            }

            // Bereken token expiratie (15 minuten van nu)
            _tokenExpiredAt = DateTime.UtcNow.AddSeconds(900); // 15 minuten

            System.Diagnostics.Debug.WriteLine($"[JWT] Token succesvol vernieuwd, expireert op {_tokenExpiredAt:O}");

            return _currentToken;
        }
        catch (HttpRequestException ex)
        {
            _errorService.HandleError(_errorService.CreateExceptionError(
                ex,
                "Netwerkfout bij JWT token refresh"
            ));
            return null;
        }
        catch (Exception ex)
        {
            _errorService.HandleError(_errorService.CreateExceptionError(
                ex,
                "Onverwachte fout bij JWT token refresh"
            ));
            return null;
        }
    }

    /// <summary>
    /// Vernieuwt JWT token via RefreshToken endpoint
    /// Gebruikt refresh token uit HttpOnly cookie
    /// BIJGEWERKT: API v2 support (Mei 2026)
    /// </summary>
    public async Task<bool> RefreshTokenViaEndpointAsync()
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("[JWT] Refresh token aanvraag initiëren...");

            // POST naar RefreshToken endpoint (refresh token zit in HttpOnly cookie)
            var response = await _httpClient.PostAsync(
                $"{_tokenEndpoint.Replace("/auth/token", "")}/api/Authenticate/RefreshToken",
                null
            );

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"[JWT] RefreshToken response: {content}");

                try
                {
                    // Parse response naar ApiLogonResult
                    var result = System.Text.Json.JsonSerializer.Deserialize<Models.ApiLogonResult>(
                        content,
                        new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                    );

                    if (result?.JwtToken != null)
                    {
                        _currentToken = result.JwtToken;
                        _tokenExpiredAt = DateTime.UtcNow.AddSeconds(900); // 15 minuten
                        System.Diagnostics.Debug.WriteLine($"[JWT] ✓ Token succesvol vernieuwd");
                        return true;
                    }
                }
                catch (System.Text.Json.JsonException ex)
                {
                    System.Diagnostics.Debug.WriteLine($"[JWT] JSON parsing error: {ex.Message}");
                }
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"[JWT] ✗ RefreshToken failed: {response.StatusCode}");
                var error = _errorService.CreateHttpError(response, "Token refresh mislukt");
                _errorService.HandleError(error);
            }

            return false;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[JWT] ✗ Exception in RefreshTokenViaEndpointAsync: {ex.Message}");
            var error = _errorService.CreateExceptionError(ex, "Fout bij token refresh");
            _errorService.HandleError(error);
            return false;
        }
    }

    /// <summary>
    /// Revokes JWT token op backend (logout)
    /// Invalidates token op server-side
    /// BIJGEWERKT: API v2 support (Mei 2026)
    /// </summary>
    public async Task<bool> RevokeTokenAsync(string? tokenToRevoke = null)
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("[JWT] Token revocation initiëren...");

            var token = tokenToRevoke ?? _currentToken;
            if (string.IsNullOrEmpty(token))
            {
                System.Diagnostics.Debug.WriteLine("[JWT] Geen token om te revoken");
                return false;
            }

            // POST naar RevokeToken endpoint
            var request = new { token };
            var content = System.Net.Http.Json.JsonContent.Create(request);

            var response = await _httpClient.PostAsync(
                $"{_tokenEndpoint.Replace("/auth/token", "")}/api/Authenticate/RevokeToken",
                content
            );

            if (response.IsSuccessStatusCode)
            {
                System.Diagnostics.Debug.WriteLine("[JWT] ✓ Token succesvol ingetrokken");
                ClearToken();
                return true;
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"[JWT] ✗ Token revocation failed: {response.StatusCode}");
                var error = _errorService.CreateHttpError(response, "Token revocation mislukt");
                _errorService.HandleError(error);
                return false;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[JWT] ✗ Exception in RevokeTokenAsync: {ex.Message}");
            var error = _errorService.CreateExceptionError(ex, "Fout bij token revocation");
            _errorService.HandleError(error);
            return false;
        }
    }

    /// <summary>
    /// Controleert of token verlopen is
    /// Token wordt beschouwd als verlopen X seconden voor werkelijke expiratie
    /// </summary>
    private bool IsTokenExpired()
    {
        var expiryThreshold = DateTime.UtcNow.AddSeconds(_tokenRefreshThresholdSeconds);
        return _tokenExpiredAt <= expiryThreshold;
    }

    /// <summary>
    /// Haalt de huidige token op voor debugging/inspectie
    /// </summary>
    public string? GetCurrentToken()
    {
        return _currentToken;
    }

    /// <summary>
    /// Controleert of er een geldig token beschikbaar is
    /// </summary>
    public bool HasValidToken()
    {
        return !string.IsNullOrEmpty(_currentToken) && !IsTokenExpired();
    }

    /// <summary>
    /// Reinitialiseert de token manager (bijv. bij logout)
    /// </summary>
    public void ClearToken()
    {
        _currentToken = null;
        _tokenExpiredAt = DateTime.MinValue;
        System.Diagnostics.Debug.WriteLine("[JWT] Token gewist");
    }

    /// <summary>
    /// Controleert of token moet worden vernieuwd
    /// </summary>
    public bool ShouldRefreshToken()
    {
        return IsTokenExpired() && !string.IsNullOrEmpty(_currentToken);
    }
}
