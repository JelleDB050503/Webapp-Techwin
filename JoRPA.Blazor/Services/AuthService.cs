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
            var response = await _http.PostAsJsonAsync($"{apiUrl}/api/Authenticate/LogOn", request);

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
    /// Verzendt PIN als platte tekst via HTTPS - backend valideert veilig
    /// PIN-verificatie wordt altijd serverzijde afgehandeld voor beveiliging
    /// </summary>
    public async Task<bool> VerifyPinAsync(string userId, string plainPin)
    {
        try
        {
#if DEBUG
            System.Diagnostics.Debug.WriteLine($"AuthService.VerifyPinAsync - GebruikersId: {userId}, PIN: {plainPin}");

            // TESTMODUS: Lokale verificatie voor beheerder
            // Beheerder PIN: 12345 (Bcrypt-hash: $2a$11$A.qjJsVtPbNu5..VmqkuJeOpyXuEZMvqQiA5Bi5IExLvKH1hzJbmy)
            if (userId == "0") // Beheerder gebruikersid
            {
                System.Diagnostics.Debug.WriteLine($"✓ Testmodus: Beheerder PIN lokaal verifiëren met Bcrypt");

                try
                {
                    // Beheerder PIN-hash voor "12345"
                    string adminPinHash = "$2a$11$A.qjJsVtPbNu5..VmqkuJeOpyXuEZMvqQiA5Bi5IExLvKH1hzJbmy";

                    System.Diagnostics.Debug.WriteLine($"  Ingevoerde PIN: '{plainPin}'");
                    System.Diagnostics.Debug.WriteLine($"  Verwachte PIN: '12345'");

                    // Bcrypt gebruiken om PIN te verifiëren tegen opgeslagen hash
                    bool pinMatches = BCrypt.Net.BCrypt.Verify(plainPin, adminPinHash);

                    if (pinMatches)
                    {
                        System.Diagnostics.Debug.WriteLine($"✓ Beheerder PIN met succes geverifieerd met Bcrypt (lokale testmodus)");
                        return true;
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"✗ Verificatie beheerder PIN mislukt - Bcrypt-hash komt niet overeen");
                        return false;
                    }
                }
                catch (Exception bcryptEx)
                {
                    System.Diagnostics.Debug.WriteLine($"✗ Bcrypt-verificatiefout: {bcryptEx.Message}");
                    return false;
                }
            }
#endif
            System.Diagnostics.Debug.WriteLine($"PIN-verificatieverzoek naar backend API verzenden...");
            try
            {
                // PIN-verificatieverzoek naar backend verzenden
                var request = new { userId, pin = plainPin };
                var apiUrl = GetApiUrl();
                var endpoint = $"{apiUrl}/api/Authenticate/LogOn";

#if DEBUG
                System.Diagnostics.Debug.WriteLine($"  Eindpunt: {endpoint}");
#endif
                var response = await _http.PostAsJsonAsync(endpoint, request);

#if DEBUG
                System.Diagnostics.Debug.WriteLine($"  Antwoordstatus: {response.StatusCode}");
#endif

                if (!response.IsSuccessStatusCode)
                {
#if DEBUG
                    var responseContent = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"  Foutantwoord: {responseContent}");
#endif

                    var error = _errorService?.CreateHttpError(response, "PIN-verificatie mislukt");
                    _errorService?.HandleError(error!);
                }
#if DEBUG
                else
                {
                    System.Diagnostics.Debug.WriteLine($"✓ PIN geverifieerd door backend");
                }
#endif

                return response.IsSuccessStatusCode;
            }
            catch (HttpRequestException ex)
            {
#if DEBUG
                System.Diagnostics.Debug.WriteLine($"✗ Netwerkfout: {ex.Message}");
#endif
                var error = _errorService?.CreateExceptionError(ex, "Netwerkfout tijdens PIN-verificatie");
                _errorService?.HandleError(error!);
                return false;
            }
            catch (TaskCanceledException)
            {
#if DEBUG
                System.Diagnostics.Debug.WriteLine($"✗ Time-out tijdens PIN-verificatie");
#endif
                var error = _errorService?.CreateTimeoutError("PIN-verificatie time-out");
                _errorService?.HandleError(error!);
                return false;
            }
            catch (Exception ex)
            {
#if DEBUG
                System.Diagnostics.Debug.WriteLine($"✗ Uitzondering: {ex.Message}");
#endif
                var error = _errorService?.CreateExceptionError(ex);
                _errorService?.HandleError(error!);
                return false;
            }
        }
        catch (Exception ex)
        {
            var error = _errorService?.CreateExceptionError(ex, "Onverwachte fout in PIN-verificatie");
            _errorService?.HandleError(error!);
            return false;
        }
    }
}

