namespace JoRPA.Blazor.Services;

using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services.Base;
using JoRPA.Blazor.Services.Interfaces;

/// <summary>
/// Service for ParameterProductionToDoItem entity operations
/// Inherits common CRUD operations from BaseEntityService
/// </summary>
public sealed class ToDoItemService : BaseEntityService<ParameterProductionToDoItem>
{
    /// <summary>
    /// Initialize ToDoItem service with OData and error handling
    /// </summary>
    public ToDoItemService(IODataService oDataService, IErrorService errorService)
        : base(oDataService, errorService, "ToDoItems")
    {
    }
}
