namespace JoRPA.Blazor.Services;
using JoRPA.Blazor.Models;
using JoRPA.Blazor.Models.DTOs;
using JoRPA.Blazor.Services.Base;
using JoRPA.Blazor.Services.Interfaces;
using JoRPA.Blazor.Services.Mappers;

/// <summary>
/// Service for Review operations
/// Returns DTOs to frontend (not raw API entities)
/// </summary>
public class ReviewService : BaseEntityService<Review>
{
    public ReviewService(IODataService oDataService, IErrorService errorService)
        : base(oDataService, errorService, "Reviews")
    {
    }

    /// <summary>
    /// Get all reviews as DTOs
    /// </summary>
    public async Task<List<ReviewDto>?> GetAllReviewsAsync()
    {
        var reviews = await GetAllAsync();
        return reviews?.ToDto();
    }

    /// <summary>
    /// Get reviews by site ID as DTOs
    /// </summary>
    public async Task<List<ReviewDto>?> GetBySiteIdDtoAsync(int siteId)
    {
        var reviews = await GetBySiteIdAsync(siteId);
        return reviews?.ToDto();
    }

    /// <summary>
    /// Get all reviews for a specific site (Internal - returns entities)
    /// </summary>
    public async Task<List<Review>?> GetBySiteIdAsync(int siteId)
    {
        try
        {
            var options = new ODataQueryOptions
            {
                Filter = $"SiteId eq {siteId}"
            };

            var response = await ODataService.GetAsync(EntitySet, options);

            if (response?.IsSuccessStatusCode == true)
            {
                try
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var json = System.Text.Json.JsonSerializer.Deserialize<ODataResponse<Review>>(
                        content,
                        new System.Text.Json.JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true,
                            Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
                        }
                    );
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