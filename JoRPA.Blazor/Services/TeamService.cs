namespace JoRPA.Blazor.Services;
using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services.Base;
using JoRPA.Blazor.Services.Interfaces;

/// <summary>
/// Service for Team entity operations
/// Inherits common CRUD operations from BaseEntityService
/// </summary>
public sealed class TeamService : BaseEntityService<Team>
{
    /// <summary>
    /// Initialize Team service with OData and error handling
    /// </summary>
    public TeamService(IODataService oDataService, IErrorService errorService)
        : base(oDataService, errorService, "Teams")
    {
    }
}
