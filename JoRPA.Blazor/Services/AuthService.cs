using System.Net.Http.Json;
using System.Text.Json;
using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services.Interfaces;

/// <summary>
/// Authenticatieservice - Username/Password-gebaseerde inlog
/// Verzendt authenticatieaanvragen naar backend API met JWT-token management
/// BIJGEWERKT: PIN-gebaseerde inlog vervangen door Username/Password (Mei 2026)
/// </summary>
public class AuthService
{
    private readonly IHttpClientWrapper _http;
    private readonly IConfiguration? _config;
    private readonly IErrorService? _errorService;
    private readonly JsonSerializerOptions _jsonOptions;

    public AuthService(IHttpClientWrapper http, IConfiguration? config = null, IErrorService? errorService = null)
    {
        _http = http;
        _config = config;
        _errorService = errorService;
        _jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
    }

    /// <summary>
    /// Haalt de API-basis-URL op uit de configuratie
    /// </summary>
    private string GetApiUrl()
    {
        // Probeer eerst uit configuratie op te halen
        if (_config != null)
        {
            var baseUrl = _config["ApiSettings:BaseUrl"];
            if (!string.IsNullOrEmpty(baseUrl))
                return baseUrl;
        }

        // Ontwikkelings-/fallback-afhandeling
#if DEBUG
        // In foutopsporingmodus, localhost als fallback gebruiken
        return "http://localhost:8000";
#else
        // In productie is configuratie vereist
        throw new InvalidOperationException("ApiSettings:BaseUrl is verplicht in productie. Configureer de API-basis-URL in appsettings.json.");
#endif
    }

    /// <summary>
    /// Authenticeert gebruiker met username en password
    /// Retourneert JWT token en refresh token voor sessie
    /// GEWIJZIGD: PIN-verificatie vervangen door username/password (API-update)
    /// </summary>
    public async Task<ApiLogonResult> LogOnAsync(string username, string password)
    {
        try
        {
            var request = new { username, password };
            var apiUrl = GetApiUrl();
            var response = await _http.PostAsJsonAsync($"{apiUrl}/api/Authenticate/LogOn", request);

            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                var result = JsonSerializer.Deserialize<ApiLogonResult>(content, _jsonOptions);

                if (result != null && !string.IsNullOrEmpty(result.JwtToken))
                {
                    return result;
                }
            }

            // Log HTTP-fout
            var error = _errorService?.CreateHttpError(response, "Authenticatie mislukt - controleer gebruikersnaam en wachtwoord");
            _errorService?.HandleError(error!);
            return null;
        }
        catch (HttpRequestException ex)
        {
            // Netwerkfout
            var error = _errorService?.CreateExceptionError(ex, "Netwerkfout bij authenticatie");
            _errorService?.HandleError(error!);
            return null;
        }
        catch (TaskCanceledException)
        {
            // Time-out
            var error = _errorService?.CreateTimeoutError("Authenticatieverzoek time-out");
            _errorService?.HandleError(error!);
            return null;
        }
        catch (Exception ex)
        {
            // Generieke fout
            var error = _errorService?.CreateExceptionError(ex, "Onverwachte fout bij authenticatie");
            _errorService?.HandleError(error!);
            return null;
        }
    }

    /// <summary>
    /// ❌ DEPRECATED - Vervangen door LogOnAsync
    /// PIN-verificatie wordt niet meer ondersteund
    /// </summary>
    [Obsolete("PIN-verificatie niet meer ondersteund. Gebruik LogOnAsync in plaats daarvan.")]
    public async Task<bool> VerifyPinAsync(string userId, string plainPin)
    {
        throw new NotSupportedException("PIN-based authentication is no longer supported. Use LogOnAsync instead.");
    }
}

