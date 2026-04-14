namespace JoRPA.Blazor.Services;

using System.Net.Http.Json;
using JoRPA.Blazor.Services.Interfaces;

/// <summary>
/// Wrapper rond HttpClient om mocking in tests mogelijk te maken
/// Biedt een testbare abstractie voor HttpClient-operaties
/// </summary>
public class HttpClientWrapper : IHttpClientWrapper
{
    private readonly HttpClient _httpClient;

    public HttpClientWrapper(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Verstuur een GET-aanvraag
    /// </summary>
    public async Task<HttpResponseMessage> GetAsync(string requestUri)
    {
        return await _httpClient.GetAsync(requestUri);
    }

    /// <summary>
    /// Verstuur een POST-aanvraag
    /// </summary>
    public async Task<HttpResponseMessage> PostAsync(string requestUri, HttpContent content)
    {
        return await _httpClient.PostAsync(requestUri, content);
    }

    /// <summary>
    /// Verstuur een DELETE-aanvraag
    /// </summary>
    public async Task<HttpResponseMessage> DeleteAsync(string requestUri)
    {
        return await _httpClient.DeleteAsync(requestUri);
    }

    /// <summary>
    /// Verstuur een POST-aanvraag met JSON-serialisatie
    /// </summary>
    public async Task<HttpResponseMessage> PostAsJsonAsync<T>(string? requestUri, T value, System.Text.Json.JsonSerializerOptions? options = null, CancellationToken cancellationToken = default)
    {
        return await _httpClient.PostAsJsonAsync(requestUri, value, options, cancellationToken);
    }

    /// <summary>
    /// Verstuur een generieke HTTP-aanvraag
    /// </summary>
    public async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken = default)
    {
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



