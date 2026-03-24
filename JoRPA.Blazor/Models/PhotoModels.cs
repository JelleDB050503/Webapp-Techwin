namespace JoRPA.Blazor.Models;

/// <summary>
/// Vertegenwoordigt een foto gekoppeld aan een werkplaats of installatieitem
/// Slaat metagegevens en base64-gecodeerde afbeeldingsgegevens op
/// </summary>
public sealed class Photo
{
    public required string Id { get; init; }
    public required string WorksiteId { get; init; }
    public required string ItemId { get; init; }
    public required string FileName { get; init; }
    public required string ContentType { get; init; }
    public required long FileSize { get; init; }
    public required DateTime CreatedAt { get; init; }
    public required string ImageData { get; init; }  // Base64 encoded image data (data:image/png;base64,...)
}
