namespace JoRPA.Blazor.Services;
using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services.Base;
using JoRPA.Blazor.Services.Interfaces;

/// <summary>
/// Service for Customer entity operations
/// Inherits common CRUD operations from BaseEntityService
/// </summary>
public sealed class CustomerService : BaseEntityService<Customer>
{
    /// <summary>
    /// Initialize Customer service with OData and error handling
    /// </summary>
    public CustomerService(IODataService oDataService, IErrorService errorService)
        : base(oDataService, errorService, "Customers")
    {
    }
}
