namespace JoRPA.Blazor.Services;

/// <summary>
/// Factory voor HttpClient-configuratie met retry en timeout-afhandeling
/// </summary>
public class HttpClientFactory
{
    private readonly HttpClient _httpClient;
    private readonly ErrorService _errorService;
    private readonly LocalizationService _localizationService;

    // Configuratieconstanten
    public const int DefaultTimeoutSeconds = 30;
    public const int MaxRetries = 3;
    public const int RetryDelayMilliseconds = 1000;

    public HttpClientFactory(
        HttpClient httpClient,
        ErrorService errorService,
        LocalizationService localizationService)
    {
        _httpClient = httpClient;
        _errorService = errorService;
        _localizationService = localizationService;

        // Stel timeout in
        _httpClient.Timeout = TimeSpan.FromSeconds(DefaultTimeoutSeconds);
    }

    /// <summary>
    /// Voert een GET-aanvraag uit met retry-logica
    /// </summary>
    public virtual async Task<HttpResponseMessage?> GetWithRetryAsync(
        string url,
        int maxRetries = MaxRetries)
    {
        return await ExecuteWithRetryAsync(() => _httpClient.GetAsync(url), maxRetries, "GET");
    }

    /// <summary>
    /// Voert een POST-aanvraag uit met retry-logica
    /// </summary>
    public virtual async Task<HttpResponseMessage?> PostWithRetryAsync(
        string url,
        HttpContent content,
        int maxRetries = MaxRetries)
    {
        return await ExecuteWithRetryAsync(() => _httpClient.PostAsync(url, content), maxRetries, "POST");
    }

    /// <summary>
    /// Voert een DELETE-aanvraag uit met retry-logica
    /// </summary>
    public virtual async Task<HttpResponseMessage?> DeleteWithRetryAsync(
        string url,
        int maxRetries = MaxRetries)
    {
        return await ExecuteWithRetryAsync(() => _httpClient.DeleteAsync(url), maxRetries, "DELETE");
    }

    /// <summary>
    /// Voert een PATCH-aanvraag uit met retry-logica
    /// </summary>
    public virtual async Task<HttpResponseMessage?> PatchWithRetryAsync(
        string url,
        HttpContent content,
        int maxRetries = MaxRetries)
    {
        var request = new HttpRequestMessage(new HttpMethod("PATCH"), url)
        {
            Content = content
        };

        return await ExecuteWithRetryAsync(() => _httpClient.SendAsync(request), maxRetries, "PATCH");
    }

    // === PRIVATE HELPERS ===

    private async Task<HttpResponseMessage?> ExecuteWithRetryAsync(
        Func<Task<HttpResponseMessage>> requestFunc,
        int maxRetries,
        string method)
    {
        int attempt = 0;
        Exception? lastException = null;

        while (attempt < maxRetries)
        {
            try
            {
                attempt++;
                var response = await requestFunc();

                // Log geslaagde reactie met status
                System.Diagnostics.Debug.WriteLine($"✓ {method}-aanvraag geslaagd: {response.StatusCode}");

                // Als geslaagd, reactie retourneren
                if (response.IsSuccessStatusCode)
                {
                    return response;
                }

                // Log foutreactiedetails
                System.Diagnostics.Debug.WriteLine($"⚠ {method}-aanvraag gaf fout terug: {response.StatusCode}");

                // Controleer op CORS-fouten in reactie
                if (response.StatusCode == System.Net.HttpStatusCode.Forbidden ||
                    response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    System.Diagnostics.Debug.WriteLine("📍 Mogelijk CORS- of autorisatieprobleem gedetecteerd");
                }

                // Voor clientfouten (4xx), geen opnieuw proberen
                if ((int)response.StatusCode >= 400 && (int)response.StatusCode < 500)
                {
                    return response;
                }

                // Voor serverfouten (5xx), probeer opnieuw
                if (attempt < maxRetries)
                {
                    await Task.Delay(RetryDelayMilliseconds * attempt); // Exponentieel uitstel
                    continue;
                }

                return response;
            }
            catch (TaskCanceledException ex)
            {
                lastException = ex;
                System.Diagnostics.Debug.WriteLine($"⏱ {method}-aanvraag TIME-OUT (poging {attempt}/{maxRetries}): {ex.Message}");

                if (attempt < maxRetries)
                {
                    await Task.Delay(RetryDelayMilliseconds * attempt);
                    continue;
                }

                // Laatste poging time-out
                var error = _errorService.CreateTimeoutError(
                    $"{method}-aanvraag time-out na {DefaultTimeoutSeconds} seconden");
                _errorService.HandleError(error);
                return null;
            }
            catch (HttpRequestException ex)
            {
                lastException = ex;
                System.Diagnostics.Debug.WriteLine($"🌐 {method}-aanvraag NETWERKFOUT (poging {attempt}/{maxRetries}):");
                System.Diagnostics.Debug.WriteLine($"   Bericht: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"   InnerException: {ex.InnerException?.Message}");
                System.Diagnostics.Debug.WriteLine($"   Dit kan een CORS-probleem zijn als backend niet bereikbaar is");

                if (attempt < maxRetries)
                {
                    await Task.Delay(RetryDelayMilliseconds * attempt);
                    continue;
                }

                // Netwerkfout
                var error = _errorService.CreateExceptionError(ex,
                    $"Netwerkfout tijdens {method}-aanvraag - Mogelijk CORS-probleem?");
                _errorService.HandleError(error);
                return null;
            }
            catch (Exception ex)
            {
                lastException = ex;

                if (attempt < maxRetries)
                {
                    await Task.Delay(RetryDelayMilliseconds * attempt);
                    continue;
                }

                var error = _errorService.CreateExceptionError(ex,
                    $"Fout tijdens {method}-aanvraag");
                _errorService.HandleError(error);
                return null;
            }
        }

        // Alle retries uitgeput
        if (lastException != null)
        {
            var error = _errorService.CreateExceptionError(lastException,
                $"{method}-aanvraag mislukt na {maxRetries} pogingen");
            _errorService.HandleError(error);
        }

        return null;
    }

    /// <summary>
    /// Verkrijg de onderliggende HttpClient
    /// </summary>
    public HttpClient GetHttpClient() => _httpClient;
}

