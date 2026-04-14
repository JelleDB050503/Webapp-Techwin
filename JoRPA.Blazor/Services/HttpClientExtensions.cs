using System.Net;
using JoRPA.Blazor.Services.Interfaces;

namespace JoRPA.Blazor.Services;

/// <summary>
/// Extensiemethoden voor HttpClient-foutafhandeling
/// Biedt hulpmethodes voor het verwerken van HTTP-antwoorden
/// </summary>
public static class HttpClientExtensions
{
    /// <summary>
    /// Generieke handler voor HTTP-aanvraagfouten
    /// Centraliseert uitzonderingsafhandeling om codeverdubbeling te verminderen
    /// </summary>
    private static T? HandleRequestError<T>(
        Exception exception,
        IErrorService errorService,
        string? errorMessage = null)
    {
        switch (exception)
        {
            case HttpRequestException:
                var networkError = errorService.CreateExceptionError(
                    new Exception("Netwerkfout opgetreden"),
                    errorMessage ?? "Netwerkfout opgetreden");
                errorService.HandleError(networkError);
                break;

            case TaskCanceledException:
                var timeoutError = errorService.CreateTimeoutError(
                    errorMessage ?? "Aanvraag time-out");
                errorService.HandleError(timeoutError);
                break;

            default:
                var generalError = errorService.CreateExceptionError(
                    exception,
                    errorMessage);
                errorService.HandleError(generalError);
                break;
        }

        return default;
    }

    /// <summary>
    /// Generieke GET met foutafhandeling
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
            var error = errorService.CreateExceptionError(new Exception("Netwerkfout opgetreden"), errorMessage ?? "Netwerkfout opgetreden");
            errorService.HandleError(error);
            return default;
        }
        catch (TaskCanceledException)
        {
            var error = errorService.CreateTimeoutError(errorMessage ?? "Aanvraag time-out");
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
    /// Generieke POST met foutafhandeling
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
            var error = errorService.CreateExceptionError(new Exception("Netwerkfout opgetreden"), errorMessage ?? "Netwerkfout opgetreden");
            errorService.HandleError(error);
            return default;
        }
        catch (TaskCanceledException)
        {
            var error = errorService.CreateTimeoutError(errorMessage ?? "Aanvraag time-out");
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
    /// Generieke DELETE met foutafhandeling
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
            var error = errorService.CreateExceptionError(new Exception("Netwerkfout opgetreden"), errorMessage ?? "Netwerkfout opgetreden");
            errorService.HandleError(error);
            return false;
        }
        catch (TaskCanceledException)
        {
            var error = errorService.CreateTimeoutError(errorMessage ?? "Aanvraag time-out");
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
    /// Generieke PATCH met foutafhandeling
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
        catch (Exception ex)
        {
            return HandleRequestError<T>(ex, errorService, errorMessage);
        }
    }

    /// <summary>
    /// Controleer of antwoord geslaagd is, anders throw AppException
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
    /// Antwoordinhoud als JSON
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
            System.Diagnostics.Debug.WriteLine($"JSON-deserialisatiefout: {ex.Message}");
            return default;
        }
    }
}

