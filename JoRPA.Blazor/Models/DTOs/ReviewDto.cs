namespace JoRPA.Blazor.Models.DTOs;

/// <summary>
/// Data Transfer Object for Review
/// Frontend representation - independent from API schema
/// </summary>
public class ReviewDto
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public DateTime? Planned { get; set; }
    public string ProblemMemo { get; set; } = string.Empty;
    public string ResolutionMemo { get; set; } = string.Empty;
}

