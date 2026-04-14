namespace JoRPA.Blazor.Services;

using System.Net.Http.Json;
using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services.Interfaces;

/// <summary>
/// Base OData Service - Foundation voor alle OData API communicatie
///
/// VERANTWOORDELIJKHEDEN:
/// 1. Bouwen van OData URLs met querystring parameters
/// 2. HTTP requests uitvoeren via HttpClientFactory
/// 3. Error handling en retry logica
/// 4. Thread-safe operaties
///
/// MEMORY MANAGEMENT:
/// - HttpClientFactory beheert connection pooling
/// - Response messages worden proper disposed
/// - No static references of data
///
/// ODATA SUPPORT:

/// - $filter - Server-side filtering
/// - $orderby - Server-side sorting
/// - $skip/$top - Pagination
/// - $select - Column selection
/// - $expand - Related entity loading
/// - $count - Record counting
///
/// EXAMPLE:
/// var options = new ODataQueryOptions
/// {
///     Filter = "Name eq 'Amsterdam'",
///     OrderBy = "Name",
///     Skip = 0,
///     Top = 50
/// };
/// var response = await oDataService.GetAsync("Sites", options);
/// </summary>
public class ODataService : IODataService
{
    private readonly HttpClientFactory _httpClientFactory;
    private readonly ErrorService _errorService;
    private readonly string _apiBaseUrl;
    private readonly string _odataRoot;

    /// <summary>
    /// Constructor - Injecteert dependencies
    /// </summary>
    public ODataService(
        HttpClientFactory httpClientFactory,
        ErrorService errorService,
        IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _errorService = errorService;

        // Lees API configuratie uit appsettings.json
        _apiBaseUrl = configuration["ApiSettings:BaseUrl"] ?? "http://localhost:8000";
        _odataRoot = configuration["ApiSettings:ODataRoot"] ?? "OData";
    }

    /// <summary>
    /// Bouwen van complete OData URL met query options
    ///
    /// Voorbeeld output:
    /// http://localhost:8000/OData/Sites?$filter=City eq 'Amsterdam'&$top=50
    ///
    /// PARAMETERS:
    /// - entitySet: Naam van OData entity set (bv: "Sites", "Productions")
    /// - options: OData query opties (filter, sort, pagination, etc)
    ///
    /// RETURNS: Complete URL gereed voor HTTP request
    /// </summary>
    private string BuildODataUrl(string entitySet, ODataQueryOptions? options = null)
    {
        var baseUrl = $"{_apiBaseUrl}/{_odataRoot}/{entitySet}";
        if (options != null)
        {
            return baseUrl + options.ToString();
        }
        return baseUrl;
    }

    /// <summary>
    /// GET-aanvraag met OData-ondersteuning
    ///
    /// STROOM:
    /// 1. URL samenstellen met OData-opties
    /// 2. GET uitvoeren via HttpClientFactory (met retry)
    /// 3. Antwoord retourneren (aanroeper deserialisatie)
    ///
    /// UITZONDERINGSAFHANDELING:
    /// - Netwerkfouten → Opnieuw proberen 3x
    /// - Time-out → Opnieuw proberen 3x
    /// - HTTP-fouten (4xx, 5xx) → Geen opnieuw proberen
    ///
    /// GEHEUGEN:
    /// - Antwoord moet door aanroeper worden verwijderd!
    ///
    /// VOORBEELD:
    /// var response = await oDataService.GetAsync("Sites");
    /// if (response?.IsSuccessStatusCode == true)
    /// {
    ///     var json = await response.Content.ReadAsAsync<ODataResponse<Site>>();
    /// }
    /// </summary>
    public async Task<HttpResponseMessage> GetAsync(
        string entitySet,
        ODataQueryOptions? options = null)
    {
        var url = BuildODataUrl(entitySet, options);
        return await _httpClientFactory.GetWithRetryAsync(url) ?? new HttpResponseMessage(System.Net.HttpStatusCode.InternalServerError);
    }

    /// <summary>
    /// GET enkel item op ID met optioneel uitbreiden
    ///
    /// OData-syntaxis: /OData/Sites(1)?$expand=Review,Production
    ///
    /// VOORBEELD:
    /// var response = await oDataService.GetByIdAsync("Sites", 123, "$expand=Review,Production");
    /// var site = await response.Content.ReadAsAsync<Site>();
    /// </summary>
    public async Task<HttpResponseMessage?> GetByIdAsync(string entitySet, int id, string? expand = null)
    {
        var url = $"{_apiBaseUrl}/{_odataRoot}/{entitySet}({id})";
        if (!string.IsNullOrEmpty(expand))
        {
            url += $"?{expand}";
        }
        System.Diagnostics.Debug.WriteLine($"GetByIdAsync URL: {url}");
        return await _httpClientFactory.GetWithRetryAsync(url);
    }

    /// <summary>
    /// PATCH (gedeeltelijke update) - Update subset van eigenschappen
    ///
    /// BEST PRACTICE: PATCH gebruiken voor updates (niet PUT)
    /// - PATCH: Update enkele velden
    /// - PUT: Vervang gehele entiteit
    ///
    /// VOORBEELD:
    /// var siteUpdate = new { Name = "New Name" };
    /// var response = await oDataService.PatchAsync("Sites", 1, siteUpdate);
    ///
    /// GEHEUGEN:
    /// - JsonContent automatisch verwijderd
    /// </summary>
    public async Task<HttpResponseMessage> PatchAsync<T>(
        string entitySet,
        string id,
        T data)
    {
        var url = $"{_apiBaseUrl}/{_odataRoot}/{entitySet}({id})";
        var content = JsonContent.Create(data);
        return await _httpClientFactory.PatchWithRetryAsync(url, content) ?? new HttpResponseMessage(System.Net.HttpStatusCode.InternalServerError);
    }

    /// <summary>
    /// POST (nieuw record aanmaken)
    ///
    /// VOORBEELD:
    /// var newSite = new Site { Name = "Amsterdam", Address = "..." };
    /// var response = await oDataService.PostAsync("Sites", newSite);
    ///
    /// RETOURNEERT: Antwoord met Location-header (nieuwe ID)
    /// </summary>
    public async Task<HttpResponseMessage> PostAsync<T>(
        string entitySet,
        T data)
    {
        var url = $"{_apiBaseUrl}/{_odataRoot}/{entitySet}";
        var content = JsonContent.Create(data);
        return await _httpClientFactory.PostWithRetryAsync(url, content) ?? new HttpResponseMessage(System.Net.HttpStatusCode.InternalServerError);
    }

    /// <summary>
    /// DELETE (record verwijderen)
    ///
    /// VOORBEELD:
    /// var response = await oDataService.DeleteAsync("Sites", 1);
    /// </summary>
    public async Task<HttpResponseMessage> DeleteAsync(
        string entitySet,
        string id)
    {
        var url = $"{_apiBaseUrl}/{_odataRoot}/{entitySet}({id})";
        return await _httpClientFactory.DeleteWithRetryAsync(url) ?? new HttpResponseMessage(System.Net.HttpStatusCode.InternalServerError);
    }
}


