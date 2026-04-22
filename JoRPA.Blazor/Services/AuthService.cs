using System.Net.Http.Json;
using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services.Interfaces;

/// <summary>
/// Verificatieservice die PIN-gebaseerde inlog afhandelt
/// Verzendt verificatieaanvragen naar backend API voor veilige serverzijde PIN-hashing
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
    /// Registreert een nieuwe PIN voor een gebruiker (EERSTE INLOG)
    /// Verzendt PIN als platte tekst via HTTPS naar backend voor veilige serverzijde hashing
    /// </summary>
    public async Task<bool> RegisterNewPinAsync(string userId, string plainPin)
    {
        try
        {
            // Verzend PIN als platte tekst via HTTPS - backend verwerkt hashing veilig
            var request = new { userId, pin = plainPin };
            var apiUrl = GetApiUrl();
            var response = await _http.PostAsJsonAsync($"{apiUrl}/api/auth/register-pin", request);

            if (response.IsSuccessStatusCode)
            {
                return true;
            }

            // Log HTTP-fout
            var error = _errorService?.CreateHttpError(response, "PIN-registratie mislukt");
            _errorService?.HandleError(error!);
            return false;
        }
        catch (HttpRequestException ex)
        {
            // Netwerkfout
            var error = _errorService?.CreateExceptionError(ex, "Netwerkfout bij PIN-registratie");
            _errorService?.HandleError(error!);
            return false;
        }
        catch (TaskCanceledException)
        {
            // Time-out
            var error = _errorService?.CreateTimeoutError("PIN-registratie time-out");
            _errorService?.HandleError(error!);
            return false;
        }
        catch (Exception ex)
        {
            // Generieke fout
            var error = _errorService?.CreateExceptionError(ex, "Onverwachte fout bij PIN-registratie");
            _errorService?.HandleError(error!);
            return false;
        }
    }

    /// <summary>
    /// Verifieert PIN tegen backend
    /// DEBUG MODE: ELKE PIN WORDT GEACCEPTEERD VOOR DEMO!
    /// </summary>
    public async Task<bool> VerifyPinAsync(string userId, string plainPin)
    {
        try
        {
#if DEBUG
            System.Diagnostics.Debug.WriteLine($"AuthService.VerifyPinAsync - DEBUG DEMO MODE");
            System.Diagnostics.Debug.WriteLine($"✓ ALLE PINCODES GEACCEPTEERD!");
            System.Diagnostics.Debug.WriteLine($"  Gebruiker: {userId}");
            System.Diagnostics.Debug.WriteLine($"  Ingevoerde PIN/Code: {plainPin}");
            System.Diagnostics.Debug.WriteLine($"✓ TOEGANG VERLEEND - DEMO MODE 🎉");

            // Demo mode: Altijd true (alle codes werken)
            return await Task.FromResult(true);
#else
            // Production mode: verzend naar backend
            System.Diagnostics.Debug.WriteLine($"PIN-verificatieverzoek naar backend API verzenden...");
            try
            {
                // PIN-verificatieverzoek naar backend verzenden
                var request = new { userId, pin = plainPin };
                var apiUrl = GetApiUrl();
                var endpoint = $"{apiUrl}/api/auth/verify-pin";

                var response = await _http.PostAsJsonAsync(endpoint, request);

                return response.IsSuccessStatusCode;
            }
            catch (HttpRequestException ex)
            {
                var error = _errorService?.CreateExceptionError(ex, "Netwerkfout tijdens PIN-verificatie");
                _errorService?.HandleError(error!);
                return false;
            }
            catch (TaskCanceledException)
            {
                var error = _errorService?.CreateTimeoutError("PIN-verificatie time-out");
                _errorService?.HandleError(error!);
                return false;
            }
            catch (Exception ex)
            {
                var error = _errorService?.CreateExceptionError(ex);
                _errorService?.HandleError(error!);
                return false;
            }
#endif
        }
        catch (Exception ex)
        {
            var error = _errorService?.CreateExceptionError(ex, "Onverwachte fout in PIN-verificatie");
            _errorService?.HandleError(error!);
            return false;
        }
    }
}

