namespace JoRPA.Blazor.Services;
using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services.Base;
using JoRPA.Blazor.Services.Interfaces;

/// <summary>
/// Service for Request entity operations
/// Inherits common CRUD operations from BaseEntityService
/// </summary>
public sealed class RequestService : BaseEntityService<Request>
{
    /// <summary>
    /// Initialize Request service with OData and error handling
    /// </summary>
    public RequestService(IODataService oDataService, IErrorService errorService)
        : base(oDataService, errorService, "Requests")
    {
    }
}
