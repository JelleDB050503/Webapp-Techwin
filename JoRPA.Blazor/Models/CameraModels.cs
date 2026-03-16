using System.Text.Json.Serialization;

namespace JoRPA.Blazor.Models;

public sealed class CameraResult
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("imageData")]
    public string? ImageData { get; set; }

    [JsonPropertyName("error")]
    public string? Error { get; set; }
}

