using System.Net;

namespace JoRPA.Blazor.Services;

using JoRPA.Blazor.Services.Interfaces;

/// <summary>
/// Implementeert IHttpService met gecentraliseerde foutafhandeling
/// Verwijdert codeverdubbeling door een enkele foutafhandelingspijplijn te gebruiken
///
/// ALLE HTTP-operaties gaan via ExecuteSafelyAsync die afhandelt:
/// - Validatie van statuscode van antwoord
/// - Uitzonderingsvangst (HttpRequestException, TaskCanceledException, etc.)
/// - Foutcreatie en -melding
/// - Veilige retourwaarden (standaard/onwaar bij fout)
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
    /// Voert een veilige GET-aanvraag uit met automatische foutafhandeling
    /// </summary>
    public async Task<T?> GetAsync<T>(string url, string? errorMessage = null)
        => await ExecuteSafelyAsync<T>(() => _httpClient.GetAsync(url), errorMessage);

    /// <summary>
    /// Voert een veilige POST-aanvraag uit met automatische foutafhandeling
    /// </summary>
    public async Task<T?> PostAsync<T>(string url, HttpContent content, string? errorMessage = null)
        => await ExecuteSafelyAsync<T>(() => _httpClient.PostAsync(url, content), errorMessage);

    /// <summary>
    /// Voert een veilige DELETE-aanvraag uit met automatische foutafhandeling
    /// </summary>
    public async Task<bool> DeleteAsync(string url, string? errorMessage = null)
    {
        try
        {
            var response = await _httpClient.DeleteAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                var error = _errorService.CreateHttpError(response, errorMessage ?? "DELETE-aanvraag mislukt");
                _errorService.HandleError(error);
                return false;
            }

            return true;
        }
        catch (HttpRequestException ex)
        {
            var error = _errorService.CreateExceptionError(ex, errorMessage ?? "Netwerkfout tijdens verwijderen");
            _errorService.HandleError(error);
            return false;
        }
        catch (TaskCanceledException)
        {
            var error = _errorService.CreateTimeoutError(errorMessage ?? "DELETE-aanvraag time-out");
            _errorService.HandleError(error);
            return false;
        }
        catch (Exception ex)
        {
            var error = _errorService.CreateExceptionError(ex, errorMessage ?? "Verwijderen mislukt");
            _errorService.HandleError(error);
            return false;
        }
    }

    /// <summary>
    /// Voert een veilige PATCH-aanvraag uit met automatische foutafhandeling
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
    /// Centrale foutafhandelingspijplijn voor alle HTTP-operaties
    /// Vermindeert codeverdubbeling in GET-, POST-, PATCH-methoden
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
                var error = _errorService.CreateHttpError(response, errorMessage ?? "Aanvraag mislukt");
                _errorService.HandleError(error);
                return default;
            }

            return await response.Content.ReadAsAsync<T>();
        }
        catch (HttpRequestException ex)
        {
            var error = _errorService.CreateExceptionError(ex, errorMessage ?? "Netwerkfout opgetreden");
            _errorService.HandleError(error);
            return default;
        }
        catch (TaskCanceledException)
        {
            var error = _errorService.CreateTimeoutError(errorMessage ?? "Aanvraag time-out");
            _errorService.HandleError(error);
            return default;
        }
        catch (Exception ex)
        {
            var error = _errorService.CreateExceptionError(ex, errorMessage ?? "Er is een fout opgetreden");
            _errorService.HandleError(error);
            return default;
        }
    }
}

