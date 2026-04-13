namespace JoRPA.Blazor.Models;

/// <summary>
/// Production entity from OData API
/// </summary>
public class Production
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Memo { get; set; } = string.Empty;
    public DateTime? Planned { get; set; }
    public string Reference { get; set; } = string.Empty;
    public decimal? InvoiceBookedPercentage { get; set; }
    public string RealizationMemo { get; set; } = string.Empty;

    // Foreign Keys
    public int? RequestId { get; set; }
    public int? SiteId { get; set; }
    public int? CustomerId { get; set; }
    public int? RepresentativeEmployeeId { get; set; }
    public int? ProjectLeaderEmployeeId { get; set; }

    // Navigation properties - marked as nullable and ignored to prevent circular reference issues
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public Request? Request { get; set; }

    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public Site? Site { get; set; }

    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public Customer? Customer { get; set; }

    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public Employee? RepresentativeEmployee { get; set; }

    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public Employee? ProjectLeaderEmployee { get; set; }
}

/// <summary>
/// Site entity from OData API
/// </summary>
public class Site
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string ResidentAddress { get; set; } = string.Empty;
    public string ResidentName { get; set; } = string.Empty;
    public string ResidentEmail { get; set; } = string.Empty;
    public string ResidentMobile { get; set; } = string.Empty;
    public string ResidentPhone { get; set; } = string.Empty;
    public string GeoAddress { get; set; } = string.Empty;
    public string GeoCountry { get; set; } = string.Empty;

    // Foreign Keys
    public int? CityId { get; set; }

    // Navigation properties - marked as nullable to prevent circular reference issues
    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public City? City { get; set; }

    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public List<Production>? Productions { get; set; }

    [System.Text.Json.Serialization.JsonIgnore(Condition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public List<Review>? Reviews { get; set; }
}

/// <summary>
/// Customer entity from OData API
/// </summary>
public class Customer
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string MailAddress { get; set; } = string.Empty;
    public string Email1 { get; set; } = string.Empty;
    public string Email2 { get; set; } = string.Empty;
    public string Email3 { get; set; } = string.Empty;
    public string Contact1 { get; set; } = string.Empty;
    public string Contact2 { get; set; } = string.Empty;
    public string Contact3 { get; set; } = string.Empty;
    public string Phone1 { get; set; } = string.Empty;
    public string Phone2 { get; set; } = string.Empty;
    public string Phone3 { get; set; } = string.Empty;
    public string Mobile1 { get; set; } = string.Empty;
    public string Mobile2 { get; set; } = string.Empty;
    public string Mobile3 { get; set; } = string.Empty;

    // Foreign Keys
    public int? CityId { get; set; }

    // Navigation properties
    public City? City { get; set; }
}

/// <summary>
/// Review entity from OData API
/// </summary>
public class Review
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int? Number { get; set; }
    public DateTime? Planned { get; set; }
    public string ProblemMemo { get; set; } = string.Empty;
    public string ResolutionMemo { get; set; } = string.Empty;

    // Foreign Keys
    public int? ProductionId { get; set; }
    public int? SiteId { get; set; }
    public int? CustomerId { get; set; }

    // Navigation properties
    public Production? Production { get; set; }
    public Site? Site { get; set; }
    public Customer? Customer { get; set; }
}

/// <summary>
/// Request entity from OData API
/// </summary>
public class Request
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Memo { get; set; } = string.Empty;
    public DateTime? Planned { get; set; }
    public int? Number { get; set; }
    public string Description { get; set; } = string.Empty;
}

/// <summary>
/// Team entity from OData API
/// </summary>
public class Team
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

/// <summary>
/// Planning entity from OData API
/// </summary>
public class Planning
{
    public int Id { get; set; }
    public string Memo { get; set; } = string.Empty;
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public bool KeepTime { get; set; }

    // Foreign Keys
    public int? TeamId { get; set; }
    public int? ProductionId { get; set; }
    public int? ReviewId { get; set; }
    public int? CustomerId { get; set; }

    // Navigation properties
    public Team? Team { get; set; }
    public Production? Production { get; set; }
    public Review? Review { get; set; }
    public Customer? Customer { get; set; }
}

/// <summary>
/// City entity from OData API
/// </summary>
public class City
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<CityLanguage> CityLanguages { get; set; } = [];
}

/// <summary>
/// CityLanguage entity from OData API
/// </summary>
public class CityLanguage
{
    public int Id { get; set; }
    public int CityId { get; set; }
    public int LanguageId { get; set; }
    public string Name { get; set; } = string.Empty;
}

/// <summary>
/// Employee entity from OData API
/// </summary>
public class Employee
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

/// <summary>
/// ToDoItem entity from OData API
/// </summary>
public class ParameterProductionToDoItem
{
    public int Id { get; set; }
    public string ProductionName { get; set; } = string.Empty;
    public string ProductionTypeName { get; set; } = string.Empty;
    public DateTime? ProductionPlanned { get; set; }
    public DateTime? MeasurementDate { get; set; }
    public string ParameterName { get; set; } = string.Empty;
}

/// <summary>
/// JWT Token response from login
/// </summary>
public class AuthTokenResponse
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public int ExpiresIn { get; set; }
    public string TokenType { get; set; } = "Bearer";
}

/// <summary>
/// OData query options for filtering/sorting
/// </summary>
public class ODataQueryOptions
{
    public string? Filter { get; set; }
    public string? OrderBy { get; set; }
    public int? Skip { get; set; }
    public int? Top { get; set; }
    public string? Select { get; set; }
    public string? Expand { get; set; }
    public bool? Count { get; set; }

    public override string ToString()
    {
        var parts = new List<string>();

        if (!string.IsNullOrEmpty(Filter))
            parts.Add($"$filter={Uri.EscapeDataString(Filter)}");

        if (!string.IsNullOrEmpty(OrderBy))
            parts.Add($"$orderby={Uri.EscapeDataString(OrderBy)}");

        if (Skip.HasValue)
            parts.Add($"$skip={Skip}");

        if (Top.HasValue)
            parts.Add($"$top={Top}");

        if (!string.IsNullOrEmpty(Select))
            parts.Add($"$select={Uri.EscapeDataString(Select)}");

        if (!string.IsNullOrEmpty(Expand))
            parts.Add($"$expand={Uri.EscapeDataString(Expand)}");

        if (Count.HasValue)
            parts.Add($"$count={Count}");

        return parts.Count > 0 ? "?" + string.Join("&", parts) : "";
    }
}

/// <summary>
/// OData response wrapper - Contains collection of entities returned from OData API
/// Standard OData response format: { "value": [...] }
/// </summary>
/// <typeparam name="T">Entity type in the response collection</typeparam>
public sealed class ODataResponse<T>
{
    /// <summary>
    /// Collection of entities returned by OData API
    /// </summary>
    public List<T>? Value { get; set; } = [];
}

