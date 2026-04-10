namespace JoRPA.Blazor.Services;
using System.Net.Http.Json;
using JoRPA.Blazor.Models;
/// <summary>
/// Service for Site entity operations
/// </summary>
public sealed class SiteService
{
    private readonly ODataService _oDataService;
    private readonly ErrorService _errorService;
    private const string EntitySet = "Sites";
    public SiteService(ODataService oDataService, ErrorService errorService)
    {
        _oDataService = oDataService;
        _errorService = errorService;
    }
    /// <summary>
    /// Get all items
    /// </summary>
    public async Task<List<Site>?> GetAllAsync()
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("SiteService.GetAllAsync() - Starting API request");

            var response = await _oDataService.GetAsync(EntitySet);

            if (response?.IsSuccessStatusCode == true)
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine($"API Response Status: {response.StatusCode}");
                    var responseContent = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"API Response Body (first 500 chars): {responseContent.Substring(0, Math.Min(500, responseContent.Length))}");

                    var json = await response.Content.ReadAsAsync<ODataResponse<Site>>();
                    System.Diagnostics.Debug.WriteLine($"Deserialized {json?.Value?.Count ?? 0} sites");
                    return json?.Value;
                }
                catch (Exception deserializeEx)
                {
                    System.Diagnostics.Debug.WriteLine($"Deserialization error: {deserializeEx.Message}");
                    System.Diagnostics.Debug.WriteLine($"Stack trace: {deserializeEx.StackTrace}");
                    _errorService.HandleError(_errorService.CreateExceptionError(deserializeEx, "Sites deserialisatie mislukt"));
                    return null;
                }
            }

            if (response != null)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"API Error Response: {errorContent}");
                _errorService.HandleError(_errorService.CreateHttpError(response, $"Site ophalen mislukt: {response.StatusCode}"));
            }
            return null;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"SiteService.GetAllAsync() Exception: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            _errorService.HandleError(_errorService.CreateExceptionError(ex, "Fout bij ophalen items"));
            return null;
        }
    }
    /// <summary>
    /// Get item by ID with related data
    /// </summary>
    public async Task<Site?> GetByIdAsync(int id)
    {
        try
        {
            // Expand to include Reviews and Productions
            var response = await _oDataService.GetByIdAsync(EntitySet, id, "$expand=Review,Production");
            if (response?.IsSuccessStatusCode == true)
                return await response.Content.ReadAsAsync<Site>();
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
}
