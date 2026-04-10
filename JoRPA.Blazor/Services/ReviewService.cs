namespace JoRPA.Blazor.Services;
using System.Net.Http.Json;
using JoRPA.Blazor.Models;
/// <summary>
/// Service for Review entity operations
/// </summary>
public sealed class ReviewService
{
    private readonly ODataService _oDataService;
    private readonly ErrorService _errorService;
    private const string EntitySet = "Reviews";
    public ReviewService(ODataService oDataService, ErrorService errorService)
    {
        _oDataService = oDataService;
        _errorService = errorService;
    }
    /// <summary>
    /// Get all items
    /// </summary>
    public async Task<List<Review>?> GetAllAsync()
    {
        try
        {
            var response = await _oDataService.GetAsync(EntitySet);
            if (response?.IsSuccessStatusCode == true)
            {
                var json = await response.Content.ReadAsAsync<ODataResponse<Review>>();
                return json?.Value;
            }
            if (response != null)
            {
                _errorService.HandleError(_errorService.CreateHttpError(response, "Review ophalen mislukt"));
            }
            return null;
        }
        catch (Exception ex)
        {
            _errorService.HandleError(_errorService.CreateExceptionError(ex, "Fout bij ophalen items"));
            return null;
        }
    }
    /// <summary>
    /// Get item by ID
    /// </summary>
    public async Task<Review?> GetByIdAsync(int id)
    {
        try
        {
            var response = await _oDataService.GetByIdAsync(EntitySet, id);
            if (response?.IsSuccessStatusCode == true)
                return await response.Content.ReadAsAsync<Review>();
            if (response != null)
            {
                _errorService.HandleError(_errorService.CreateHttpError(response, $"Item {id} niet gevonden"));
            }
            return null;
        }
        catch (Exception ex)
        {
            _errorService.HandleError(_errorService.CreateExceptionError(ex, $"Fout bij ophalen item {id}"));
            return null;
        }
    }

    /// <summary>
    /// Get all reviews for a specific site by filtering on SiteId
    /// OData filter: /Reviews?$filter=SiteId eq 48
    /// </summary>
    public async Task<List<Review>?> GetBySiteIdAsync(int siteId)
    {
        try
        {
            System.Diagnostics.Debug.WriteLine($"ReviewService.GetBySiteIdAsync({siteId}) - Starting");

            // Build filter query string
            var options = new ODataQueryOptions
            {
                Filter = $"SiteId eq {siteId}"
            };

            var response = await _oDataService.GetAsync(EntitySet, options);

            if (response?.IsSuccessStatusCode == true)
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine($"✓ Reviews Response Status: {response.StatusCode}");
                    var json = await response.Content.ReadAsAsync<ODataResponse<Review>>();
                    var reviewCount = json?.Value?.Count ?? 0;
                    System.Diagnostics.Debug.WriteLine($"✓ Loaded {reviewCount} reviews for Site {siteId}");
                    return json?.Value;
                }
                catch (Exception deserializeEx)
                {
                    System.Diagnostics.Debug.WriteLine($"✗ Reviews deserialization error: {deserializeEx.Message}");
                    _errorService.HandleError(_errorService.CreateExceptionError(deserializeEx, "Reviews deserialisatie mislukt"));
                    return null;
                }
            }

            if (response != null)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"✗ Reviews API error: {response.StatusCode} - {errorContent}");
                _errorService.HandleError(_errorService.CreateHttpError(response, $"Reviews ophalen mislukt: {response.StatusCode}"));
            }
            return null;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"✗ ReviewService.GetBySiteIdAsync() Exception: {ex.Message}");
            _errorService.HandleError(_errorService.CreateExceptionError(ex, "Fout bij ophalen reviews"));
            return null;
        }
    }
}