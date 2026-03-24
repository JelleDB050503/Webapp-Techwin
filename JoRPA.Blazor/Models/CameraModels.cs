using System.Text.Json.Serialization;

namespace JoRPA.Blazor.Models;

/// <summary>
/// Vertegenwoordigt het resultaat van een camerabewerking van JavaScript interop
/// Wordt gebruikt als de geretourneerde waarde van camera-opname- en uploadbewerkingen
/// </summary>
public sealed class CameraResult
{
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    [JsonPropertyName("imageData")]
    public string? ImageData { get; set; }

    [JsonPropertyName("error")]
    public string? Error { get; set; }
}

