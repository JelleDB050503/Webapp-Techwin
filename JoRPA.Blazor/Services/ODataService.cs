namespace JoRPA.Blazor.Services;

using System.Net.Http.Json;
using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services.Interfaces;

/// <summary>
/// Base OData Service - Foundation voor OData API communicatie
///
/// Verantwoordelijkheden:
/// 1. URL constructie met query parameters
/// 2. HTTP requests met retry logica
/// 3. Error handling
/// 4. Thread-safe operaties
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
    /// GET-aanvraag met optional languageId filtering
    /// </summary>
    public async Task<HttpResponseMessage> GetAsync(
        string entitySet,
        ODataQueryOptions? options = null,
        int? languageId = null)
    {
        var url = BuildODataUrl(entitySet, options);

        // Toevoegen van languageId parameter als deze opgegeven is
        if (languageId.HasValue)
        {
            var separator = url.Contains("?") ? "&" : "?";
            url += $"{separator}languageId={languageId}";
        }

        System.Diagnostics.Debug.WriteLine($"[ODataService] GET {url}");

        var response = await _httpClientFactory.GetWithRetryAsync(url);

        if (response != null)
        {
            System.Diagnostics.Debug.WriteLine($"[ODataService] Response status: {response.StatusCode}");
            if (response.IsSuccessStatusCode)
            {
                var content = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"[ODataService] Response content length: {content.Length}");
                System.Diagnostics.Debug.WriteLine($"[ODataService] Response: {content.Substring(0, Math.Min(200, content.Length))}...");
            }
        }
        else
        {
            System.Diagnostics.Debug.WriteLine($"[ODataService] No response received");
        }

        return response ?? new HttpResponseMessage(System.Net.HttpStatusCode.InternalServerError);
    }

    /// <summary>
    /// GET item op ID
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
    /// PATCH (gedeeltelijke update)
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
    /// </summary>
    public async Task<HttpResponseMessage> DeleteAsync(
        string entitySet,
        string id)
    {
        var url = $"{_apiBaseUrl}/{_odataRoot}/{entitySet}({id})";
        return await _httpClientFactory.DeleteWithRetryAsync(url) ?? new HttpResponseMessage(System.Net.HttpStatusCode.InternalServerError);
    }
}
