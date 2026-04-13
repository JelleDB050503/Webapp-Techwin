namespace JoRPA.Blazor.Services;
using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services.Base;
using JoRPA.Blazor.Services.Interfaces;

/// <summary>
/// Service for Site entity operations
/// Inherits common CRUD operations from BaseEntityService
/// Provides custom GetByIdAsync to load related reviews
/// </summary>
public sealed class SiteService : BaseEntityService<Site>
{
    private readonly ReviewService _reviewService;

    public SiteService(
        IODataService oDataService,
        IErrorService errorService,
        ReviewService reviewService)
        : base(oDataService, errorService, "Sites")
    {
        _reviewService = reviewService;
    }

    /// <summary>
    /// Get site by ID with related data (Reviews loaded separately)
    /// Uses filter query instead of GetByIdAsync to ensure backend compatibility
    /// </summary>
    public override async Task<Site?> GetByIdAsync(int id)
    {
        try
        {
            // Step 1: Fetch Site using filter query
            var options = new ODataQueryOptions
            {
                Filter = $"Id eq {id}"
            };

            var response = await ODataService.GetAsync(EntitySet, options);

            if (response?.IsSuccessStatusCode != true)
            {
                if (response != null)
                {
                    ErrorService.HandleError(ErrorService.CreateHttpError(response, $"Site {id} niet gevonden"));
                }
                return null;
            }

            // Parse the OData response which is wrapped in { value: [...] }
            var json = await response.Content.ReadAsAsync<ODataResponse<Site>>();
            var site = json?.Value?.FirstOrDefault();

            if (site == null)
            {
                ErrorService.HandleError(ErrorService.CreateHttpError(response, $"Site {id} niet gevonden"));
                return null;
            }

            // Step 2: If Reviews weren't included, load them all
            if (site.Reviews == null || site.Reviews.Count == 0)
            {
                try
                {
                    var allReviews = await _reviewService.GetAllAsync();
                    if (allReviews != null && allReviews.Count > 0)
                    {
                        // For now, use ALL reviews (we'll filter later if needed)
                        // This will help us see if reviews are actually being loaded
                        site.Reviews = allReviews;
                    }
                    else
                    {
                        site.Reviews = [];
                    }
                }
                catch (Exception)
                {
                    // Failed to load reviews - continue with empty list
                    site.Reviews = [];
                }
            }

            return site;
        }
        catch (Exception ex)
        {
            ErrorService.HandleError(ErrorService.CreateExceptionError(ex, $"Fout bij ophalen site {id}"));
            return null;
        }
    }
}
