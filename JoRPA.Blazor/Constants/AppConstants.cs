namespace JoRPA.Blazor.Constants;

/// <summary>
/// PIN-gerelateerde constanten en validatieregels
/// </summary>
public static class PinConstants
{
    /// <summary>
    /// Vereiste PIN-lengte
    /// </summary>
    public const int PIN_LENGTH = 4;

    /// <summary>
    /// Maximum aantal PIN-pogingen voordat lockout
    /// </summary>
    public const int MAX_LOGIN_ATTEMPTS = 5;

    /// <summary>
    /// Lockout duur in minuten
    /// </summary>
    public const int LOCKOUT_MINUTES = 15;

    /// <summary>
    /// PIN moet alleen cijfers bevatten
    /// </summary>
    public const string PIN_PATTERN = @"^\d{4}$";

    // Error Messages
    public const string PIN_LENGTH_ERROR = "PIN moet exact {PIN_LENGTH} cijfers zijn";
    public const string PIN_MAX_DIGITS_ERROR = "Maximaal {PIN_LENGTH} cijfers";
    public const string PIN_MISMATCH_ERROR = "PIN's komen niet overeen. Zorg ervoor dat je beide PIN's identiek invoert";
    public const string PIN_INVALID_ERROR = "Onjuiste PIN. Probeer opnieuw";
    public const string PIN_INVALID_FORMAT_ERROR = "PIN mag alleen cijfers bevatten";
    public const string PIN_LOCKED_OUT_ERROR = "Te veel mislukte pogingen. Probeer later opnieuw ({REMAINING_TIME} minuten)";
    public const string PIN_USER_SELECT_ERROR = "Selecteer alstublieft een gebruiker";

    // Success Messages
    public const string PIN_SETUP_COMPLETE = "PIN succesvol ingesteld! U bent nu aangemeld";
    public const string PIN_LOGIN_SUCCESS = "Inloggen geslaagd!";

    /// <summary>
    /// Valideer of een PIN voldoet aan de vereisten
    /// </summary>
    public static bool IsValidPin(string? pin)
    {
        if (string.IsNullOrEmpty(pin))
            return false;

        if (pin.Length != PIN_LENGTH)
            return false;

        return pin.All(char.IsDigit);
    }
}

/// <summary>
/// Applicatie routes constanten
/// </summary>
public static class AppRoutes
{
    public const string Root = "/";
    public const string RoleSelection = "/role";
    public const string Dashboard = "/dashboard";
    public const string WorksiteDetail = "/worksite";
    public const string ItemRegistration = "/worksite/{worksiteId}/items/{itemId}";
    public const string Signature = "/worksite/{id}/signature";
    public const string Report = "/worksite/{id}/report";

    /// <summary>
    /// Get Worksite detail route
    /// </summary>
    public static string GetWorksiteDetail(string worksiteId) => $"/worksite/{worksiteId}";

    /// <summary>
    /// Get Item registration route
    /// </summary>
    public static string GetItemRegistration(string worksiteId, string itemId) =>
        $"/worksite/{worksiteId}/items/{itemId}";

    /// <summary>
    /// Get Signature route
    /// </summary>
    public static string GetSignature(string worksiteId) => $"/worksite/{worksiteId}/signature";

    /// <summary>
    /// Get Report route
    /// </summary>
    public static string GetReport(string worksiteId) => $"/worksite/{worksiteId}/report";
}

/// <summary>
/// Notificatie duraties (milliseconden)
/// </summary>
public static class NotificationDurations
{
    public const int INFO = 3000;
    public const int SUCCESS = 3000;
    public const int WARNING = 4000;
    public const int ERROR = 5000;
    public const int PERSISTENT = -1; // Don't auto-hide
}

/// <summary>
/// API configuratie
/// Note: BASE_URL is configured via appsettings.json (see ODataService and AuthService)
/// </summary>
public static class ApiConfig
{
    public const int REQUEST_TIMEOUT_SECONDS = 30;
    public const int MAX_RETRIES = 3;
    public const int RETRY_DELAY_MS = 1000;
}

/// <summary>
/// UI limitaties
/// </summary>
public static class UiLimits
{
    public const int MAX_NOTIFICATION_MESSAGE_LENGTH = 255;
    public const int MAX_NOTE_LENGTH = 1000;
    public const int MAX_USERNAME_LENGTH = 100;
    public const int MAX_WORKSITE_ADDRESS_LENGTH = 200;
}

