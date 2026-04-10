namespace JoRPA.Blazor.Services;
using System.Net.Http.Json;
using JoRPA.Blazor.Models;
/// <summary>
/// Service for Production entity operations
/// </summary>
public sealed class ProductionService
{
    private readonly ODataService _oDataService;
    private readonly ErrorService _errorService;
    private const string EntitySet = "Productions";
    public ProductionService(ODataService oDataService, ErrorService errorService)
    {
        _oDataService = oDataService;
        _errorService = errorService;
    }
    /// <summary>
    /// Get all productions
    /// </summary>
    public async Task<List<Production>?> GetAllAsync()
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("ProductionService.GetAllAsync() - Starting API request");

            var response = await _oDataService.GetAsync(EntitySet);

            if (response?.IsSuccessStatusCode == true)
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine($"API Response Status: {response.StatusCode}");
                    var responseContent = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"API Response Body (first 500 chars): {responseContent.Substring(0, Math.Min(500, responseContent.Length))}");

                    var json = await response.Content.ReadAsAsync<ODataResponse<Production>>();
                    System.Diagnostics.Debug.WriteLine($"Deserialized {json?.Value?.Count ?? 0} productions");
                    return json?.Value;
                }
                catch (Exception deserializeEx)
                {
                    System.Diagnostics.Debug.WriteLine($"Deserialization error: {deserializeEx.Message}");
                    System.Diagnostics.Debug.WriteLine($"Stack trace: {deserializeEx.StackTrace}");
                    _errorService.HandleError(_errorService.CreateExceptionError(deserializeEx, "Productions deserialisatie mislukt"));
                    return null;
                }
            }

            if (response != null)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"API Error Response: {errorContent}");
                _errorService.HandleError(_errorService.CreateHttpError(response, $"Productie ophalen mislukt: {response.StatusCode}"));
            }
            return null;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"ProductionService.GetAllAsync() Exception: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            _errorService.HandleError(_errorService.CreateExceptionError(ex, "Fout bij ophalen producties"));
            return null;
        }
    }
    /// <summary>
    /// Get production by ID
    /// </summary>
    public async Task<Production?> GetByIdAsync(int id)
    {
        try
        {
            var response = await _oDataService.GetByIdAsync(EntitySet, id);
            if (response?.IsSuccessStatusCode == true)
                return await response.Content.ReadAsAsync<Production>();
            if (response != null)
            {
                _errorService.HandleError(_errorService.CreateHttpError(response, "Productie {id} niet gevonden"));
            }
            return null;
        }
        catch (Exception ex)
        {
            _errorService.HandleError(_errorService.CreateExceptionError(ex, "Fout bij ophalen productie {id}"));
            return null;
        }
    }
    /// <summary>
    /// Update production (PATCH)
    /// </summary>
    public async Task<Production?> UpdateAsync(int id, Production production)
    {
        try
        {
            var response = await _oDataService.PatchAsync(EntitySet, id, production);
            if (response?.IsSuccessStatusCode == true)
                return await response.Content.ReadAsAsync<Production>();
            if (response != null)
            {
                _errorService.HandleError(_errorService.CreateHttpError(response, "Productie bijwerken mislukt"));
            }
            return null;
        }
        catch (Exception ex)
        {
            _errorService.HandleError(_errorService.CreateExceptionError(ex, "Fout bij bijwerken productie"));
            return null;
        }
    }
}
public class ODataResponse<T>
{
    public List<T>? Value { get; set; } = [];
}
