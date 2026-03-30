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
    public required string Code { get; init; }
    public required string Name { get; init; }
    public required string Unit { get; init; }
    public required decimal Price { get; init; }
}

public static class SeedData
{
    public static readonly IReadOnlyList<User> Users =
    [
        new() { Id = "1", Name = "Jan Pieters", Initials = "JP", HashedPin = null, HasSetupPin = false, Roles = ["Installer", "Team Leader"] },
        new() { Id = "2", Name = "Marc Dubois", Initials = "MD", HashedPin = null, HasSetupPin = false, Roles = ["Installer"] },
        new() { Id = "3", Name = "Lisa Claeys", Initials = "LC", HashedPin = null, HasSetupPin = false, Roles = ["Installer", "Team Leader", "Backoffice"] },
        new() { Id = "4", Name = "Tom Vandenberghe", Initials = "TV", HashedPin = null, HasSetupPin = false, Roles = ["Team Leader", "Backoffice"] }
    ];

    public static readonly IReadOnlyList<Article> Articles =
    [
        new() { Code = "SIL-001", Name = "Silicone kit white", Unit = "pcs", Price = 4.95m },
        new() { Code = "SIL-002", Name = "Silicone kit gray", Unit = "pcs", Price = 4.95m },
        new() { Code = "SCR-M6", Name = "Mounting screws M6 (box)", Unit = "box", Price = 8.50m },
        new() { Code = "FOAM-001", Name = "Expanding foam", Unit = "pcs", Price = 7.20m }
    ];

    public static List<Worksite> CreateWorksites() =>
    [
        new()
        {
            Id = "ws1",
            Address = "Nieuwstraat 45",
            City = "Gent",
            PostalCode = "9000",
            ContactPerson = "Peter Janssen",
            ContactPhone = "+32 9 123 45 67",
            ProjectType = ProjectType.NewBuild,
            Status = WorksiteStatus.InProgress,
            Date = "2026-03-13",
            Crew = ["Jan Pieters", "Tom Vandenberghe"],
            Items =
            [
                new() { Id = "i1", Type = ItemType.Window, Description = "PVC raam 120x140cm", Floor = "Ground floor", Location = "Living room", Quantity = 2, Status = ItemStatus.Installed, Remark = "Installed without issues", Photos = ["photo1"] },
                new() { Id = "i2", Type = ItemType.Window, Description = "PVC raam 80x120cm", Floor = "Ground floor", Location = "Kitchen", Quantity = 1, Status = ItemStatus.Pending, Photos = [] },
                new() { Id = "i3", Type = ItemType.Door, Description = "Entrance door 100x220cm", Floor = "Ground floor", Location = "Entrance", Quantity = 1, Status = ItemStatus.Issue, Remark = "Frame not level", Photos = ["photo2"] }
            ],
            Notes =
            [
                new() { Id = "n1", Text = "Customer requests extra sealing around kitchen window", Author = "Jan Pieters", IsFollowUp = false, CreatedAt = "09:30" },
                new() { Id = "n2", Text = "Front door frame needs replacement", Author = "Jan Pieters", IsFollowUp = true, CreatedAt = "10:15", AssignedTo = "Backoffice" }
            ],
            Materials =
            [
                new() { Id = "m1", ArticleCode = "SIL-001", Name = "Silicone kit white", Quantity = 3, Unit = "pcs", PricePerUnit = 4.95m }
            ]
        },
        new()
        {
            Id = "ws2",
            Address = "Brugsesteenweg 112",
            City = "Kortrijk",
            PostalCode = "8500",
            ContactPerson = "Marie Declercq",
            ContactPhone = "+32 56 789 01 23",
            ProjectType = ProjectType.Renovation,
            Status = WorksiteStatus.Scheduled,
            Date = "2026-03-13",
            Crew = ["Marc Dubois", "Lisa Claeys"],
            Items =
            [
                new() { Id = "i7", Type = ItemType.Window, Description = "Wooden frame 90x130cm", Floor = "Ground floor", Location = "Living room", Quantity = 3, Status = ItemStatus.Pending, Photos = [] },
                new() { Id = "i8", Type = ItemType.Door, Description = "Rear door 90x210cm", Floor = "Ground floor", Location = "Back yard", Quantity = 1, Status = ItemStatus.Pending, Photos = [] }
            ],
            Notes = [],
            Materials = []
        },
        new()
        {
            Id = "ws3",
            Address = "Antwerpsestraat 8",
            City = "Mechelen",
            PostalCode = "2800",
            ContactPerson = "Frank Wouters",
            ContactPhone = "+32 15 456 78 90",
            ProjectType = ProjectType.Inspection,
            Status = WorksiteStatus.Scheduled,
            Date = "2026-03-14",
            Crew = ["Jan Pieters"],
            Items =
            [
                new() { Id = "i10", Type = ItemType.Window, Description = "PVC raam 120x140cm", Floor = "Various floors", Location = "Various", Quantity = 8, Status = ItemStatus.Pending, Photos = [] }
            ],
            Notes =
            [
                new() { Id = "n3", Text = "Follow-up inspection after renovation", Author = "Backoffice", IsFollowUp = false, CreatedAt = "08:00" }
            ],
            Materials = []
        }
    ];
}