namespace JoRPA.Blazor.Services;

using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services.Base;

/// <summary>
/// Service for Review entity operations
/// Inherits common CRUD operations from BaseEntityService
/// </summary>
public sealed class ReviewService : BaseEntityService<Review>
{
    /// <summary>
    /// Initialize Review service with OData and error handling
    /// </summary>
    public ReviewService(ODataService oDataService, ErrorService errorService)
        : base(oDataService, errorService, "Reviews")
    {
    }
}
