using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services.Base;
using JoRPA.Blazor.Services.Interfaces;

namespace JoRPA.Blazor.Services;

/// <summary>
/// Service voor het beheren van artikelen/materialen via OData API
/// Haalt beschikbare artikelen op van de backend in plaats van hardcoded data
/// Erft algemene CRUD-operaties over van BaseEntityService
///
/// INTEGRATIESTATUS: Volledig geïntegreerd - vervangt hardgecodeerde ConfigurationService-gegevens
/// Biedt zoeken, filteren en lookupfunctionaliteit voor artikelen
/// </summary>
public class ArticleService : BaseEntityService<Article>, IArticleService
{
    /// <summary>
    /// Initialiseer artikel service met OData en foutafhandeling
    /// </summary>
    public ArticleService(IODataService oDataService, IErrorService errorService)
        : base(oDataService, errorService, "Articles")
    {
    }

    /// <summary>
    /// Zoeken naar artikelen op code of naam (hoofdletterongevoelig substring match)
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
            var escapedTerm = searchTerm.Replace("'", "''"); // Escapeer enkele aanhalingstekens voor OData
            var filter = $"contains(tolower(Code), tolower('{escapedTerm}')) or contains(tolower(Name), tolower('{escapedTerm}'))";
            var options = new ODataQueryOptions { Filter = filter };

            var response = await ODataService.GetAsync(EntitySet, options);
            if (response?.IsSuccessStatusCode == true)
            {
                var content = await response.Content.ReadAsStringAsync();
                var json = System.Text.Json.JsonSerializer.Deserialize<ODataResponse<Article>>(
                    content,
                    new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
                    }
                );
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
    /// Artikel ophalen op basis van code (exact match)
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
                var content = await response.Content.ReadAsStringAsync();
                var json = System.Text.Json.JsonSerializer.Deserialize<ODataResponse<Article>>(
                    content,
                    new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
                    }
                );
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
    /// Artikelen ophalen op basis van eenheidstype
    /// Nuttig voor het filteren van artikelen op meeteenheid (stuks, doos, enz.)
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
                var content = await response.Content.ReadAsStringAsync();
                var json = System.Text.Json.JsonSerializer.Deserialize<ODataResponse<Article>>(
                    content,
                    new System.Text.Json.JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true,
                        Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() }
                    }
                );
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
    /// Expliciete implementatie van IArticleService.UpdateAsync om interfacecontract in te vullen
    /// </summary>
    Task<Article?> IArticleService.UpdateAsync(Article article)
    {
        return UpdateAsync(article);
    }

    /// <summary>
    /// Expliciete implementatie van IArticleService.DeleteAsync om interfacecontract in te vullen
    /// </summary>
    Task IArticleService.DeleteAsync(int id)
    {
        return DeleteAsync(id);
    }
}
