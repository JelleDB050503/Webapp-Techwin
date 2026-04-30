namespace JoRPA.Blazor.Services;
using JoRPA.Blazor.Models;
using JoRPA.Blazor.Models.DTOs;
using JoRPA.Blazor.Services.Base;
using JoRPA.Blazor.Services.Interfaces;
using JoRPA.Blazor.Services.Mappers;

/// <summary>
/// Service for Site operations
/// Returns DTOs to frontend (not raw API entities)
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
    /// Get all sites as DTOs
    /// </summary>
    public async Task<List<SiteDto>?> GetAllSitesAsync()
    {
        var sites = await GetAllAsync();
        return sites?.ToDto();
    }

    /// <summary>
    /// Get site by ID with related data as DTO
    /// </summary>
    public async Task<SiteDto?> GetSiteDtoByIdAsync(int id)
    {
        var site = await GetByIdAsync(id);
        return site?.ToDto();
    }

    /// <summary>
    /// Get site by ID with related data (Internal - returns entity)
    /// Uses filter query instead of GetByIdAsync to ensure backend compatibility
    /// </summary>
    public override async Task<Site?> GetByIdAsync(int id)
    {
        try
        {
            // ...existing code...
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

            var content = await response.Content.ReadAsStringAsync();
            var json = System.Text.Json.JsonSerializer.Deserialize<ODataResponse<Site>>(
                content,
                new System.Text.Json.JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
                }
            );
            var site = json?.Value?.FirstOrDefault();

            if (site == null)
            {
                ErrorService.HandleError(ErrorService.CreateHttpError(response, $"Site {id} niet gevonden"));
                return null;
            }

            if (site.Reviews == null || site.Reviews.Count == 0)
            {
                try
                {
                    var allReviews = await _reviewService.GetAllAsync();
                    site.Reviews = allReviews ?? [];
                }
                catch (Exception)
                {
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
