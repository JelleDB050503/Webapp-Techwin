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

    [Fact]
    public void NotificationContainer_Closes_Multiple_Notifications_Individually()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();

        notificationService.ShowSuccess("First message", 5000);
        notificationService.ShowError("Second message", 5000);
        notificationService.ShowWarning("Third message", 5000);

        // Wait for all notifications to render
        cut.WaitForAssertion(() =>
        {
            Assert.Equal(3, cut.FindAll(".notification").Count);
        });

        // Act - Close the middle notification
        var closeButtons = cut.FindAll(".notification-close");
        closeButtons[1].Click();

        // Assert - should have 2 remaining
        cut.WaitForAssertion(() =>
        {
            var notifications = cut.FindAll(".notification");
            Assert.Equal(2, notifications.Count);
        });
    }

    [Fact]
    public void NotificationContainer_Maintains_Notification_Order()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();

        // Act
        notificationService.ShowSuccess("First", 5000);
        notificationService.ShowError("Second", 5000);
        notificationService.ShowWarning("Third", 5000);

        // Assert - notifications should appear in order
        cut.WaitForAssertion(() =>
        {
            var markup = cut.Markup;
            var firstIndex = markup.IndexOf("First");
            var secondIndex = markup.IndexOf("Second");
            var thirdIndex = markup.IndexOf("Third");

            Assert.True(firstIndex < secondIndex && secondIndex < thirdIndex,
                "Notifications are not in the expected order");
        });
    }

    [Fact]
    public void NotificationContainer_Each_Notification_Has_Unique_Content()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();

        // Act
        notificationService.ShowSuccess("Message 1", 5000);
        notificationService.ShowSuccess("Message 2", 5000);

        // Assert
        cut.WaitForAssertion(() =>
        {
            var messages = cut.FindAll(".notification-message");
            Assert.Equal(2, messages.Count);
            Assert.Contains("Message 1", messages[0].TextContent);
            Assert.Contains("Message 2", messages[1].TextContent);
        });
    }

    [Fact]
    public void NotificationContainer_Success_Icon_Is_Checkmark()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();

        // Act
        notificationService.ShowSuccess("Success message", 5000);

        // Assert
        cut.WaitForAssertion(() =>
        {
            var icons = cut.FindAll(".notification-icon");
            Assert.NotEmpty(icons);
            Assert.Equal("✓", icons[0].TextContent.Trim());
        });
    }

    [Fact]
    public void NotificationContainer_Error_Icon_Is_Cross()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();

        // Act
        notificationService.ShowError("Error message", 5000);

        // Assert
        cut.WaitForAssertion(() =>
        {
            var icons = cut.FindAll(".notification-icon");
            Assert.NotEmpty(icons);
            Assert.Equal("✕", icons[0].TextContent.Trim());
        });
    }

    [Fact]
    public void NotificationContainer_Warning_Icon_Is_Warning_Sign()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();

        // Act
        notificationService.ShowWarning("Warning message", 5000);

        // Assert
        cut.WaitForAssertion(() =>
        {
            var icons = cut.FindAll(".notification-icon");
            Assert.NotEmpty(icons);
            Assert.Equal("⚠", icons[0].TextContent.Trim());
        });
    }

    [Fact]
    public void NotificationContainer_Info_Icon_Is_Info_Sign()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();

        // Act
        notificationService.ShowInfo("Info message", 5000);

        // Assert
        cut.WaitForAssertion(() =>
        {
            var icons = cut.FindAll(".notification-icon");
            Assert.NotEmpty(icons);
            Assert.Equal("ℹ", icons[0].TextContent.Trim());
        });
    }

    [Fact]
    public void NotificationContainer_Close_Button_Has_Close_Icon()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();

        // Act
        notificationService.ShowSuccess("Test message", 5000);

        // Assert
        cut.WaitForAssertion(() =>
        {
            var closeButton = cut.Find(".notification-close");
            Assert.Contains("✕", closeButton.TextContent);
        });
    }

    [Fact]
    public void NotificationContainer_Notification_Has_Content_Wrapper()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();

        // Act
        notificationService.ShowSuccess("Test message", 5000);

        // Assert
        cut.WaitForAssertion(() =>
        {
            var content = cut.FindAll(".notification-content");
            Assert.NotEmpty(content);
        });
    }

    [Fact]
    public void NotificationContainer_Clear_All_Notifications_Sequentially()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();

        notificationService.ShowSuccess("First", 5000);
        notificationService.ShowError("Second", 5000);

        cut.WaitForAssertion(() =>
        {
            Assert.Equal(2, cut.FindAll(".notification").Count);
        });

        // Act - Close all notifications
        var closeButtons = cut.FindAll(".notification-close");
        closeButtons[0].Click();

        cut.WaitForAssertion(() =>
        {
            var remaining = cut.FindAll(".notification");
            Assert.Single(remaining);
        });

        closeButtons = cut.FindAll(".notification-close");
        closeButtons[0].Click();

        // Assert
        cut.WaitForAssertion(() =>
        {
            var notifications = cut.FindAll(".notification");
            Assert.Empty(notifications);
        });
    }

    [Fact]
    public void NotificationContainer_Long_Message_Is_Displayed_Completely()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();
        var longMessage = string.Concat(Enumerable.Repeat("Long message text ", 10));

        // Act
        notificationService.ShowSuccess(longMessage, 5000);

        // Assert
        cut.WaitForAssertion(() =>
        {
            var messageSpan = cut.Find(".notification-message");
            Assert.Contains(longMessage, messageSpan.TextContent);
        });
    }

    [Fact]
    public void NotificationContainer_Empty_Message_Still_Renders()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();

        // Act
        notificationService.ShowSuccess("", 5000);

        // Assert
        cut.WaitForAssertion(() =>
        {
            var notifications = cut.FindAll(".notification");
            Assert.NotEmpty(notifications);
        });
    }

    [Fact]
    public void NotificationContainer_Container_Element_Exists()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);

        // Act
        var cut = RenderComponent<NotificationContainer>();

        // Assert
        var container = cut.Find(".notification-container");
        Assert.NotNull(container);
    }

    [Fact]
    public void NotificationContainer_Multiple_Same_Type_Notifications()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();

        // Act
        notificationService.ShowSuccess("Success 1", 5000);
        notificationService.ShowSuccess("Success 2", 5000);
        notificationService.ShowSuccess("Success 3", 5000);

        // Assert
        cut.WaitForAssertion(() =>
        {
            var notifications = cut.FindAll(".notification");
            Assert.Equal(3, notifications.Count);

            var successNotifications = notifications
                .Where(n => n.ClassName.Contains("notification--success"))
                .ToList();
            Assert.Equal(3, successNotifications.Count);
        });
    }

    [Fact]
    public void NotificationContainer_Notification_Container_Has_Correct_Class()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);

        // Act
        var cut = RenderComponent<NotificationContainer>();

        // Assert
        var container = cut.Find(".notification-container");
        Assert.NotNull(container);
        Assert.Equal("notification-container", container.ClassName);
    }
}
