using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services.Base;

namespace JoRPA.Blazor.Services;

/// <summary>
/// Service voor het beheren van artikelen/materialen via OData API
/// Haalt beschikbare artikelen op van de backend in plaats van hardcoded data
/// Inherits common CRUD operations from BaseEntityService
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

