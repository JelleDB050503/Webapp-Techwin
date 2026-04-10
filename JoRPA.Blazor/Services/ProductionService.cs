namespace JoRPA.Blazor.Services;
using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services.Base;

/// <summary>
/// Service for Production entity operations
/// Inherits common CRUD operations from BaseEntityService
/// </summary>
public sealed class ProductionService : BaseEntityService<Production>
{
    /// <summary>
    /// Initialize Production service with OData and error handling
    /// </summary>
    public ProductionService(ODataService oDataService, ErrorService errorService)
        : base(oDataService, errorService, "Productions")
    {
    }
}
public class ODataResponse<T>
{
    public List<T>? Value { get; set; } = [];
}
