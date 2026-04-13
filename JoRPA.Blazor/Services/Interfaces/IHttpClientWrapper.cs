namespace JoRPA.Blazor.Services.Interfaces;

/// <summary>
/// Interface wrapper around HttpClient to enable mocking in tests
/// HttpClient is sealed, so we can't mock it directly with Moq
/// This wrapper provides the methods services need
/// </summary>
public interface IHttpClientWrapper
{
    /// <summary>
    /// Send a GET request
    /// </summary>
    Task<HttpResponseMessage> GetAsync(string requestUri);

    /// <summary>
    /// Send a POST request
    /// </summary>
    Task<HttpResponseMessage> PostAsync(string requestUri, HttpContent content);

    /// <summary>
    /// Send a DELETE request
    /// </summary>
    Task<HttpResponseMessage> DeleteAsync(string requestUri);

    /// <summary>
    /// Send a POST request with JSON serialization
    /// </summary>
    Task<HttpResponseMessage> PostAsJsonAsync<T>(string? requestUri, T value, System.Text.Json.JsonSerializerOptions? options = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Send a generic HTTP request
    /// </summary>
    Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Set default request header
    /// </summary>
    void SetDefaultRequestHeader(string name, string value);

    /// <summary>
    /// Base address for all requests
    /// </summary>
    Uri? BaseAddress { get; set; }
}



