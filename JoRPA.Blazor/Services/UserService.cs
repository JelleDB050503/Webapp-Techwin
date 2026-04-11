using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services.Base;

namespace JoRPA.Blazor.Services;

/// <summary>
/// Service voor het beheren van gebruikersgegevens via OData API
/// Haalt gebruikers op van de backend in plaats van hardcoded data
/// Inherits common CRUD operations from BaseEntityService
/// Provides custom GetByIdAsync for string-based user IDs
///
/// TODO: Dit service moet worden geïntegreerd om hardcoded data in ConfigurationService te vervangen
/// TODO: User authentication flow moet volledig worden geimplementeerd
/// </summary>
public sealed class UserService : BaseEntityService<User>
{
    /// <summary>
    /// Initialize User service with OData and error handling
    /// </summary>
    public UserService(ODataService oDataService, ErrorService errorService)
        : base(oDataService, errorService, "Users")
    {
    }

    /// <summary>
    /// Haalt een specifieke gebruiker op (string-based ID)
    /// </summary>
    public async Task<User?> GetByIdAsync(string id)
    {
        try
        {
            var options = new ODataQueryOptions
            {
                Filter = $"Id eq '{id}'"
            };
            var response = await ODataService.GetAsync(EntitySet, options);
            if (response?.IsSuccessStatusCode == true)
            {
                var json = await response.Content.ReadAsAsync<ODataResponse<User>>();
                return json?.Value?.FirstOrDefault();
            }
            if (response != null)
            {
                ErrorService.HandleError(ErrorService.CreateHttpError(response, $"Gebruiker {id} niet gevonden"));
            }
            return null;
        }
        catch (Exception ex)
        {
            ErrorService.HandleError(ErrorService.CreateExceptionError(ex, $"Fout bij ophalen gebruiker {id}"));
            return null;
        }
    }
}


