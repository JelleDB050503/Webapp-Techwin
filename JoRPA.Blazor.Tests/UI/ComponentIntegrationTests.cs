using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
namespace JoRPA.Blazor.Tests.UI;

/// <summary>
/// Integration tests for Blazor UI components
/// Tests component interactions and workflows
/// </summary>
public class ComponentIntegrationTests : TestContext
{
    [Fact]
    public void NotificationContainer_And_Service_Integrate_Correctly()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);

        // Act
        var cut = RenderComponent<NotificationContainer>();

        // Show multiple notifications
        notificationService.ShowSuccess("Success 1", 5000);
        notificationService.ShowError("Error 1", 5000);
        notificationService.ShowWarning("Warning 1", 5000);

        // Assert - wait for notifications to render
        cut.WaitForAssertion(() =>
        {
            var notifications = cut.FindAll(".notification");
            Assert.Equal(3, notifications.Count);

            // Verify types
            Assert.Contains("notification--success", notifications[0].ClassName);
            Assert.Contains("notification--error", notifications[1].ClassName);
            Assert.Contains("notification--warning", notifications[2].ClassName);
        });
    }

    [Fact]
    public void NotificationContainer_Removes_Notifications_In_Order()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();

        notificationService.ShowSuccess("First", 5000);
        notificationService.ShowError("Second", 5000);

        // Wait for notifications to render
        cut.WaitForAssertion(() =>
        {
            var buttons = cut.FindAll(".notification-close");
            Assert.Equal(2, buttons.Count);
        });

        // Act - Remove first notification
        var closeButtons = cut.FindAll(".notification-close");
        closeButtons[0].Click();

        // Assert - wait for removal
        cut.WaitForAssertion(() =>
        {
            var notifications = cut.FindAll(".notification");
            Assert.Single(notifications);
            Assert.Contains("notification--error", notifications[0].ClassName);
        });
    }

    [Fact]
    public void TabsContainer_Maintains_Active_State_Across_Clicks()
    {
        // Arrange
        var tabs = new List<TabsContainer.TabDefinition>
        {
            new() { Id = "tab1", Label = "Tab 1", Count = 5 },
            new() { Id = "tab2", Label = "Tab 2", Count = 3 },
            new() { Id = "tab3", Label = "Tab 3", Count = 0 }
        };

        string? currentTab = "tab1";
        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, tabs)
            .Add(p => p.ActiveTab, currentTab)
            .Add(p => p.OnTabChange, EventCallback.Factory.Create<string>(this, id => currentTab = id)));

        // Act - Click tab 2
        var tabButtons = cut.FindAll(".tab");
        tabButtons[1].Click();

        // Assert
        Assert.Equal("tab2", currentTab);
    }

    [Fact]
    public void Multiple_NotificationContainers_Share_Service()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);

        var cut1 = RenderComponent<NotificationContainer>();
        var cut2 = RenderComponent<NotificationContainer>();

        // Act
        notificationService.ShowSuccess("Shared message", 5000);

        // Assert - Both containers should show the notification
        cut1.WaitForAssertion(() =>
        {
            var notifications1 = cut1.FindAll(".notification");
            var notifications2 = cut2.FindAll(".notification");
            Assert.Single(notifications1);
            Assert.Single(notifications2);
            Assert.Contains("Shared message", cut1.Markup);
            Assert.Contains("Shared message", cut2.Markup);
        });
    }

    [Fact]
    public void TabsContainer_With_Large_Count()
    {
        // Arrange
        var tabs = new List<TabsContainer.TabDefinition>
        {
            new() { Id = "tab1", Label = "Tab 1", Count = 999 },
            new() { Id = "tab2", Label = "Tab 2", Count = 10000 }
        };

        // Act
        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, tabs)
            .Add(p => p.ActiveTab, "tab1"));

        // Assert
        var tabElements = cut.FindAll(".tab");
        Assert.Contains("(999)", tabElements[0].TextContent);
        Assert.Contains("(10000)", tabElements[1].TextContent);
    }

    [Fact]
    public void NotificationContainer_Respects_Different_Durations()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();

        // Act
        notificationService.ShowSuccess("Quick", 100);
        notificationService.ShowError("Slow", 5000);

        // Assert initial state - wait for render
        cut.WaitForAssertion(() =>
        {
            var notifications = cut.FindAll(".notification");
            Assert.Equal(2, notifications.Count);
        });

        // Wait for quick notification to disappear
        System.Threading.Thread.Sleep(200);

        // Assert after short delay
        cut.WaitForAssertion(() =>
        {
            var notifications = cut.FindAll(".notification");
            Assert.Single(notifications); // Only slow notification remains
        });
    }

    [Fact]
    public void NotificationContainer_All_Types_Show_Correctly()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();

        // Act - Show all notification types
        notificationService.ShowSuccess("Success notification", 5000);
        notificationService.ShowError("Error notification", 5000);
        notificationService.ShowWarning("Warning notification", 5000);
        notificationService.ShowInfo("Info notification", 5000);

        // Assert - wait for all to render
        cut.WaitForAssertion(() =>
        {
            var notifications = cut.FindAll(".notification");
            Assert.Equal(4, notifications.Count);

            var successIcon = cut.FindAll(".notification-icon")[0].TextContent;
            var errorIcon = cut.FindAll(".notification-icon")[1].TextContent;
            var warningIcon = cut.FindAll(".notification-icon")[2].TextContent;
            var infoIcon = cut.FindAll(".notification-icon")[3].TextContent;

            Assert.Equal("✓", successIcon);
            Assert.Equal("✕", errorIcon);
            Assert.Equal("⚠", warningIcon);
            Assert.Equal("ℹ", infoIcon);
        });
    }

    [Fact]
    public void TabsContainer_Tab_Count_Updates_Correctly()
    {
        // Arrange
        var initialTabs = new List<TabsContainer.TabDefinition>
        {
            new() { Id = "tab1", Label = "Tab 1", Count = 5 }
        };

        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, initialTabs)
            .Add(p => p.ActiveTab, "tab1"));

        // Act - Update tabs with new counts
        var updatedTabs = new List<TabsContainer.TabDefinition>
        {
            new() { Id = "tab1", Label = "Tab 1", Count = 10 }
        };

        cut.SetParametersAndRender(parameters => parameters
            .Add(p => p.Tabs, updatedTabs)
            .Add(p => p.ActiveTab, "tab1"));

        // Assert
        var tabElement = cut.Find(".tab");
        Assert.Contains("(10)", tabElement.TextContent);
    }

    [Fact]
    public void NotificationContainer_Close_Button_Accessibility()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();

        notificationService.ShowSuccess("Test message", 5000);

        // Act & Assert
        cut.WaitForAssertion(() =>
        {
            var closeButton = cut.Find(".notification-close");
            Assert.NotNull(closeButton);
            // Verify button can be clicked
            closeButton.Click();
        });

        // Assert - Verify notification is removed
        cut.WaitForAssertion(() =>
        {
            var notifications = cut.FindAll(".notification");
            Assert.Empty(notifications);
        });
    }

    [Fact]
    public void TabsContainer_Multiple_Tabs_Click_Sequence()
    {
        // Arrange
        var tabs = new List<TabsContainer.TabDefinition>
        {
            new() { Id = "tab1", Label = "Tab 1" },
            new() { Id = "tab2", Label = "Tab 2" },
            new() { Id = "tab3", Label = "Tab 3" }
        };

        var clickSequence = new List<string>();

        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, tabs)
            .Add(p => p.ActiveTab, "tab1")
            .Add(p => p.OnTabChange, EventCallback.Factory.Create<string>(this,
                id => clickSequence.Add(id))));

        // Act - Click tabs in sequence using InvokeAsync to avoid stale references
        cut.InvokeAsync(async () =>
        {
            var tabElements = cut.FindAll(".tab");
            await tabElements[1].ClickAsync(new MouseEventArgs());
        });

        cut.InvokeAsync(async () =>
        {
            var tabElements = cut.FindAll(".tab");
            await tabElements[2].ClickAsync(new MouseEventArgs());
        });

        cut.InvokeAsync(async () =>
        {
            var tabElements = cut.FindAll(".tab");
            await tabElements[0].ClickAsync(new MouseEventArgs());
        });

        // Assert - give EventCallbacks time to execute
        cut.WaitForAssertion(() => Assert.Equal(new[] { "tab2", "tab3", "tab1" }, clickSequence));
    }

    [Fact]
    public void SignaturePad_And_CameraCapture_Can_Coexist()
    {
        // Arrange
        var notificationService = new NotificationService();
        var localizationService = new LocalizationService();
        Services.AddScoped(_ => notificationService);
        Services.AddScoped(_ => localizationService);
        Services.AddScoped(_ => new ErrorService(notificationService, localizationService));

        // Act
        var cutSignature = RenderComponent<SignaturePad>();
        var cutCamera = RenderComponent<CameraCapture>();

        // Assert - Both components should render without errors
        Assert.NotNull(cutSignature);
        Assert.NotNull(cutCamera);

        var canvas = cutSignature.Find("canvas");
        var cameraContainer = cutCamera.Find(".camera-container");

        Assert.NotNull(canvas);
        Assert.NotNull(cameraContainer);
    }

    [Fact]
    public void NotificationContainer_Clear_All_Notifications()
    {
        // Arrange
        var notificationService = new NotificationService();
        Services.AddScoped(_ => notificationService);
        var cut = RenderComponent<NotificationContainer>();

        // Add multiple notifications
        notificationService.ShowSuccess("Message 1", 5000);
        notificationService.ShowError("Message 2", 5000);
        notificationService.ShowWarning("Message 3", 5000);

        // Act - Close all notifications using InvokeAsync for each click
        cut.WaitForAssertion(() =>
        {
            var closeButtons = cut.FindAll(".notification-close");
            Assert.Equal(3, closeButtons.Count);
        });

        // Click buttons one by one with fresh find
        for (int i = 0; i < 3; i++)
        {
            cut.InvokeAsync(async () =>
            {
                var closeButtons = cut.FindAll(".notification-close");
                if (closeButtons.Count > 0)
                {
                    await closeButtons[0].ClickAsync(new MouseEventArgs());
                }
            });
        }

        // Assert
        cut.WaitForAssertion(() =>
        {
            var notifications = cut.FindAll(".notification");
            Assert.Empty(notifications);
        });
    }

    [Fact]
    public void TabsContainer_Empty_Tabs_List()
    {
        // Arrange
        var emptyTabs = new List<TabsContainer.TabDefinition>();

        // Act
        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, emptyTabs)
            .Add(p => p.ActiveTab, null));

        // Assert
        var tabElements = cut.FindAll(".tab");
        Assert.Empty(tabElements);
    }
}











