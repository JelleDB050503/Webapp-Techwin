using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services.Base;
using JoRPA.Blazor.Services.Interfaces;

namespace JoRPA.Blazor.Services;

/// <summary>
/// Service voor het beheren van artikelen/materialen via OData API
/// Haalt beschikbare artikelen op van de backend in plaats van hardcoded data
/// Inherits common CRUD operations from BaseEntityService
///
/// INTEGRATION STATUS: Fully integrated - replaces ConfigurationService hardcoded data
/// Provides article search, filtering, and lookup functionality
/// </summary>
public class ArticleService : BaseEntityService<Article>, IArticleService
{
    /// <summary>
    /// Initialize Article service with OData and error handling
    /// </summary>
    public ArticleService(IODataService oDataService, IErrorService errorService)
        : base(oDataService, errorService, "Articles")
    {
    }

    /// <summary>
    /// Search articles by code or name (case-insensitive substring match)
    /// OData $filter: substringof(SearchTerm, Code) or substringof(SearchTerm, Name)
    /// </summary>
    public async Task<List<Article>?> SearchAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm))
        {
            return await GetAllAsync();
        }

        try
        {
            var escapedTerm = searchTerm.Replace("'", "''"); // Escape single quotes for OData
            var filter = $"contains(tolower(Code), tolower('{escapedTerm}')) or contains(tolower(Name), tolower('{escapedTerm}'))";
            var options = new ODataQueryOptions { Filter = filter };

            var response = await ODataService.GetAsync(EntitySet, options);
            if (response?.IsSuccessStatusCode == true)
            {
                var json = await response.Content.ReadAsAsync<ODataResponse<Article>>();
                return json?.Value;
            }

            if (response != null)
            {
                ErrorService.HandleError(ErrorService.CreateHttpError(response, "Artikel zoeken mislukt"));
            }
            return null;
        }
        catch (Exception ex)
        {
            ErrorService.HandleError(ErrorService.CreateExceptionError(ex, "Fout bij zoeken artikelen"));
            return null;
        }
    }

    /// <summary>
    /// Get article by code (exact match)
    /// </summary>
    public async Task<Article?> GetByCodeAsync(string code)
    {
        try
        {
            var escapedCode = code.Replace("'", "''");
            var filter = $"Code eq '{escapedCode}'";
            var options = new ODataQueryOptions { Filter = filter };

            var response = await ODataService.GetAsync(EntitySet, options);
            if (response?.IsSuccessStatusCode == true)
            {
                var json = await response.Content.ReadAsAsync<ODataResponse<Article>>();
                return json?.Value?.FirstOrDefault();
            }

            if (response != null)
            {
                ErrorService.HandleError(ErrorService.CreateHttpError(response, $"Artikel {code} niet gevonden"));
            }
            return null;
        }
        catch (Exception ex)
        {
            ErrorService.HandleError(ErrorService.CreateExceptionError(ex, $"Fout bij ophalen artikel {code}"));
            return null;
        }
    }

    /// <summary>
    /// Get articles by unit type
    /// Useful for filtering articles by measurement unit (pcs, box, etc.)
    /// </summary>
    public async Task<List<Article>?> GetByUnitAsync(string unit)
    {
        try
        {
            var escapedUnit = unit.Replace("'", "''");
            var filter = $"Unit eq '{escapedUnit}'";
            var options = new ODataQueryOptions { Filter = filter };

            var response = await ODataService.GetAsync(EntitySet, options);
            if (response?.IsSuccessStatusCode == true)
            {
                var json = await response.Content.ReadAsAsync<ODataResponse<Article>>();
                return json?.Value;
            }

            if (response != null)
            {
                ErrorService.HandleError(ErrorService.CreateHttpError(response, "Artikelen ophalen mislukt"));
            }
            return null;
        }
        catch (Exception ex)
        {
            ErrorService.HandleError(ErrorService.CreateExceptionError(ex, "Fout bij ophalen artikelen"));
            return null;
        }
    }

    /// <summary>
    /// Explicit implementation of IArticleService.UpdateAsync to satisfy interface contract
    /// </summary>
    Task<Article?> IArticleService.UpdateAsync(Article article)
    {
        return UpdateAsync(article);
    }

    /// <summary>
    /// Explicit implementation of IArticleService.DeleteAsync to satisfy interface contract
    /// </summary>
    Task IArticleService.DeleteAsync(int id)
    {
        return DeleteAsync(id);
    }
}
