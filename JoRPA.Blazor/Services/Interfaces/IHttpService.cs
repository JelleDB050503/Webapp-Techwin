namespace JoRPA.Blazor.Services.Interfaces;

/// <summary>
/// Interface for HTTP communication with error handling
/// Provides methods for common HTTP operations (GET, POST, DELETE, PATCH)
/// All methods handle errors transparently and return safe defaults
/// </summary>
public interface IHttpService
{
    /// <summary>
    /// Performs a safe GET request with automatic error handling
    /// </summary>
    /// <typeparam name="T">Type to deserialize response into</typeparam>
    /// <param name="url">Request URL</param>
    /// <param name="errorMessage">Optional custom error message</param>
    /// <returns>Deserialized response or null if request fails</returns>
    Task<T?> GetAsync<T>(string url, string? errorMessage = null);

    /// <summary>
    /// Performs a safe POST request with automatic error handling
    /// </summary>
    /// <typeparam name="T">Type to deserialize response into</typeparam>
    /// <param name="url">Request URL</param>
    /// <param name="content">Request body content</param>
    /// <param name="errorMessage">Optional custom error message</param>
    /// <returns>Deserialized response or null if request fails</returns>
    Task<T?> PostAsync<T>(string url, HttpContent content, string? errorMessage = null);

    /// <summary>
    /// Performs a safe DELETE request with automatic error handling
    /// </summary>
    /// <param name="url">Request URL</param>
    /// <param name="errorMessage">Optional custom error message</param>
    /// <returns>True if successful, false otherwise</returns>
    Task<bool> DeleteAsync(string url, string? errorMessage = null);

    /// <summary>
    /// Performs a safe PATCH request with automatic error handling
    /// </summary>
    /// <typeparam name="T">Type to deserialize response into</typeparam>
    /// <param name="url">Request URL</param>
    /// <param name="content">Request body content</param>
    /// <param name="errorMessage">Optional custom error message</param>
    /// <returns>Deserialized response or null if request fails</returns>
    Task<T?> PatchAsync<T>(string url, HttpContent content, string? errorMessage = null);
}

