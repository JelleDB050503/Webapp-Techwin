namespace JoRPA.Blazor.Services;
using System.Net.Http.Json;
using JoRPA.Blazor.Models;
/// <summary>
/// Service for Customer entity operations
/// </summary>
public sealed class CustomerService
{
    private readonly ODataService _oDataService;
    private readonly ErrorService _errorService;
    private const string EntitySet = "Customers";
    public CustomerService(ODataService oDataService, ErrorService errorService)
    {
        _oDataService = oDataService;
        _errorService = errorService;
    }
    /// <summary>
    /// Get all items
    /// </summary>
    public async Task<List<Customer>?> GetAllAsync()
    {
        try
        {
            var response = await _oDataService.GetAsync(EntitySet);
            if (response?.IsSuccessStatusCode == true)
            {
                var json = await response.Content.ReadAsAsync<ODataResponse<Customer>>();
                return json?.Value;
            }
            if (response != null)
            {
                _errorService.HandleError(_errorService.CreateHttpError(response, "Customer ophalen mislukt"));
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
    public async Task<Customer?> GetByIdAsync(int id)
    {
        try
        {
            var response = await _oDataService.GetByIdAsync(EntitySet, id);
            if (response?.IsSuccessStatusCode == true)
                return await response.Content.ReadAsAsync<Customer>();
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
