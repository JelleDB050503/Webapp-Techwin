namespace JoRPA.Blazor.Services;

using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services.Base;

/// <summary>
/// Service for Site entity operations
/// Inherits common CRUD operations from BaseEntityService
/// </summary>
public sealed class SiteService : BaseEntityService<Site>
{
    /// <summary>
    /// Initialize Site service with OData and error handling
    /// </summary>
    public SiteService(ODataService oDataService, ErrorService errorService)
        : base(oDataService, errorService, "Sites")
    {
    }
}
