namespace JoRPA.Blazor.Models;

/// <summary>
/// Vertegenwoordigt een geverifieerde gebruiker in het systeem
/// Maps from OData API User entity
/// </summary>
public sealed class User
{
    // Required fields from API - Id is an int in the API response
    [System.Text.Json.Serialization.JsonPropertyName("Id")]
    public int IdValue { get; set; }  // Stored as int from API

    // Property that returns as string for compatibility
    [System.Text.Json.Serialization.JsonIgnore]
    public string Id => IdValue.ToString();

    [System.Text.Json.Serialization.JsonPropertyName("Name")]
    public string Name { get; set; } = string.Empty;

    [System.Text.Json.Serialization.JsonPropertyName("PinCode")]
    public string? PinCode { get; set; }  // Encrypted PIN from API

    // Additional fields from API (we accept but may not use all)
    public int? EmployeeId { get; set; }
    public string? Password { get; set; }
    public string? WindowsDomain { get; set; }
    public string? WindowsUser { get; set; }
    public int? LanguageId { get; set; }
    public bool JoRPA { get; set; }
    public string? Guid { get; set; }
    public bool Active { get; set; } = true;
    public string? MailAddress { get; set; }
    public string? MailSMTPUserName { get; set; }
    public int MailMethod { get; set; }
    public bool CanAccessWebAPI { get; set; }

    // Computed properties for Blazor app
    public string Initials
    {
        get
        {
            if (string.IsNullOrEmpty(Name))
                return "?";
            var parts = Name.Split(' ');
            if (parts.Length >= 2)
                return $"{parts[0][0]}{parts[parts.Length - 1][0]}".ToUpper();
            return Name.Substring(0, Math.Min(2, Name.Length)).ToUpper();
        }
    }

    public List<string> Roles
    {
        get
        {
            var roles = new List<string>();
            // Determine roles based on API properties
            if (JoRPA)
                roles.Add("JoRPA");
            if (!string.IsNullOrEmpty(WindowsUser))
                roles.Add("Windows");
            if (CanAccessWebAPI)
                roles.Add("WebAPI");
            if (roles.Count == 0)
                roles.Add("User");
            return roles;
        }
    }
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
    public List<Photo> Photos { get; set; } = [];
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

/// <summary>
/// Vertegenwoordigt het resultaat van een succesvol authenticatieverzoek
/// Bevat JWT-token en refresh token voor sessie management
/// BIJGEWERKT: Mei 2026 - Nieuwe API authenticatie-response
/// </summary>
public sealed class ApiLogonResult
{
    [System.Text.Json.Serialization.JsonPropertyName("Id")]
    public int Id { get; set; }

    [System.Text.Json.Serialization.JsonPropertyName("UserName")]
    public string UserName { get; set; }

    [System.Text.Json.Serialization.JsonPropertyName("Email")]
    public string Email { get; set; }

    /// <summary>
    /// JWT Access Token - Gebruikt voor autorisatie in API requests
    /// </summary>
    [System.Text.Json.Serialization.JsonPropertyName("JwtToken")]
    public string JwtToken { get; set; }

    /// <summary>
    /// Refresh Token - Gebruikt om nieuw JWT Token op te halen
    /// Wordt opgeslagen in HttpOnly cookie door browser
    /// </summary>
    [System.Text.Json.Serialization.JsonPropertyName("RefreshToken")]
    [System.Text.Json.Serialization.JsonIgnore]
    public string RefreshToken { get; set; }
}

/// <summary>
/// Vertegenwoordigt een contactpersoon met meerdere contactmogelijkheden
/// Gebruikt in Planning en Site informatie
/// </summary>
public sealed class ContactAPI
{
    [System.Text.Json.Serialization.JsonPropertyName("ContactId")]
    public int ContactId { get; set; }

    [System.Text.Json.Serialization.JsonPropertyName("ContactType")]
    public int ContactType { get; set; }

    [System.Text.Json.Serialization.JsonPropertyName("FirstName")]
    public string FirstName { get; set; }

    [System.Text.Json.Serialization.JsonPropertyName("LastName")]
    public string LastName { get; set; }

    [System.Text.Json.Serialization.JsonPropertyName("PhonePrivate")]
    public string PhonePrivate { get; set; }

    [System.Text.Json.Serialization.JsonPropertyName("PhoneWork")]
    public string PhoneWork { get; set; }

    [System.Text.Json.Serialization.JsonPropertyName("MobilePrivate")]
    public string MobilePrivate { get; set; }

    [System.Text.Json.Serialization.JsonPropertyName("MobileWork")]
    public string MobileWork { get; set; }

    [System.Text.Json.Serialization.JsonPropertyName("EmailPrivate")]
    public string EmailPrivate { get; set; }

    [System.Text.Json.Serialization.JsonPropertyName("EmailWork")]
    public string EmailWork { get; set; }

    // Computed properties
    public string FullName => $"{FirstName} {LastName}".Trim();
    public string PreferredPhone => !string.IsNullOrEmpty(PhoneWork) ? PhoneWork :
                                   !string.IsNullOrEmpty(PhonePrivate) ? PhonePrivate :
                                   !string.IsNullOrEmpty(MobileWork) ? MobileWork :
                                   !string.IsNullOrEmpty(MobilePrivate) ? MobilePrivate : string.Empty;
    public string PreferredEmail => !string.IsNullOrEmpty(EmailWork) ? EmailWork : EmailPrivate;
}
