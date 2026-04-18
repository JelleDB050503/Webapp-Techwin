using Bunit;
using JoRPA.Blazor.Components;
using JoRPA.Blazor.Services;
using Xunit;

namespace JoRPA.Blazor.Tests.UI;

/// <summary>
/// UI tests for the NotificationContainer component
/// Tests notification display, removal, and event handling
/// </summary>
public class NotificationContainerTests : TestContext
{
    [Fact]
    public void NotificationContainer_Renders_Empty_By_Default()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);

        // Act
        var cut = RenderComponent<NotificationContainer>();

        // Assert
        var notifications = cut.FindAll(".notification");
        Assert.Empty(notifications);
    }

    [Fact]
    public void NotificationContainer_Displays_Success_Notification()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();

        // Act
        notificationService.ShowSuccess("Test success message", 5000);

        // Assert - wait for render
        cut.WaitForAssertion(() =>
        {
            var notifications = cut.FindAll(".notification");
            Assert.Single(notifications);
            Assert.Contains("notification--success", notifications[0].ClassName);
            Assert.Contains("Test success message", cut.Markup);
        });
    }

    [Fact]
    public void NotificationContainer_Displays_Error_Notification()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();

        // Act
        notificationService.ShowError("Test error message", 5000);

        // Assert - wait for render
        cut.WaitForAssertion(() =>
        {
            var notifications = cut.FindAll(".notification");
            Assert.Single(notifications);
            Assert.Contains("notification--error", notifications[0].ClassName);
            Assert.Contains("Test error message", cut.Markup);
        });
    }

    [Fact]
    public void NotificationContainer_Displays_Warning_Notification()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();

        // Act
        notificationService.ShowWarning("Test warning message", 5000);

        // Assert - wait for render
        cut.WaitForAssertion(() =>
        {
            var notifications = cut.FindAll(".notification");
            Assert.Single(notifications);
            Assert.Contains("notification--warning", notifications[0].ClassName);
            Assert.Contains("Test warning message", cut.Markup);
        });
    }

    [Fact]
    public void NotificationContainer_Displays_Info_Notification()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();

        // Act
        notificationService.ShowInfo("Test info message", 5000);

        // Assert - wait for render
        cut.WaitForAssertion(() =>
        {
            var notifications = cut.FindAll(".notification");
            Assert.Single(notifications);
            Assert.Contains("notification--info", notifications[0].ClassName);
            Assert.Contains("Test info message", cut.Markup);
        });
    }

    [Fact]
    public void NotificationContainer_Displays_Multiple_Notifications()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();

        // Act
        notificationService.ShowSuccess("First message", 5000);
        notificationService.ShowError("Second message", 5000);
        notificationService.ShowWarning("Third message", 5000);

        // Assert - wait for render
        cut.WaitForAssertion(() =>
        {
            var notifications = cut.FindAll(".notification");
            Assert.Equal(3, notifications.Count);
            Assert.Contains("First message", cut.Markup);
            Assert.Contains("Second message", cut.Markup);
            Assert.Contains("Third message", cut.Markup);
        });
    }

    [Fact]
    public void NotificationContainer_Closes_Notification_When_Close_Button_Clicked()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();
        notificationService.ShowSuccess("Test message", 5000);

        // Wait for render
        cut.WaitForAssertion(() =>
        {
            var buttons = cut.FindAll(".notification-close");
            Assert.NotEmpty(buttons);
        });

        // Act
        var closeButton = cut.Find(".notification-close");
        closeButton.Click();

        // Assert - wait for removal
        cut.WaitForAssertion(() =>
        {
            var notifications = cut.FindAll(".notification");
            Assert.Empty(notifications);
        });
    }

    [Fact]
    public void NotificationContainer_Displays_Correct_Icons()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();

        // Act
        notificationService.ShowSuccess("Success", 5000);
        notificationService.ShowError("Error", 5000);
        notificationService.ShowWarning("Warning", 5000);
        notificationService.ShowInfo("Info", 5000);

        // Assert - wait for all notifications to render
        cut.WaitForAssertion(() =>
        {
            var icons = cut.FindAll(".notification-icon");
            Assert.Equal(4, icons.Count);
            Assert.Contains("✓", icons[0].TextContent); // Success
            Assert.Contains("✕", icons[1].TextContent); // Error
            Assert.Contains("⚠", icons[2].TextContent); // Warning
            Assert.Contains("ℹ", icons[3].TextContent); // Info
        });
    }

    [Fact]
    public void NotificationContainer_Notification_Has_Role_Alert()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();

        // Act
        notificationService.ShowSuccess("Test message", 5000);

        // Assert - wait for render
        cut.WaitForAssertion(() =>
        {
            var notification = cut.Find(".notification");
            Assert.Equal("alert", notification.GetAttribute("role"));
        });
    }

    [Fact]
    public void NotificationContainer_Removes_Notification_After_Duration()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();

        // Act
        notificationService.ShowSuccess("Test message", 100); // 100ms duration

        // Wait for notification to auto-dismiss
        System.Threading.Thread.Sleep(200);

        // Assert
        var notifications = cut.FindAll(".notification");
        Assert.Empty(notifications);
    }

    [Fact]
    public void NotificationContainer_Notification_Message_Content()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();
        var testMessage = "This is a detailed test message";

        // Act
        notificationService.ShowSuccess(testMessage, 5000);

        // Assert
        cut.WaitForAssertion(() =>
        {
            var messageSpan = cut.Find(".notification-message");
            Assert.Equal(testMessage, messageSpan.TextContent);
        });
    }
}



