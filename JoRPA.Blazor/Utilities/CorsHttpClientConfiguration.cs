namespace JoRPA.Blazor.Utilities;

using System.Net.Http.Headers;

/// <summary>
/// CORS-aware HTTP client configuration
/// Configures HttpClient with headers and settings to work properly with cross-origin requests
///
/// WHY THIS IS NEEDED:
/// - Frontend runs on localhost:5120
/// - Backend API runs on localhost:8000 (different origin)
/// - Browser CORS policy blocks cross-origin requests unless properly configured
/// - This utility adds necessary headers and configurations
///
/// NOTE: In Blazor WebAssembly, HttpClientHandler limitations apply.
/// We use the default handler which is managed by the browser's fetch API.
/// </summary>
public sealed class CorsHttpClientHandler : HttpClientHandler
{
    public CorsHttpClientHandler()
    {
        // Allow redirects
        AllowAutoRedirect = true;
        // Note: UseCookies and CookieContainer are not supported in WebAssembly
        // The browser automatically handles cookies with the fetch API
    }
}

/// <summary>
/// Helper to configure HttpClient for CORS scenarios
/// </summary>
public sealed class CorsHttpClientConfigurator
{
    /// <summary>
    /// Configures an HttpClient with CORS-friendly settings
    /// Should be called when creating/registering HttpClient services
    /// </summary>
    public static HttpClient ConfigureForCors(HttpClient client, string apiBaseUrl)
    {
        // Add headers that help with CORS
        client.DefaultRequestHeaders.Add("Accept", "application/json");
        client.DefaultRequestHeaders.Add("X-Requested-With", "XMLHttpRequest");

        // For CORS preflight requests
        client.DefaultRequestHeaders.CacheControl = new CacheControlHeaderValue
        {
            NoCache = true,
            NoStore = true,
            MustRevalidate = true
        };

        return client;
    }
}


