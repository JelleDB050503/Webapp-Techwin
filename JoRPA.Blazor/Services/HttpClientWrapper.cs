namespace JoRPA.Blazor.Services;

using System.Net.Http.Json;
using JoRPA.Blazor.Services.Interfaces;

/// <summary>
/// Wrapper rond HttpClient om mocking in tests mogelijk te maken
/// Biedt een testbare abstractie voor HttpClient-operaties
///
/// UPDATED: Voegt JWT Bearer token automatisch toe aan alle API-aanvragen
/// </summary>
public class HttpClientWrapper : IHttpClientWrapper
{
    private readonly HttpClient _httpClient;
    private readonly JwtTokenManager? _tokenManager;

    public HttpClientWrapper(HttpClient httpClient, JwtTokenManager? tokenManager = null)
    {
        _httpClient = httpClient;
        _tokenManager = tokenManager;
    }

    /// <summary>
    /// Voegt JWT Bearer token toe aan request headers
    /// Vernieuwt token automatisch indien nodig
    /// </summary>
    private async Task EnsureAuthorizationHeaderAsync(HttpRequestMessage request)
    {
        if (_tokenManager == null) return;

        try
        {
            // Controleer of token moet worden vernieuwd
            if (_tokenManager.ShouldRefreshToken())
            {
                System.Diagnostics.Debug.WriteLine("[HttpClientWrapper] Token moet worden vernieuwd");
                await _tokenManager.RefreshTokenViaEndpointAsync();
            }

            var token = _tokenManager.GetCurrentToken();
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
                System.Diagnostics.Debug.WriteLine("[HttpClientWrapper] Authorization header toegevoegd");
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[HttpClientWrapper] Fout bij authorization: {ex.Message}");
        }
    }

    /// <summary>
    /// Verstuur een GET-aanvraag
    /// </summary>
    public async Task<HttpResponseMessage> GetAsync(string requestUri)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, requestUri);
        await EnsureAuthorizationHeaderAsync(request);
        return await _httpClient.SendAsync(request);
    }

    /// <summary>
    /// Verstuur een POST-aanvraag
    /// </summary>
    public async Task<HttpResponseMessage> PostAsync(string requestUri, HttpContent content)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, requestUri) { Content = content };
        await EnsureAuthorizationHeaderAsync(request);
        return await _httpClient.SendAsync(request);
    }

    /// <summary>
    /// Verstuur een DELETE-aanvraag
    /// </summary>
    public async Task<HttpResponseMessage> DeleteAsync(string requestUri)
    {
        using var request = new HttpRequestMessage(HttpMethod.Delete, requestUri);
        await EnsureAuthorizationHeaderAsync(request);
        return await _httpClient.SendAsync(request);
    }

    /// <summary>
    /// Verstuur een POST-aanvraag met JSON-serialisatie
    /// </summary>
    public async Task<HttpResponseMessage> PostAsJsonAsync<T>(string? requestUri, T value, System.Text.Json.JsonSerializerOptions? options = null, CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, requestUri);
        request.Content = JsonContent.Create(value, options: options);
        await EnsureAuthorizationHeaderAsync(request);
        return await _httpClient.SendAsync(request, cancellationToken);
    }

    /// <summary>
    /// Verstuur een generieke HTTP-aanvraag
    /// </summary>
    public async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken = default)
    {
        await EnsureAuthorizationHeaderAsync(request);
        return await _httpClient.SendAsync(request, cancellationToken);
    }

    /// <summary>
    /// Stel standaardaanvraagheader in
    /// </summary>
    public void SetDefaultRequestHeader(string name, string value)
    {
        _httpClient.DefaultRequestHeaders.Add(name, value);
    }

    /// <summary>
    /// Basisadres voor alle aanvragen
    /// </summary>
    public Uri? BaseAddress
    {
        get => _httpClient.BaseAddress;
        set => _httpClient.BaseAddress = value;
    }
}



