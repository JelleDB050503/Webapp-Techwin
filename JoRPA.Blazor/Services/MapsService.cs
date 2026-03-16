using Microsoft.JSInterop;

namespace JoRPA.Blazor.Services;

public sealed class MapsService
{
    private readonly IJSRuntime _js;

    public MapsService(IJSRuntime js)
    {
        _js = js;
    }

    /// <summary>
    /// Opens Google Maps with route to the specified address in a new tab
    /// </summary>
    public async Task OpenMapsForAddress(string address, string postalCode, string city)
    {
        try
        {
            var fullAddress = $"{address}, {postalCode} {city}";
            var mapsUrl = $"https://maps.google.com/?q={Uri.EscapeDataString(fullAddress)}";
            await _js.InvokeVoidAsync("window.open", mapsUrl, "_blank");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error opening maps: {ex.Message}");
        }
    }

    /// <summary>
    /// Opens Google Maps with route to the specified full address in a new tab
    /// </summary>
    public async Task OpenMapsForAddress(string fullAddress)
    {
        try
        {
            var mapsUrl = $"https://maps.google.com/?q={Uri.EscapeDataString(fullAddress)}";
            await _js.InvokeVoidAsync("window.open", mapsUrl, "_blank");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error opening maps: {ex.Message}");
        }
    }
}

