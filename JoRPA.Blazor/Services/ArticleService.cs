using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services.Base;

namespace JoRPA.Blazor.Services;

/// <summary>
/// Service voor het beheren van artikelen/materialen via OData API
/// Haalt beschikbare artikelen op van de backend in plaats van hardcoded data
/// Inherits common CRUD operations from BaseEntityService
///
/// TODO: Dit service moet volledig worden geïntegreerd om hardcoded data in ConfigurationService te vervangen
/// TODO: Voeg custom filtering/search methods toe voor artikel lookups
/// </summary>
public sealed class ArticleService : BaseEntityService<Article>
{
    /// <summary>
    /// Initialize Article service with OData and error handling
    /// </summary>
    public ArticleService(ODataService oDataService, ErrorService errorService)
        : base(oDataService, errorService, "Articles")
    {
    }
}

