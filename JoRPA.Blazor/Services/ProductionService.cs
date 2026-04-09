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
            var response = await _oDataService.GetAsync(EntitySet);
            if (response?.IsSuccessStatusCode == true)
            {
                var json = await response.Content.ReadAsAsync<ODataResponse<Production>>();
                return json?.Value;
            }
            if (response != null)
            {
                _errorService.HandleError(_errorService.CreateHttpError(response, "Productie ophalen mislukt"));
            }
            return null;
        }
        catch (Exception ex)
        {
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
