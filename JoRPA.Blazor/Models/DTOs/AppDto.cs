namespace JoRPA.Blazor.Models.DTOs;
/// Frontend representation of Worksite
public class WorksiteDto
{
    public string Id { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string ContactPhone { get; set; } = string.Empty;
    public string ProjectType { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public List<string> Crew { get; set; } = [];
    public List<InstallationItemDto> Items { get; set; } = [];
    public List<NoteDto> Notes { get; set; } = [];
    public List<MaterialDto> Materials { get; set; } = [];
    public List<WorkedHoursDto> WorkedHours { get; set; } = [];
    public WorksiteAttendanceDto? Attendance { get; set; }
    public string? CustomerName { get; set; }
    public string? SignatureData { get; set; }
}
public class InstallationItemDto
{
    public string Id { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Floor { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Remark { get; set; }
    public List<PhotoDto> Photos { get; set; } = [];
}
public class PhotoDto
{
    public string Id { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public int FileSize { get; set; }
    public DateTime CreatedAt { get; set; }
    public string ImageData { get; set; } = string.Empty;
}
public class NoteDto
{
    public string Id { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public bool IsFollowUp { get; set; }
    public string CreatedAt { get; set; } = string.Empty;
    public string? AssignedTo { get; set; }
}
public class MaterialDto
{
    public string Id { get; set; } = string.Empty;
    public string ArticleCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal PricePerUnit { get; set; }
}
public class WorkedHoursDto
{
    public string Id { get; set; } = string.Empty;
    public string Worker { get; set; } = string.Empty;
    public decimal Hours { get; set; }
    public string Role { get; set; } = string.Empty;
    public string? Description { get; set; }
}
public class WorksiteAttendanceDto
{
    public string Id { get; set; } = string.Empty;
    public DateTime? ArrivalTime { get; set; }
    public DateTime? DepartureTime { get; set; }
}
public class UserDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Initials { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = [];
}
public class ArticleDto
{
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal Price { get; set; }
}
