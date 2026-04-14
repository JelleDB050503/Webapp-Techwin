namespace JoRPA.Blazor.Services.Base;

using System.Net.Http.Json;
using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services.Interfaces;

/// <summary>
/// Generieke basisservice voor algemene CRUD-operaties op OData-entiteiten
/// Elimineert codeverdubbeling in entiteit-specifieke services
///
/// GEBRUIK:
/// public sealed class ProductionService : BaseEntityService&lt;Production&gt;
/// {
///     public ProductionService(ODataService oDataService, ErrorService errorService)
///         : base(oDataService, errorService, "Productions") { }
/// }
/// </summary>
/// <typeparam name="TEntity">Entiteitstype (Production, Site, Customer, enzovoort)</typeparam>
public abstract class BaseEntityService<TEntity> where TEntity : class
{
    protected readonly IODataService ODataService;
    protected readonly IErrorService ErrorService;
    protected readonly string EntitySet;

    /// <summary>
    /// Initialiseer basisservice met OData-service, foutafhandeling en entiteitssetname
    /// </summary>
    protected BaseEntityService(IODataService oDataService, IErrorService errorService, string entitySet)
    {
        ODataService = oDataService;
        ErrorService = errorService;
        EntitySet = entitySet;
    }

    /// <summary>
    /// Alle entiteiten ophalen
    /// Afhandelt: HTTP-oproepen, foutafhandeling, antwoorddeserialisatie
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
    /// Enkele entiteit op ID ophalen
    /// Afhandelt: HTTP-oproepen, foutafhandeling, antwoorddeserialisatie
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
    /// Entiteit bijwerken (PATCH - gedeeltelijke update)
    /// Afhandelt: HTTP-oproepen, foutafhandeling, antwoorddeserialisatie
    /// </summary>
    public virtual async Task<TEntity?> UpdateAsync(TEntity entity)
    {
        try
        {
            // Extraheer ID van entiteit met behulp van reflectie
            var idProperty = entity.GetType().GetProperty("Id");
            if (idProperty == null)
                throw new InvalidOperationException($"{typeof(TEntity).Name} heeft geen Id-eigenschap");

            var id = idProperty.GetValue(entity)?.ToString() ?? throw new InvalidOperationException("Entiteits-ID is null");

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
    /// Nieuwe entiteit aanmaken (POST)
    /// Afhandelt: HTTP-oproepen, foutafhandeling, antwoorddeserialisatie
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
    /// Entiteit op ID verwijderen
    /// Afhandelt: HTTP-oproepen, foutafhandeling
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

