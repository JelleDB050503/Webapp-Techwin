namespace JoRPA.Blazor;

/// <summary>
/// Centralized application route constants to ensure consistency across navigation.
/// Using this class prevents scattered hardcoded route strings and simplifies refactoring.
/// </summary>
public static class AppRoutes
{
    // Root routes
    public const string Home = "/";
    public const string RoleSelection = "/role";
    public const string Dashboard = "/dashboard";

    // Worksite routes
    public const string WorksiteDetailsBase = "/worksite";
    public const string WorksiteReportBase = "/worksite";
    public const string WorksiteSignatureBase = "/worksite";
    public const string WorksiteItemsBase = "/worksite";

    // Demo routes (marked for removal)
    public const string Counter = "/counter";
    public const string Weather = "/weather";

    /// <summary>Gets route to worksite details page for a given worksite ID</summary>
    public static string WorksiteDetail(string id) => $"/worksite/{id}";

    /// <summary>Gets route to worksite report page for a given worksite ID</summary>
    public static string WorksiteReport(string id) => $"/worksite/{id}/report";

    /// <summary>Gets route to worksite signature page for a given worksite ID</summary>
    public static string WorksiteSignature(string id) => $"/worksite/{id}/signature";

    /// <summary>Gets route to item registration page for a given worksite and item ID</summary>
    public static string ItemRegistration(string worksiteId, string itemId) 
        => $"/worksite/{worksiteId}/items/{itemId}";

    /// <summary>Gets route back to role selection (logout/switch roles)</summary>
    public static string SwitchRole() => RoleSelection;

    /// <summary>Gets route back to home (dashboard)</summary>
    public static string ReturnHome() => Dashboard;
}
