using JoRPA.Blazor.Models;

namespace JoRPA.Blazor.Services;

/// <summary>
/// Service voor het beheren van artikelen/materialen via OData API
/// Haalt beschikbare artikelen op van de backend in plaats van hardcoded data
/// </summary>
public sealed class ArticleService
{
    private readonly ODataService _oDataService;
    private readonly ErrorService _errorService;
    private const string EntitySet = "Articles";

    public ArticleService(ODataService oDataService, ErrorService errorService)
    {
        _oDataService = oDataService;
        _errorService = errorService;
    }

    /// <summary>
    /// Haalt alle beschikbare artikelen op van de API
    /// </summary>
    public async Task<List<Article>?> GetAllAsync()
    {
        try
        {
            var response = await _oDataService.GetAsync(EntitySet);
            if (response?.IsSuccessStatusCode == true)
            {
                var json = await response.Content.ReadAsAsync<ODataResponse<Article>>();
                return json?.Value;
            }
            if (response != null)
            {
                _errorService.HandleError(_errorService.CreateHttpError(response, "Artikelen ophalen mislukt"));
            }
            return null;
        }
        catch (Exception ex)
        {
            _errorService.HandleError(_errorService.CreateExceptionError(ex, "Fout bij ophalen artikelen"));
            return null;
        }
    }
}

