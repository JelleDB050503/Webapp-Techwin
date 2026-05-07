namespace JoRPA.Blazor.Services.Interfaces;

using JoRPA.Blazor.Models;

/// <summary>
/// Interface for OData Service - Enables mocking and testing
/// </summary>
public interface IODataService
{
    /// <summary>
    /// GET request with OData support and optional languageId filtering
    /// </summary>
    Task<HttpResponseMessage> GetAsync(string entitySet, ODataQueryOptions? options = null, int? languageId = null);

    /// <summary>
    /// GET single item by ID with optional expand
    /// </summary>
    Task<HttpResponseMessage?> GetByIdAsync(string entitySet, int id, string? expand = null);

    /// <summary>
    /// POST request
    /// </summary>
    Task<HttpResponseMessage> PostAsync<T>(string entitySet, T data);

    /// <summary>
    /// PUT/PATCH request
    /// </summary>
    Task<HttpResponseMessage> PatchAsync<T>(string entitySet, string id, T data);

    /// <summary>
    /// DELETE request
    /// </summary>
    Task<HttpResponseMessage> DeleteAsync(string entitySet, string id);
}


