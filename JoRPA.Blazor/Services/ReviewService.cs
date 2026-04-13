namespace JoRPA.Blazor.Services;
using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services.Base;
using JoRPA.Blazor.Services.Interfaces;

/// <summary>
/// Service for Review entity operations
/// Inherits common CRUD operations from BaseEntityService
/// Provides custom GetBySiteIdAsync for filtering reviews by site
/// </summary>
public sealed class ReviewService : BaseEntityService<Review>
{
    /// <summary>
    /// Initialize Review service with OData and error handling
    /// </summary>
    public ReviewService(IODataService oDataService, IErrorService errorService)
        : base(oDataService, errorService, "Reviews")
    {
    }

    /// <summary>
    /// Get all reviews for a specific site by filtering on SiteId
    /// OData filter: /Reviews?$filter=SiteId eq 48
    /// </summary>
    public async Task<List<Review>?> GetBySiteIdAsync(int siteId)
    {
        try
        {
            // Build filter query string
            var options = new ODataQueryOptions
            {
                Filter = $"SiteId eq {siteId}"
            };

            var response = await ODataService.GetAsync(EntitySet, options);

            if (response?.IsSuccessStatusCode == true)
            {
                try
                {
                    var json = await response.Content.ReadAsAsync<ODataResponse<Review>>();
                    var reviewCount = json?.Value?.Count ?? 0;
                    return json?.Value;
                }
                catch (Exception deserializeEx)
                {
                    ErrorService.HandleError(ErrorService.CreateExceptionError(deserializeEx, "Reviews deserialisatie mislukt"));
                    return null;
                }
            }

            if (response != null)
            {
                ErrorService.HandleError(ErrorService.CreateHttpError(response, $"Reviews ophalen mislukt: {response.StatusCode}"));
            }
            return null;
        }
        catch (Exception ex)
        {
            ErrorService.HandleError(ErrorService.CreateExceptionError(ex, "Fout bij ophalen reviews"));
            return null;
        }
    }
}