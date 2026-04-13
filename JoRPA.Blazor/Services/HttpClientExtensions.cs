using System.Net;
using JoRPA.Blazor.Services.Interfaces;

namespace JoRPA.Blazor.Services;

/// <summary>
/// Extension methods voor HttpClient error handling
/// Biedt hulpmethodes voor het verwerken van HTTP responses
/// </summary>
public static class HttpClientExtensions
{
    /// <summary>
    /// Generic GET met error handling
    /// </summary>
    public static async Task<T?> SafeGetAsync<T>(
        this HttpClient http,
        string url,
        IErrorService errorService,
        string? errorMessage = null)
    {
        try
        {
            var response = await http.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var error = errorService.CreateHttpError(response, errorMessage);
                errorService.HandleError(error);
                return default;
            }

            return await response.Content.ReadAsAsync<T>();
        }
        catch (HttpRequestException)
        {
            var error = errorService.CreateExceptionError(new Exception("Network error occurred"), errorMessage ?? "Network error occurred");
            errorService.HandleError(error);
            return default;
        }
        catch (TaskCanceledException)
        {
            var error = errorService.CreateTimeoutError(errorMessage ?? "Request timed out");
            errorService.HandleError(error);
            return default;
        }
        catch (Exception exception)
        {
            var error = errorService.CreateExceptionError(exception, errorMessage);
            errorService.HandleError(error);
            return default;
        }
    }

    /// <summary>
    /// Generic POST met error handling
    /// </summary>
    public static async Task<T?> SafePostAsync<T>(
        this HttpClient http,
        string url,
        HttpContent content,
        ErrorService errorService,
        string? errorMessage = null)
    {
        try
        {
            var response = await http.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                var error = errorService.CreateHttpError(response, errorMessage);
                errorService.HandleError(error);
                return default;
            }

            return await response.Content.ReadAsAsync<T>();
        }
        catch (HttpRequestException)
        {
            var error = errorService.CreateExceptionError(new Exception("Network error occurred"), errorMessage ?? "Network error occurred");
            errorService.HandleError(error);
            return default;
        }
        catch (TaskCanceledException)
        {
            var error = errorService.CreateTimeoutError(errorMessage ?? "Request timed out");
            errorService.HandleError(error);
            return default;
        }
        catch (Exception exception)
        {
            var error = errorService.CreateExceptionError(exception, errorMessage);
            errorService.HandleError(error);
            return default;
        }
    }

    /// <summary>
    /// Generic DELETE met error handling
    /// </summary>
    public static async Task<bool> SafeDeleteAsync(
        this HttpClient http,
        string url,
        ErrorService errorService,
        string? errorMessage = null)
    {
        try
        {
            var response = await http.DeleteAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var error = errorService.CreateHttpError(response, errorMessage);
                errorService.HandleError(error);
                return false;
            }

            return true;
        }
        catch (HttpRequestException)
        {
            var error = errorService.CreateExceptionError(new Exception("Network error occurred"), errorMessage ?? "Network error occurred");
            errorService.HandleError(error);
            return false;
        }
        catch (TaskCanceledException)
        {
            var error = errorService.CreateTimeoutError(errorMessage ?? "Request timed out");
            errorService.HandleError(error);
            return false;
        }
        catch (Exception exception)
        {
            var error = errorService.CreateExceptionError(exception, errorMessage);
            errorService.HandleError(error);
            return false;
        }
    }

    /// <summary>
    /// Generic PATCH met error handling
    /// </summary>
    public static async Task<T?> SafePatchAsync<T>(
        this HttpClient http,
        string url,
        HttpContent content,
        IErrorService errorService,
        string? errorMessage = null)
    {
        try
        {
            var request = new HttpRequestMessage(new HttpMethod("PATCH"), url)
            {
                Content = content
            };

            var response = await http.SendAsync(request);

            if (!response.IsSuccessStatusCode)
            {
                var error = errorService.CreateHttpError(response, errorMessage);
                errorService.HandleError(error);
                return default;
            }

            return await response.Content.ReadAsAsync<T>();
        }
        catch (HttpRequestException)
        {
            var error = errorService.CreateExceptionError(new Exception("Network error occurred"), errorMessage ?? "Network error occurred");
            errorService.HandleError(error);
            return default;
        }
        catch (TaskCanceledException)
        {
            var error = errorService.CreateTimeoutError(errorMessage ?? "Request timed out");
            errorService.HandleError(error);
            return default;
        }
        catch (Exception exception)
        {
            var error = errorService.CreateExceptionError(exception, errorMessage);
            errorService.HandleError(error);
            return default;
        }
    }

    /// <summary>
    /// Check of response succesvol is, anders throw AppException
    /// </summary>
    public static Task EnsureSuccessAsync(
        this HttpResponseMessage response,
        IErrorService errorService,
        string? customMessage = null)
    {
        if (!response.IsSuccessStatusCode)
        {
            var error = errorService.CreateHttpError(response, customMessage);
            errorService.HandleError(error);
            throw new HttpRequestException($"HTTP {(int)response.StatusCode}: {response.ReasonPhrase}");
        }
        return Task.CompletedTask;
    }

    /// <summary>
    /// Get response content als JSON
    /// </summary>
    public static async Task<T?> ReadAsAsync<T>(this HttpContent content)
    {
        try
        {
            var json = await content.ReadAsStringAsync();
            return System.Text.Json.JsonSerializer.Deserialize<T>(json, new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase
            });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"JSON deserialization error: {ex.Message}");
            return default;
        }
    }
}

