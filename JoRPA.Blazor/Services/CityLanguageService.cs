namespace JoRPA.Blazor.Services;
using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services.Base;
using JoRPA.Blazor.Services.Interfaces;

/// <summary>
/// Service for CityLanguage entity operations
/// Inherits common CRUD operations from BaseEntityService
/// Provides filtering by CityId
/// </summary>
public sealed class CityLanguageService : BaseEntityService<CityLanguage>
{
    /// <summary>
    /// Initialize CityLanguage service with OData and error handling
    /// </summary>
    public CityLanguageService(IODataService oDataService, IErrorService errorService)
        : base(oDataService, errorService, "CityLanguages")
    {
    }

    /// <summary>
    /// Get all languages for a specific city
    /// OData filter: /CityLanguages?$filter=CityId eq {cityId}
    /// </summary>
    public async Task<List<CityLanguage>?> GetByCityIdAsync(int cityId)
    {
        try
        {
            var options = new ODataQueryOptions
            {
                Filter = $"CityId eq {cityId}"
            };

            var response = await ODataService.GetAsync(EntitySet, options);

            if (response?.IsSuccessStatusCode == true)
            {
                var json = await response.Content.ReadAsAsync<ODataResponse<CityLanguage>>();
                return json?.Value;
            }

            if (response != null)
            {
                ErrorService.HandleError(ErrorService.CreateHttpError(response, $"Stadstalen voor stad {cityId} niet gevonden"));
            }
            return null;
        }
        catch (Exception ex)
        {
            ErrorService.HandleError(ErrorService.CreateExceptionError(ex, $"Fout bij ophalen stadstalen voor stad {cityId}"));
            return null;
        }
    }
}

