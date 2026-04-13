namespace JoRPA.Blazor.Services;

using System.Net.Http.Json;
using JoRPA.Blazor.Services.Interfaces;

/// <summary>
/// Wrapper around HttpClient to enable mocking in tests
/// Provides a testable abstraction for HttpClient operations
/// </summary>
public class HttpClientWrapper : IHttpClientWrapper
{
    private readonly HttpClient _httpClient;

    public HttpClientWrapper(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <summary>
    /// Send a GET request
    /// </summary>
    public async Task<HttpResponseMessage> GetAsync(string requestUri)
    {
        return await _httpClient.GetAsync(requestUri);
    }

    /// <summary>
    /// Send a POST request
    /// </summary>
    public async Task<HttpResponseMessage> PostAsync(string requestUri, HttpContent content)
    {
        return await _httpClient.PostAsync(requestUri, content);
    }

    /// <summary>
    /// Send a DELETE request
    /// </summary>
    public async Task<HttpResponseMessage> DeleteAsync(string requestUri)
    {
        return await _httpClient.DeleteAsync(requestUri);
    }

    /// <summary>
    /// Send a POST request with JSON serialization
    /// </summary>
    public async Task<HttpResponseMessage> PostAsJsonAsync<T>(string? requestUri, T value, System.Text.Json.JsonSerializerOptions? options = null, CancellationToken cancellationToken = default)
    {
        return await _httpClient.PostAsJsonAsync(requestUri, value, options, cancellationToken);
    }

    /// <summary>
    /// Send a generic HTTP request
    /// </summary>
    public async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken = default)
    {
        return await _httpClient.SendAsync(request, cancellationToken);
    }

    /// <summary>
    /// Set default request header
    /// </summary>
    public void SetDefaultRequestHeader(string name, string value)
    {
        _httpClient.DefaultRequestHeaders.Add(name, value);
    }

    /// <summary>
    /// Base address for all requests
    /// </summary>
    public Uri? BaseAddress
    {
        get => _httpClient.BaseAddress;
        set => _httpClient.BaseAddress = value;
    }
}



