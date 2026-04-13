using System.Net;

namespace JoRPA.Blazor.Services;

using JoRPA.Blazor.Services.Interfaces;

/// <summary>
/// Implements IHttpService with centralized error handling
/// Eliminates code duplication by using a single error handling pipeline
///
/// ALL HTTP operations go through ExecuteSafelyAsync which handles:
/// - Response status code validation
/// - Exception catching (HttpRequestException, TaskCanceledException, etc.)
/// - Error creation and notification
/// - Safe return values (default/false on failure)
/// </summary>
public class HttpService : IHttpService
{
    private readonly IHttpClientWrapper _httpClient;
    private readonly IErrorService _errorService;

    public HttpService(IHttpClientWrapper httpClient, IErrorService errorService)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _errorService = errorService ?? throw new ArgumentNullException(nameof(errorService));
    }

    /// <summary>
    /// Performs a safe GET request with automatic error handling
    /// </summary>
    public async Task<T?> GetAsync<T>(string url, string? errorMessage = null)
        => await ExecuteSafelyAsync<T>(() => _httpClient.GetAsync(url), errorMessage);

    /// <summary>
    /// Performs a safe POST request with automatic error handling
    /// </summary>
    public async Task<T?> PostAsync<T>(string url, HttpContent content, string? errorMessage = null)
        => await ExecuteSafelyAsync<T>(() => _httpClient.PostAsync(url, content), errorMessage);

    /// <summary>
    /// Performs a safe DELETE request with automatic error handling
    /// </summary>
    public async Task<bool> DeleteAsync(string url, string? errorMessage = null)
    {
        try
        {
            var response = await _httpClient.DeleteAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var error = _errorService.CreateHttpError(response, errorMessage ?? "Delete request failed");
                _errorService.HandleError(error);
                return false;
            }

            return true;
        }
        catch (HttpRequestException ex)
        {
            var error = _errorService.CreateExceptionError(ex, errorMessage ?? "Network error during delete");
            _errorService.HandleError(error);
            return false;
        }
        catch (TaskCanceledException)
        {
            var error = _errorService.CreateTimeoutError(errorMessage ?? "Delete request timed out");
            _errorService.HandleError(error);
            return false;
        }
        catch (Exception ex)
        {
            var error = _errorService.CreateExceptionError(ex, errorMessage ?? "Delete failed");
            _errorService.HandleError(error);
            return false;
        }
    }

    /// <summary>
    /// Performs a safe PATCH request with automatic error handling
    /// </summary>
    public async Task<T?> PatchAsync<T>(string url, HttpContent content, string? errorMessage = null)
    {
        var request = new HttpRequestMessage(new HttpMethod("PATCH"), url) { Content = content };
        return await ExecuteSafelyAsync<T>(() => _httpClient.SendAsync(request), errorMessage);
    }

    // ============================================================================
    // PRIVATE HELPERS
    // ============================================================================

    /// <summary>
    /// Central error handling pipeline for all HTTP operations
    /// Reduces code duplication across GET, POST, PATCH methods
    /// </summary>
    private async Task<T?> ExecuteSafelyAsync<T>(
        Func<Task<HttpResponseMessage>> operation,
        string? errorMessage = null)
    {
        try
        {
            var response = await operation();

            if (!response.IsSuccessStatusCode)
            {
                var error = _errorService.CreateHttpError(response, errorMessage ?? "Request failed");
                _errorService.HandleError(error);
                return default;
            }

            return await response.Content.ReadAsAsync<T>();
        }
        catch (HttpRequestException ex)
        {
            var error = _errorService.CreateExceptionError(ex, errorMessage ?? "Network error occurred");
            _errorService.HandleError(error);
            return default;
        }
        catch (TaskCanceledException)
        {
            var error = _errorService.CreateTimeoutError(errorMessage ?? "Request timed out");
            _errorService.HandleError(error);
            return default;
        }
        catch (Exception ex)
        {
            var error = _errorService.CreateExceptionError(ex, errorMessage ?? "An error occurred");
            _errorService.HandleError(error);
            return default;
        }
    }
}

