using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services.Interfaces;

namespace JoRPA.Blazor.Services;

/// <summary>
/// Service voor Site OData operaties MET JWT authenticatie
///
/// GOED NIEUWS: Je hoeft hier NIETS te wijzigen!
/// JWT token wordt automatisch beheerd door JwtTokenManager en HttpClientWrapper.
///
/// Dit is slechts een voorbeeld als je handmatig JWT tokens wilt gebruiken.
/// </summary>
public class SiteServiceJwtExample
{
    private readonly IODataService _oDataService;
    private readonly JwtTokenManager _tokenManager;
    private readonly IErrorService _errorService;

    public SiteServiceJwtExample(
        IODataService oDataService,
        JwtTokenManager tokenManager,
        IErrorService errorService)
    {
        _oDataService = oDataService;
        _tokenManager = tokenManager;
        _errorService = errorService;
    }

    /// <summary>
    /// VOORBEELD: Handmatig JWT token ophalen voor debugging
    ///
    /// OPMERKING: Je hoeft dit NIET te doen - tokens worden automatisch beheerd!
    /// Dit is slechts voor debugging/inspectie.
    /// </summary>
    public async Task<string?> GetCurrentTokenForDebugAsync()
    {
        // Zorg dat we een geldig token hebben (vernieuw indien nodig)
        await _tokenManager.GetOrRefreshTokenAsync();

        // Haal current token op (kan null zijn als refresh mislukt)
        return _tokenManager.GetCurrentToken();
    }

    /// <summary>
    /// VOORBEELD: Check token status
    /// </summary>
    public bool IsTokenValid()
    {
        return _tokenManager.HasValidToken();
    }

    /// <summary>
    /// VOORBEELD: Logout procedure - zet token op null
    /// </summary>
    public void Logout()
    {
        _tokenManager.ClearToken();
        System.Diagnostics.Debug.WriteLine("[SiteService] User logged out - token cleared");
    }

    /// <summary>
    /// VOORBEELD: Get all sites - JWT wordt AUTOMATISCH toegevoegd
    ///
    /// Dit werkt hetzelfde als SiteService.GetAllSitesAsync()
    /// De JWT token management is transparant!
    /// </summary>
    public async Task<string?> GetAllSitesRawAsync()
    {
        try
        {
            // Achter de schermen gebeurt dit:
            // 1. JwtTokenManager.GetOrRefreshTokenAsync() checkt token
            // 2. Token wordt automatisch aan Authorization header toegevoegd
            // 3. Request naar /OData/Sites wordt verzonden
            // 4. Antwoord wordt geparset

            var response = await _oDataService.GetAsync("Sites");

            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }

            return null;
        }
        catch (Exception ex)
        {
            _errorService.HandleError(_errorService.CreateExceptionError(
                ex,
                "Fout bij ophalen sites"
            ));
            return null;
        }
    }
}


