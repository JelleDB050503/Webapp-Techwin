namespace JoRPA.Blazor.Models.DTOs;

/// <summary>
/// Data Transfer Object for Site
/// Frontend representation - independent from API schema
/// </summary>
public class SiteDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string ResidentName { get; set; } = string.Empty;
    public string ResidentEmail { get; set; } = string.Empty;
    public string ResidentPhone { get; set; } = string.Empty;
    public string CityName { get; set; } = string.Empty;
    public List<ReviewDto> Reviews { get; set; } = [];
}

