namespace JoRPA.Blazor.Services;
using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services.Base;
using JoRPA.Blazor.Services.Interfaces;

/// <summary>
/// Service for Planning entity operations
/// Inherits common CRUD operations from BaseEntityService
/// </summary>
public sealed class PlanningService : BaseEntityService<Planning>
{
    /// <summary>
    /// Initialize Planning service with OData and error handling
    /// </summary>
    public PlanningService(IODataService oDataService, IErrorService errorService)
        : base(oDataService, errorService, "Planning")
    {
    }
}
