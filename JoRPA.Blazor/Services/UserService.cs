using JoRPA.Blazor.Models;

namespace JoRPA.Blazor.Services;

/// <summary>
/// Service voor het beheren van gebruikersgegevens via OData API
/// Haalt gebruikers op van de backend in plaats van hardcoded data
/// </summary>
public sealed class UserService
{
    private readonly ODataService _oDataService;
    private readonly ErrorService _errorService;
    private const string EntitySet = "Users";

    public UserService(ODataService oDataService, ErrorService errorService)
    {
        _oDataService = oDataService;
        _errorService = errorService;
    }

    /// <summary>
    /// Haalt alle gebruikers op van de API
    /// </summary>
    public async Task<List<User>?> GetAllAsync()
    {
        try
        {
            var response = await _oDataService.GetAsync(EntitySet);
            if (response?.IsSuccessStatusCode == true)
            {
                var json = await response.Content.ReadAsAsync<ODataResponse<User>>();
                return json?.Value;
            }
            if (response != null)
            {
                _errorService.HandleError(_errorService.CreateHttpError(response, "Gebruikers ophalen mislukt"));
            }
            return null;
        }
        catch (Exception ex)
        {
            _errorService.HandleError(_errorService.CreateExceptionError(ex, "Fout bij ophalen gebruikers"));
            return null;
        }
    }

    /// <summary>
    /// Haalt een specifieke gebruiker op
    /// </summary>
    public async Task<User?> GetByIdAsync(string id)
    {
        try
        {
            var options = new ODataQueryOptions
            {
                Filter = $"Id eq '{id}'"
            };
            var response = await _oDataService.GetAsync(EntitySet, options);
            if (response?.IsSuccessStatusCode == true)
            {
                var json = await response.Content.ReadAsAsync<ODataResponse<User>>();
                return json?.Value?.FirstOrDefault();
            }
            if (response != null)
            {
                _errorService.HandleError(_errorService.CreateHttpError(response, $"Gebruiker {id} niet gevonden"));
            }
            return null;
        }
        catch (Exception ex)
        {
            _errorService.HandleError(_errorService.CreateExceptionError(ex, $"Fout bij ophalen gebruiker {id}"));
            return null;
        }
    }
}


