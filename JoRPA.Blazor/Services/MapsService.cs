using Microsoft.JSInterop;

namespace JoRPA.Blazor.Services;

/// <summary>
/// Service voor het integreren van Google Maps-functionaliteit
/// Opent Google Maps met werkplaatsadressen in nieuwe browsertabbladen
/// </summary>
public sealed class MapsService
{
    private readonly IJSRuntime _js;

    /// <summary>
    /// Initialiseert de MapsService met JavaScript interop runtime
    /// </summary>
    public MapsService(IJSRuntime js)
    {
        _js = js;
    }

    /// <summary>
    /// Opent Google Maps met route naar de opgegeven adresonderdelen in een nieuw tabblad
    /// </summary>
    /// <param name="address">Het straatadres</param>
    /// <param name="postalCode">De postcode</param>
    /// <param name="city">De stadnaam</param>
    public async Task OpenMapsForAddress(string address, string postalCode, string city)
    {
        try
        {
            // Combineer address-onderdelen tot één volledige adresstring
            var fullAddress = $"{address}, {postalCode} {city}";
            // Maak Google Maps URL met URL-encoded adres (replace spaties enspeciale karakters)
            var mapsUrl = $"https://maps.google.com/?q={Uri.EscapeDataString(fullAddress)}";
            // Roep JavaScript aan om URL in nieuw tabblad te openen
            await _js.InvokeVoidAsync("window.open", mapsUrl, "_blank");
        }
        catch (Exception ex)
        {
            // TODO: Error handling moet naar ErrorService gaan, niet alleen naar console
            // TODO: Gebruiker moet feedback krijgen als het openen van Google Maps mislukt
            Console.WriteLine($"Error opening maps: {ex.Message}");
        }
    }

    /// <summary>
    /// Opent Google Maps met route naar het opgegeven volledige adres in een nieuw tabblad
    /// </summary>
    /// <param name="fullAddress">De volledige adresreeks</param>
    public async Task OpenMapsForAddress(string fullAddress)
    {
        try
        {
            // Maak Google Maps URL met het volledige adres
            var mapsUrl = $"https://maps.google.com/?q={Uri.EscapeDataString(fullAddress)}";
            // Open de URL in een nieuw browser-tab
            await _js.InvokeVoidAsync("window.open", mapsUrl, "_blank");
        }
        catch (Exception ex)
        {
            // TODO: Error handling moet naar ErrorService gaan, niet alleen naar console
            // TODO: Gebruiker moet feedback krijgen als het openen van Google Maps mislukt
            Console.WriteLine($"Error opening maps: {ex.Message}");
        }
    }
}

