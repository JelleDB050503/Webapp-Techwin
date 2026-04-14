using JoRPA.Blazor.Services;

namespace JoRPA.Blazor.Tests.Services;

/// <summary>
/// Unittests voor NotificationService
/// Test levenscyclus van meldingen, typen en event-afhandeling
/// </summary>
public class NotificationServiceTests
{
    private readonly NotificationService _service;

    public NotificationServiceTests()
    {
        _service = new NotificationService();
    }

    [Fact]
    public void ShowSuccess_CreatesSuccessNotification()
    {
        // Handelen
        _service.ShowSuccess("Succesmelding");

        // Controleren
        var notifications = _service.GetNotifications();
        Assert.Single(notifications);
        Assert.Equal(NotificationType.Success, notifications[0].Type);
        Assert.Equal("Succesmelding", notifications[0].Message);
    }

    [Fact]
    public void ShowError_CreatesErrorNotification()
    {
        // Act
        _service.ShowError("Error message");

        // Assert
        var notifications = _service.GetNotifications();
        Assert.Single(notifications);
        Assert.Equal(NotificationType.Error, notifications[0].Type);
        Assert.Equal("Error message", notifications[0].Message);
    }

    [Fact]
    public void ShowWarning_CreatesWarningNotification()
    {
        // Act
        _service.ShowWarning("Warning message");

        // Assert
        var notifications = _service.GetNotifications();
        Assert.Single(notifications);
        Assert.Equal(NotificationType.Warning, notifications[0].Type);
        Assert.Equal("Warning message", notifications[0].Message);
    }

    [Fact]
    public void ShowInfo_CreatesInfoNotification()
    {
        // Act
        _service.ShowInfo("Info message");

        // Assert
        var notifications = _service.GetNotifications();
        Assert.Single(notifications);
        Assert.Equal(NotificationType.Info, notifications[0].Type);
        Assert.Equal("Info message", notifications[0].Message);
    }

    [Fact]
    public void ShowSuccess_WithCustomDuration_UsesDuration()
    {
        // Act
        _service.ShowSuccess("Message", 7000);

        // Assert
        var notification = _service.GetNotifications()[0];
        Assert.Equal(7000, notification.DurationMs);
    }

    [Fact]
    public void ShowError_WithDefaultDuration_Uses5Seconds()
    {
        // Act
        _service.ShowError("Message");

        // Assert
        var notification = _service.GetNotifications()[0];
        Assert.Equal(NotificationDurations.Error, notification.DurationMs);
    }

    [Fact]
    public void GetNotifications_ReturnsAllNotifications()
    {
        // Act
        _service.ShowSuccess("Message 1");
        _service.ShowError("Message 2");
        _service.ShowWarning("Message 3");

        // Assert
        var notifications = _service.GetNotifications();
        Assert.Equal(3, notifications.Count);
    }

    [Fact]
    public void RemoveNotification_RemovesSpecificNotification()
    {
        // Arrange
        _service.ShowSuccess("Message 1");
        _service.ShowError("Message 2");
        var notificationId = _service.GetNotifications()[0].Id;

        // Act
        _service.RemoveNotification(notificationId);

        // Assert
        var notifications = _service.GetNotifications();
        Assert.Single(notifications);
        Assert.True(!notifications.Any(n => n.Id == notificationId));
    }

    [Fact]
    public void RemoveNotification_WithInvalidId_DoesNotThrow()
    {
        // Act & Assert (should not throw)
        _service.RemoveNotification("invalid-id");
        Assert.Empty(_service.GetNotifications());
    }

    [Fact]
    public void Notification_HasUniqueId()
    {
        // Act
        _service.ShowSuccess("Message 1");
        _service.ShowSuccess("Message 2");
        _service.ShowSuccess("Message 3");

        // Assert
        var notifications = _service.GetNotifications();
        var ids = notifications.Select(n => n.Id).Distinct();
        Assert.Equal(3, ids.Count());
    }

    [Fact]
    public void OnNotificationAdded_EventIsRaised()
    {
        // Arrange
        var eventRaised = false;
        _service.OnNotificationAdded += () => eventRaised = true;

        // Act
        _service.ShowSuccess("Message");

        // Assert
        Assert.True(eventRaised);
    }

    [Fact]
    public void OnNotificationAdded_RaisedOnEachAddition()
    {
        // Arrange
        var eventCount = 0;
        _service.OnNotificationAdded += () => eventCount++;

        // Act
        _service.ShowSuccess("Message 1");
        _service.ShowError("Message 2");
        _service.ShowWarning("Message 3");

        // Assert
        Assert.Equal(3, eventCount);
    }

    [Fact]
    public void OnNotificationAdded_RaisedWhenRemovingNotification()
    {
        // Arrange
        _service.ShowSuccess("Message");
        var notificationId = _service.GetNotifications()[0].Id;

        var eventRaised = false;
        _service.OnNotificationAdded += () => eventRaised = true;

        // Act
        _service.RemoveNotification(notificationId);

        // Assert
        Assert.True(eventRaised);
    }

    [Fact]
    public void ShowSuccess_WithEmptyMessage_StillCreates()
    {
        // Act
        _service.ShowSuccess("");

        // Assert
        var notifications = _service.GetNotifications();
        Assert.Single(notifications);
        Assert.Equal("", notifications[0].Message);
    }

    [Theory]
    [InlineData(100)]
    [InlineData(1000)]
    [InlineData(10000)]
    public void ShowNotification_WithVariousDurations_StoresCorrectly(int duration)
    {
        // Act
        _service.ShowInfo("Message", duration);

        // Assert
        var notification = _service.GetNotifications()[0];
        Assert.Equal(duration, notification.DurationMs);
    }
}


