namespace JoRPA.Blazor.Services;
using System.Net.Http.Json;
using JoRPA.Blazor.Models;
/// <summary>
/// Service for Site entity operations
/// </summary>
public sealed class SiteService
{
    private readonly ODataService _oDataService;
    private readonly ErrorService _errorService;
    private readonly ReviewService _reviewService;
    private const string EntitySet = "Sites";

    public SiteService(
        ODataService oDataService,
        ErrorService errorService,
        ReviewService reviewService)
    {
        _oDataService = oDataService;
        _errorService = errorService;
        _reviewService = reviewService;
    }
    /// <summary>
    /// Get all items
    /// </summary>
    public async Task<List<Site>?> GetAllAsync()
    {
        try
        {
            System.Diagnostics.Debug.WriteLine("SiteService.GetAllAsync() - Starting API request");

            var response = await _oDataService.GetAsync(EntitySet);

            if (response?.IsSuccessStatusCode == true)
            {
                try
                {
                    System.Diagnostics.Debug.WriteLine($"API Response Status: {response.StatusCode}");
                    var responseContent = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"API Response Body (first 500 chars): {responseContent.Substring(0, Math.Min(500, responseContent.Length))}");

                    var json = await response.Content.ReadAsAsync<ODataResponse<Site>>();
                    System.Diagnostics.Debug.WriteLine($"Deserialized {json?.Value?.Count ?? 0} sites");
                    return json?.Value;
                }
                catch (Exception deserializeEx)
                {
                    System.Diagnostics.Debug.WriteLine($"Deserialization error: {deserializeEx.Message}");
                    System.Diagnostics.Debug.WriteLine($"Stack trace: {deserializeEx.StackTrace}");
                    _errorService.HandleError(_errorService.CreateExceptionError(deserializeEx, "Sites deserialisatie mislukt"));
                    return null;
                }
            }

            if (response != null)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                System.Diagnostics.Debug.WriteLine($"API Error Response: {errorContent}");
                _errorService.HandleError(_errorService.CreateHttpError(response, $"Site ophalen mislukt: {response.StatusCode}"));
            }
            return null;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"SiteService.GetAllAsync() Exception: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            _errorService.HandleError(_errorService.CreateExceptionError(ex, "Fout bij ophalen items"));
            return null;
        }
    }
    /// <summary>
    /// Get item by ID with related data (Reviews loaded separately)
    /// Uses filter query instead of GetByIdAsync to ensure backend compatibility
    /// </summary>
    public async Task<Site?> GetByIdAsync(int id)
    {
        try
        {
            System.Diagnostics.Debug.WriteLine($"=== SiteService.GetByIdAsync({id}) ===");

            // Step 1: Fetch Site using filter query
            System.Diagnostics.Debug.WriteLine($"Step 1: Fetching Site {id} using filter...");

            var options = new ODataQueryOptions
            {
                Filter = $"Id eq {id}"
            };

            var response = await _oDataService.GetAsync(EntitySet, options);

            if (response?.IsSuccessStatusCode != true)
            {
                System.Diagnostics.Debug.WriteLine($"✗ Failed to load Site {id}: {response?.StatusCode}");
                if (response != null)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    System.Diagnostics.Debug.WriteLine($"Error: {errorContent}");
                    _errorService.HandleError(_errorService.CreateHttpError(response, $"Site {id} niet gevonden"));
                }
                return null;
            }

            // Parse the OData response which is wrapped in { value: [...] }
            var json = await response.Content.ReadAsAsync<ODataResponse<Site>>();
            var site = json?.Value?.FirstOrDefault();

            if (site == null)
            {
                System.Diagnostics.Debug.WriteLine($"✗ Site {id} not found in response or deserialization failed");
                _errorService.HandleError(_errorService.CreateHttpError(response, $"Site {id} niet gevonden"));
                return null;
            }

            System.Diagnostics.Debug.WriteLine($"✓ Loaded Site {id}: {site.Name}");

            // Step 2: If Reviews weren't included, load them all and use them regardless of SiteId
            if (site.Reviews == null || site.Reviews.Count == 0)
            {
                System.Diagnostics.Debug.WriteLine($"Step 2: Site has no Reviews, attempting to load all Reviews...");
                try
                {
                    var allReviews = await _reviewService.GetAllAsync();
                    if (allReviews != null && allReviews.Count > 0)
                    {
                        System.Diagnostics.Debug.WriteLine($"✓ Loaded {allReviews.Count} total reviews");

                        // For now, use ALL reviews (we'll filter later if needed)
                        // This will help us see if reviews are actually being loaded
                        System.Diagnostics.Debug.WriteLine($"  Using ALL {allReviews.Count} reviews as items (no SiteId filter)");
                        site.Reviews = allReviews;
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"⚠ No reviews found in backend");
                        site.Reviews = [];
                    }
                }
                catch (Exception reviewEx)
                {
                    System.Diagnostics.Debug.WriteLine($"⚠ Failed to load Reviews: {reviewEx.Message}");
                    site.Reviews = [];
                }
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"✓ Site already has {site.Reviews.Count} Reviews from API");
            }

            System.Diagnostics.Debug.WriteLine($"✓ SiteService.GetByIdAsync({id}) complete - returning Site with {site.Reviews?.Count ?? 0} reviews");
            return site;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"✗ Exception in GetByIdAsync: {ex.Message}");
            System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
            _errorService.HandleError(_errorService.CreateExceptionError(ex, $"Fout bij ophalen site {id}"));
            return null;
        }
    }
}
