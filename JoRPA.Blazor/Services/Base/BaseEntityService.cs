namespace JoRPA.Blazor.Services.Base;

using System.Net.Http.Json;
using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services.Interfaces;

/// <summary>
/// Generic base service for common CRUD operations on OData entities
/// Eliminates code duplication across entity-specific services
///
/// USAGE:
/// public sealed class ProductionService : BaseEntityService&lt;Production&gt;
/// {
///     public ProductionService(ODataService oDataService, ErrorService errorService)
///         : base(oDataService, errorService, "Productions") { }
/// }
/// </summary>
/// <typeparam name="TEntity">Entity type (Production, Site, Customer, etc.)</typeparam>
public abstract class BaseEntityService<TEntity> where TEntity : class
{
    protected readonly IODataService ODataService;
    protected readonly IErrorService ErrorService;
    protected readonly string EntitySet;

    /// <summary>
    /// Initialize base service with OData service, error handling, and entity set name
    /// </summary>
    protected BaseEntityService(IODataService oDataService, IErrorService errorService, string entitySet)
    {
        ODataService = oDataService;
        ErrorService = errorService;
        EntitySet = entitySet;
    }

    /// <summary>
    /// Get all entities
    /// Handles: HTTP calls, error handling, response deserialization
    /// </summary>
    public virtual async Task<List<TEntity>?> GetAllAsync()
    {
        try
        {
            var response = await ODataService.GetAsync(EntitySet);
            if (response?.IsSuccessStatusCode == true)
            {
                var json = await response.Content.ReadAsAsync<ODataResponse<TEntity>>();
                return json?.Value;
            }

            if (response != null)
            {
                var errorMessage = $"{typeof(TEntity).Name} ophalen mislukt";
                ErrorService.HandleError(ErrorService.CreateHttpError(response, errorMessage));
            }
            return null;
        }
        catch (Exception ex)
        {
            var errorMessage = $"Fout bij ophalen {typeof(TEntity).Name}s";
            ErrorService.HandleError(ErrorService.CreateExceptionError(ex, errorMessage));
            return null;
        }
    }

    /// <summary>
    /// Get single entity by ID
    /// Handles: HTTP calls, error handling, response deserialization
    /// </summary>
    public virtual async Task<TEntity?> GetByIdAsync(int id)
    {
        try
        {
            var response = await ODataService.GetByIdAsync(EntitySet, id);
            if (response?.IsSuccessStatusCode == true)
                return await response.Content.ReadAsAsync<TEntity>();

            if (response != null)
            {
                var errorMessage = $"{typeof(TEntity).Name} {id} niet gevonden";
                ErrorService.HandleError(ErrorService.CreateHttpError(response, errorMessage));
            }
            return null;
        }
        catch (Exception ex)
        {
            var errorMessage = $"Fout bij ophalen {typeof(TEntity).Name} {id}";
            ErrorService.HandleError(ErrorService.CreateExceptionError(ex, errorMessage));
            return null;
        }
    }

    /// <summary>
    /// Update entity (PATCH - partial update)
    /// Handles: HTTP calls, error handling, response deserialization
    /// </summary>
    public virtual async Task<TEntity?> UpdateAsync(TEntity entity)
    {
        try
        {
            // Extract ID from entity using reflection
            var idProperty = entity.GetType().GetProperty("Id");
            if (idProperty == null)
                throw new InvalidOperationException($"{typeof(TEntity).Name} does not have an Id property");

            var id = idProperty.GetValue(entity)?.ToString() ?? throw new InvalidOperationException("Entity Id is null");

            var response = await ODataService.PatchAsync(EntitySet, id, entity);
            if (response?.IsSuccessStatusCode == true)
                return await response.Content.ReadAsAsync<TEntity>();

            if (response != null)
            {
                var errorMessage = $"{typeof(TEntity).Name} bijwerken mislukt";
                ErrorService.HandleError(ErrorService.CreateHttpError(response, errorMessage));
            }
            return null;
        }
        catch (Exception ex)
        {
            var errorMessage = $"Fout bij bijwerken {typeof(TEntity).Name}";
            ErrorService.HandleError(ErrorService.CreateExceptionError(ex, errorMessage));
            return null;
        }
    }

    /// <summary>
    /// Create new entity (POST)
    /// Handles: HTTP calls, error handling, response deserialization
    /// </summary>
    public virtual async Task<TEntity?> CreateAsync(TEntity entity)
    {
        try
        {
            var response = await ODataService.PostAsync(EntitySet, entity);
            if (response?.IsSuccessStatusCode == true)
                return await response.Content.ReadAsAsync<TEntity>();

            if (response != null)
            {
                var errorMessage = $"{typeof(TEntity).Name} aanmaken mislukt";
                ErrorService.HandleError(ErrorService.CreateHttpError(response, errorMessage));
            }
            return null;
        }
        catch (Exception ex)
        {
            var errorMessage = $"Fout bij aanmaken {typeof(TEntity).Name}";
            ErrorService.HandleError(ErrorService.CreateExceptionError(ex, errorMessage));
            return null;
        }
    }

    /// <summary>
    /// Delete entity by ID
    /// Handles: HTTP calls, error handling
    /// </summary>
    public virtual async Task DeleteAsync(int id)
    {
        try
        {
            var response = await ODataService.DeleteAsync(EntitySet, id.ToString());
            if (response?.IsSuccessStatusCode == true)
                return;

            if (response != null)
            {
                var errorMessage = $"{typeof(TEntity).Name} verwijderen mislukt";
                ErrorService.HandleError(ErrorService.CreateHttpError(response, errorMessage));
            }
        }
        catch (Exception ex)
        {
            var errorMessage = $"Fout bij verwijderen {typeof(TEntity).Name}";
            ErrorService.HandleError(ErrorService.CreateExceptionError(ex, errorMessage));
        }
    }
}

