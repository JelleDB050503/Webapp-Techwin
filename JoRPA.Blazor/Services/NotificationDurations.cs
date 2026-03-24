namespace JoRPA.Blazor.Services;

/// <summary>
/// Centralized notification duration constants (in milliseconds).
/// Allows consistent notification timing across the application and easy adjustments.
/// </summary>
public static class NotificationDurations
{
    /// <summary>Duration for success notifications (3 seconds)</summary>
    public const int Success = 3000;

    /// <summary>Duration for error notifications (5 seconds - longer to allow reading)</summary>
    public const int Error = 5000;

    /// <summary>Duration for warning notifications (4 seconds)</summary>
    public const int Warning = 4000;

    /// <summary>Duration for info notifications (3 seconds)</summary>
    public const int Info = 3000;
}
