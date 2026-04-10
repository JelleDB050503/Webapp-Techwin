namespace JoRPA.Blazor.Utilities;

/// <summary>
/// Utility class for diagnosing API connectivity and CORS issues
/// Helps identify whether the backend API is accessible and properly configured
/// </summary>
public sealed class ApiDiagnostics
{
    /// <summary>
    /// Perform a diagnostic test to check:
    /// 1. If the backend API is reachable
    /// 2. If CORS headers are properly set
    /// 3. What the actual error responses are
    /// </summary>
    public static async Task<DiagnosticsResult> TestBackendConnectivityAsync(
        HttpClient httpClient,
        string backendUrl,
        string? originUrl = null)
    {
        var result = new DiagnosticsResult();

        try
        {
            // Test 1: Simple GET request
            System.Diagnostics.Debug.WriteLine($"🔍 Testing backend connectivity to {backendUrl}...");

            using (var request = new HttpRequestMessage(HttpMethod.Get, $"{backendUrl}/OData/Sites"))
            {
                // Use provided origin URL or default to current request origin
                if (!string.IsNullOrEmpty(originUrl))
                    request.Headers.Add("Origin", originUrl);
                var response = await httpClient.SendAsync(request);

                result.IsBackendReachable = response.StatusCode != System.Net.HttpStatusCode.ServiceUnavailable;
                result.HttpStatusCode = response.StatusCode;

                // Check CORS headers
                if (response.Headers.TryGetValues("Access-Control-Allow-Origin", out var corsOriginValues))
                {
                    result.CorsAllowOrigin = corsOriginValues.FirstOrDefault();
                    result.HasCorsHeaders = true;
                }
                else
                {
                    result.HasCorsHeaders = false;
                    result.DiagnosticMessage = "❌ CORS headers NOT found - Backend may not have CORS configured";
                }

                // Log response details
                System.Diagnostics.Debug.WriteLine($"Status: {response.StatusCode}");
                System.Diagnostics.Debug.WriteLine($"Has CORS: {result.HasCorsHeaders}");
                if (!string.IsNullOrEmpty(result.CorsAllowOrigin))
                    System.Diagnostics.Debug.WriteLine($"Allow-Origin: {result.CorsAllowOrigin}");

                result.ResponseHeaders = string.Join(", ", response.Headers.Select(h => $"{h.Key}={string.Join(";", h.Value)}"));
            }
        }
        catch (HttpRequestException ex)
        {
            result.IsBackendReachable = false;
            result.DiagnosticMessage = $"❌ Backend not reachable: {ex.Message}";
            System.Diagnostics.Debug.WriteLine(result.DiagnosticMessage);
        }
        catch (Exception ex)
        {
            result.DiagnosticMessage = $"❌ Diagnostic error: {ex.Message}";
            System.Diagnostics.Debug.WriteLine(result.DiagnosticMessage);
        }

        return result;
    }
}

/// <summary>
/// Result of API diagnostics test
/// </summary>
public sealed class DiagnosticsResult
{
    public bool IsBackendReachable { get; set; }
    public bool HasCorsHeaders { get; set; }
    public System.Net.HttpStatusCode HttpStatusCode { get; set; }
    public string? CorsAllowOrigin { get; set; }
    public string? ResponseHeaders { get; set; }
    public string? DiagnosticMessage { get; set; }
}

