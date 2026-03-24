namespace JoRPA.Blazor.Services;

/// <summary>
/// Service voor het beheren van toast-meldingen in de hele applicatie
/// Ondersteunt succes-, fout-, waarschuwings- en infomeldingstypes met configureerbare duur
/// </summary>
public sealed class NotificationService
{
    private readonly List<Notification> _notifications = [];
    public event Action? OnNotificationAdded;

    /// <summary>
    /// Geeft een succesmelding weer
    /// </summary>
    /// <param name="message">Het weer te geven bericht</param>
    /// <param name="durationMs">Hoe lang de melding moet worden weergegeven in milliseconden (standaard: 3000)</param>
    public void ShowSuccess(string message, int durationMs = -1)
    {
        // durationMs = -1 betekent: use the default from NotificationDurations
        ShowNotification(message, NotificationType.Success, durationMs == -1 ? NotificationDurations.Success : durationMs);
    }

    /// <summary>
    /// Geeft een foutmelding weer
    /// </summary>
    /// <param name="message">Het foutbericht dat moet worden weergegeven</param>
    /// <param name="durationMs">Hoe lang de melding moet worden weergegeven in milliseconden (standaard: 5000)</param>
    public void ShowError(string message, int durationMs = -1)
    {
        // Fouten worden langer weergegeven (5 seconden) om gebruiker de kans te geven te lezen
        ShowNotification(message, NotificationType.Error, durationMs == -1 ? NotificationDurations.Error : durationMs);
    }

    /// <summary>
    /// Geeft een infobericht weer
    /// </summary>
    /// <param name="message">Het informatiebericht dat moet worden weergegeven</param>
    /// <param name="durationMs">Hoe lang de melding moet worden weergegeven in milliseconden (standaard: 3000)</param>
    public void ShowInfo(string message, int durationMs = -1)
    {
        ShowNotification(message, NotificationType.Info, durationMs == -1 ? NotificationDurations.Info : durationMs);
    }

    /// <summary>
    /// Geeft een waarschuwingsmelding weer
    /// </summary>
    /// <param name="message">Het waarschuwingsbericht dat moet worden weergegeven</param>
    /// <param name="durationMs">Hoe lang de melding moet worden weergegeven in milliseconden (standaard: 4000)</param>
    public void ShowWarning(string message, int durationMs = -1)
    {
        ShowNotification(message, NotificationType.Warning, durationMs == -1 ? NotificationDurations.Warning : durationMs);
    }

    /// <summary>
    /// Private helper method om duplication in Show* methods te voorkomen
    /// </summary>
    private void ShowNotification(string message, NotificationType type, int durationMs)
    {
        AddNotification(new Notification
        {
            Id = Guid.NewGuid().ToString(),
            Message = message,
            Type = type,
            DurationMs = durationMs
        });
    }

    private void AddNotification(Notification notification)
    {
        // Voeg melding toe aan de lijst
        _notifications.Add(notification);
        // Waarschuw alle luisteraars (UI-componenten) dat er een nieuwe melding is
        OnNotificationAdded?.Invoke();
    }

    /// <summary>
    /// Haalt alle huidge meldingen op
    /// </summary>
    public List<Notification> GetNotifications() => _notifications;

    /// <summary>
    /// Verwijdert een melding op ID
    /// </summary>
    public void RemoveNotification(string id)
    {
        _notifications.RemoveAll(n => n.Id == id);
        OnNotificationAdded?.Invoke();
    }
}

/// <summary>
/// Vertegenwoordigt een enkel toastmeldingsbericht
/// </summary>
public sealed class Notification
{
    public required string Id { get; init; }
    public required string Message { get; init; }
    public required NotificationType Type { get; init; }
    public required int DurationMs { get; init; }
}

/// <summary>
/// Enumeration of notification types with different visual styles
/// </summary>
public enum NotificationType
{
    Success,
    Error,
    Warning,
    Info
}
