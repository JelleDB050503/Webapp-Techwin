namespace JoRPA.Blazor.Services;

public sealed class NotificationService
{
    private readonly List<Notification> _notifications = [];
    public event Action? OnNotificationAdded;

    public void ShowSuccess(string message, int durationMs = 3000)
    {
        AddNotification(new Notification
        {
            Id = Guid.NewGuid().ToString(),
            Message = message,
            Type = NotificationType.Success,
            DurationMs = durationMs
        });
    }

    public void ShowError(string message, int durationMs = 5000)
    {
        AddNotification(new Notification
        {
            Id = Guid.NewGuid().ToString(),
            Message = message,
            Type = NotificationType.Error,
            DurationMs = durationMs
        });
    }

    public void ShowInfo(string message, int durationMs = 3000)
    {
        AddNotification(new Notification
        {
            Id = Guid.NewGuid().ToString(),
            Message = message,
            Type = NotificationType.Info,
            DurationMs = durationMs
        });
    }

    public void ShowWarning(string message, int durationMs = 4000)
    {
        AddNotification(new Notification
        {
            Id = Guid.NewGuid().ToString(),
            Message = message,
            Type = NotificationType.Warning,
            DurationMs = durationMs
        });
    }

    private void AddNotification(Notification notification)
    {
        _notifications.Add(notification);
        OnNotificationAdded?.Invoke();
    }

    public List<Notification> GetNotifications() => _notifications;

    public void RemoveNotification(string id)
    {
        _notifications.RemoveAll(n => n.Id == id);
        OnNotificationAdded?.Invoke();
    }
}

public sealed class Notification
{
    public required string Id { get; init; }
    public required string Message { get; init; }
    public required NotificationType Type { get; init; }
    public required int DurationMs { get; init; }
}

public enum NotificationType
{
    Success,
    Error,
    Warning,
    Info
}
