namespace JoRPA.Blazor.Models;

/// <summary>
/// Vertegenwoordigt een geverifieerde gebruiker in het systeem
/// </summary>
public sealed class User
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string Initials { get; init; }
    public string? HashedPin { get; set; }  // Gehasht PIN (SHA256)
    public bool HasSetupPin { get; set; }   // True als gebruiker PIN heeft ingesteld
    public required List<string> Roles { get; init; }
}

/// <summary>
/// Vertegenwoordigt een bouwprojecttype
/// </summary>
public enum ProjectType
{
    NewBuild,
    Renovation,
    Inspection
}

/// <summary>
/// Vertegenwoordigt de huidige status van een werkplaats
/// </summary>
public enum WorksiteStatus
{
    Scheduled,
    InProgress,
    Completed
}

/// <summary>
/// Vertegenwoordigt de installatiestatus van een werkplaatsitem
/// </summary>
public enum ItemStatus
{
    Pending,
    Installed,
    Issue
}

/// <summary>
/// Vertegenwoordigt het type installatieitem (Raam, Deur, enz.)
/// </summary>
public enum ItemType
{
    Window,
    Door,
    SlidingDoor,
    BayWindow
}

/// <summary>
/// Vertegenwoordigt een bouwitem dat op een werkplaats moet worden geïnstalleerd
/// Houdt status, locatie, hoeveelheid en bijbehorende foto's bij
/// </summary>
public sealed class InstallationItem
{
    public required string Id { get; init; }
    public required ItemType Type { get; init; }
    public required string Description { get; set; }
    public required string Floor { get; set; }
    public required string Location { get; set; }
    public required int Quantity { get; set; }
    public required ItemStatus Status { get; set; }
    public string? Remark { get; set; }
    public List<string> Photos { get; set; } = [];
}

/// <summary>
/// Vertegenwoordigt een notitie of vervolgproces gekoppeld aan een werkplaats
/// </summary>
public sealed class Note
{
    public required string Id { get; init; }
    public required string Text { get; init; }
    public required string Author { get; init; }
    public required bool IsFollowUp { get; init; }
    public required string CreatedAt { get; init; }
    public string? AssignedTo { get; init; }
}

/// <summary>
/// Vertegenwoordigt een materiaal of artikel dat op een werkplaats wordt gebruikt
/// Houdt hoeveelheid, eenheidstype en kostgegevens bij
/// </summary>
public sealed class Material
{
    public required string Id { get; init; }
    public required string ArticleCode { get; init; }
    public required string Name { get; init; }
    public required int Quantity { get; init; }
    public required string Unit { get; init; }
    public required decimal PricePerUnit { get; init; }
}

/// <summary>
/// Vertegenwoordigt gewerkte uren geregistreerd door een werknemer op een werkplaats
/// </summary>
public sealed class WorkedHours
{
    public required string Id { get; init; }
    public required string Worker { get; init; }
    public required decimal Hours { get; init; }
    public required string Role { get; init; }
    public string? Description { get; init; }
}

/// <summary>
/// Vertegenwoordigt aanwezig- en afmaalpunten voor het bijhouden van werktijden op een werkplaats
/// </summary>
public sealed class WorksiteAttendance
{
    public required string Id { get; init; }
    public DateTime? ArrivalTime { get; set; }
    public DateTime? DepartureTime { get; set; }
}

/// <summary>
/// Vertegenwoordigt een bouwwerkplaats met alle bijbehorende gegevens
/// Houdt items, notities, materialen, werkuren, aanwezigheid en klanthandtekening bij
/// </summary>
public sealed class Worksite
{
    public required string Id { get; init; }
    public required string Address { get; init; }
    public required string City { get; init; }
    public required string PostalCode { get; init; }
    public required string ContactPerson { get; init; }
    public required string ContactPhone { get; init; }
    public required ProjectType ProjectType { get; init; }
    public required WorksiteStatus Status { get; set; }
    public required string Date { get; init; }
    public required List<string> Crew { get; init; }
    public required List<InstallationItem> Items { get; init; }
    public required List<Note> Notes { get; init; }
    public required List<Material> Materials { get; init; }
    public List<WorkedHours> WorkedHours { get; init; } = [];
    public WorksiteAttendance? Attendance { get; set; }
    public string? CustomerName { get; set; }
    public string? SignatureData { get; set; }
}

/// <summary>
/// Vertegenwoordigt een catalogusartikel/materiaal dat op een werkplaats kan worden gebruikt
/// </summary>
public sealed class Article
{
    public int Id { get; set; }
    public required string Code { get; init; }
    public required string Name { get; init; }
    public required string Unit { get; init; }
    public required decimal Price { get; init; }
}

