using System.Net;
using System.Text.Json;
using JoRPA.Blazor.Services.Interfaces;

namespace JoRPA.Blazor.Services.Mock;

/// <summary>
/// Mock HTTP Client Wrapper - Simulates HTTP requests voor testing/demo
/// </summary>
public class MockHttpClientWrapper : IHttpClientWrapper
{
    private readonly Random _random = new();
    private const int SimulationDelayMs = 300;
    private const int ErrorChancePercent = 2;
    private Dictionary<string, string> _defaultHeaders = new();

    public Uri? BaseAddress { get; set; }

    public async Task<HttpResponseMessage> GetAsync(string requestUri)
    {
        await SimulateNetworkDelay();
        if (ShouldSimulateError())
            return new HttpResponseMessage(HttpStatusCode.InternalServerError);

        return new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"value\":[]}", System.Text.Encoding.UTF8, "application/json")
        };
    }

    public async Task<HttpResponseMessage> PostAsync(string requestUri, HttpContent content)
    {
        await SimulateNetworkDelay();
        if (ShouldSimulateError())
            return new HttpResponseMessage(HttpStatusCode.BadRequest);

        var response = new HttpResponseMessage(HttpStatusCode.Created) { Content = content };
        response.Headers.Add("Location", $"{requestUri}(1)");
        return response;
    }

    public async Task<HttpResponseMessage> PostAsJsonAsync<T>(string? requestUri, T value, JsonSerializerOptions? options = null, CancellationToken cancellationToken = default)
    {
        await SimulateNetworkDelay();
        if (ShouldSimulateError())
            return new HttpResponseMessage(HttpStatusCode.BadRequest);

        var json = JsonSerializer.Serialize(value, options);
        var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        var response = new HttpResponseMessage(HttpStatusCode.Created) { Content = content };
        response.Headers.Add("Location", $"{requestUri}(1)");
        return response;
    }

    public async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken = default)
    {
        await SimulateNetworkDelay();
        if (ShouldSimulateError())
            return new HttpResponseMessage(HttpStatusCode.BadRequest);

        return new HttpResponseMessage(HttpStatusCode.OK) { Content = request.Content };
    }

    public async Task<HttpResponseMessage> DeleteAsync(string requestUri)
    {
        await SimulateNetworkDelay();
        if (ShouldSimulateError())
            return new HttpResponseMessage(HttpStatusCode.BadRequest);

        return new HttpResponseMessage(HttpStatusCode.NoContent);
    }

    public void SetDefaultRequestHeader(string name, string value)
    {
        _defaultHeaders[name] = value;
    }

    private async Task SimulateNetworkDelay() => await Task.Delay(SimulationDelayMs);
    private bool ShouldSimulateError() => _random.Next(0, 100) < ErrorChancePercent;
}

