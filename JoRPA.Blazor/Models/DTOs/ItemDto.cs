namespace JoRPA.Blazor.Models.DTOs;

/// <summary>
/// Data Transfer Object for Item
/// Frontend representation - independent from API schema
/// </summary>
public class ItemDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public bool IsAvailable { get; set; }
    public int? Quantity { get; set; }
}

