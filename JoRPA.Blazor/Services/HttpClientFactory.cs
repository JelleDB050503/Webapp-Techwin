namespace JoRPA.Blazor.Services;

/// <summary>
/// Factory voor HttpClient configuratie met retry en timeout handling
/// </summary>
public sealed class HttpClientFactory
{
    private readonly HttpClient _httpClient;
    private readonly ErrorService _errorService;
    private readonly LocalizationService _localizationService;

    // Configuratie constants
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
    /// Voert een GET request uit met retry logica
    /// </summary>
    public async Task<HttpResponseMessage?> GetWithRetryAsync(
        string url,
        int maxRetries = MaxRetries)
    {
        return await ExecuteWithRetryAsync(() => _httpClient.GetAsync(url), maxRetries, "GET");
    }

    /// <summary>
    /// Voert een POST request uit met retry logica
    /// </summary>
    public async Task<HttpResponseMessage?> PostWithRetryAsync(
        string url,
        HttpContent content,
        int maxRetries = MaxRetries)
    {
        return await ExecuteWithRetryAsync(() => _httpClient.PostAsync(url, content), maxRetries, "POST");
    }

    /// <summary>
    /// Voert een DELETE request uit met retry logica
    /// </summary>
    public async Task<HttpResponseMessage?> DeleteWithRetryAsync(
        string url,
        int maxRetries = MaxRetries)
    {
        return await ExecuteWithRetryAsync(() => _httpClient.DeleteAsync(url), maxRetries, "DELETE");
    }

    /// <summary>
    /// Voert een PATCH request uit met retry logica
    /// </summary>
    public async Task<HttpResponseMessage?> PatchWithRetryAsync(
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

                // Log successful response with status
                System.Diagnostics.Debug.WriteLine($"✓ {method} request succeeded: {response.StatusCode}");

                // Als succesvol, return de response
                if (response.IsSuccessStatusCode)
                {
                    return response;
                }

                // Log error response details
                System.Diagnostics.Debug.WriteLine($"⚠ {method} request returned error: {response.StatusCode}");

                // Check for CORS errors in response
                if (response.StatusCode == System.Net.HttpStatusCode.Forbidden ||
                    response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    System.Diagnostics.Debug.WriteLine("📍 Possible CORS or authorization issue detected");
                }

                // Voor client errors (4xx), geen retry
                if ((int)response.StatusCode >= 400 && (int)response.StatusCode < 500)
                {
                    return response;
                }

                // Voor server errors (5xx), probeer opnieuw
                if (attempt < maxRetries)
                {
                    await Task.Delay(RetryDelayMilliseconds * attempt); // Exponential backoff
                    continue;
                }

                return response;
            }
            catch (TaskCanceledException ex)
            {
                lastException = ex;
                System.Diagnostics.Debug.WriteLine($"⏱ {method} request TIMEOUT (attempt {attempt}/{maxRetries}): {ex.Message}");

                if (attempt < maxRetries)
                {
                    await Task.Delay(RetryDelayMilliseconds * attempt);
                    continue;
                }

                // Last attempt timed out
                var error = _errorService.CreateTimeoutError(
                    $"{method} request timed out after {DefaultTimeoutSeconds} seconds");
                _errorService.HandleError(error);
                return null;
            }
            catch (HttpRequestException ex)
            {
                lastException = ex;
                System.Diagnostics.Debug.WriteLine($"🌐 {method} request NETWORK ERROR (attempt {attempt}/{maxRetries}):");
                System.Diagnostics.Debug.WriteLine($"   Message: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"   InnerException: {ex.InnerException?.Message}");
                System.Diagnostics.Debug.WriteLine($"   This might be a CORS issue if backend is not accessible");

                if (attempt < maxRetries)
                {
                    await Task.Delay(RetryDelayMilliseconds * attempt);
                    continue;
                }

                // Network error
                var error = _errorService.CreateExceptionError(ex,
                    $"Network error during {method} request - Possible CORS issue?");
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
                    $"Error during {method} request");
                _errorService.HandleError(error);
                return null;
            }
        }

        // Alle retries uitgeput
        if (lastException != null)
        {
            var error = _errorService.CreateExceptionError(lastException,
                $"{method} request failed after {maxRetries} attempts");
            _errorService.HandleError(error);
        }

        return null;
    }

    /// <summary>
    /// Verkrijg de onderliggende HttpClient
    /// </summary>
    public HttpClient GetHttpClient() => _httpClient;
}

