using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services.Base;
using JoRPA.Blazor.Services.Interfaces;

namespace JoRPA.Blazor.Services;

/// <summary>
/// Service voor het beheren van gebruikersgegevens via OData API
/// Haalt gebruikers op van de backend in plaats van hardcoded data
/// Inherits common CRUD operations from BaseEntityService
/// Provides custom GetByIdAsync for string-based user IDs
///
/// INTEGRATION NOTE: This service replaces hardcoded user data from ConfigurationService.
/// Current status: GetByIdAsync is implemented for fetching individual users.
/// Full authentication flow integration is handled by AuthService.
/// Update RoleSelection page to use this service instead of ConfigurationService for user lists.
/// </summary>
public class UserService : BaseEntityService<User>, IUserService
{
    /// <summary>
    /// Initialize User service with OData and error handling
    /// </summary>
    public UserService(IODataService oDataService, IErrorService errorService)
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
            var escapedId = id.Replace("'", "''"); // Escape single quotes for OData
            var options = new ODataQueryOptions
            {
                Filter = $"Id eq '{escapedId}'"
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

    public async Task<List<User>> GetAllUsersAsync()
    {
        try
        {
            var response = await ODataService.GetAsync(EntitySet);
            if (response?.IsSuccessStatusCode == true)
            {
                var json = await response.Content.ReadAsAsync<ODataResponse<User>>();
                return json?.Value ?? new List<User>();
            }
            if (response != null)
            {
                ErrorService.HandleError(ErrorService.CreateHttpError(response, "Fout bij ophalen gebruikers"));
            }
            return new List<User>();
        }
        catch (Exception ex)
        {
            ErrorService.HandleError(ErrorService.CreateExceptionError(ex, "Fout bij ophalen gebruikers"));
            return new List<User>();
        }
    }

    /// <summary>
    /// Explicit implementation of IUserService.UpdateAsync to satisfy interface contract
    /// </summary>
    Task<User?> IUserService.UpdateAsync(User user)
    {
        return UpdateAsync(user);
    }

    /// <summary>
    /// Explicit implementation of IUserService.DeleteAsync to satisfy interface contract
    /// </summary>
    Task IUserService.DeleteAsync(int id)
    {
        return DeleteAsync(id);
    }
}
