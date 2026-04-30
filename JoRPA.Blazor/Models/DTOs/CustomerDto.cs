namespace JoRPA.Blazor.Models.DTOs;

/// <summary>
/// Data Transfer Object for Customer
/// Frontend representation - independent from API schema
/// </summary>
public class CustomerDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string CityName { get; set; } = string.Empty;
}

