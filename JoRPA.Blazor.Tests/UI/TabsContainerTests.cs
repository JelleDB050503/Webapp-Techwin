using Microsoft.AspNetCore.Components.Web;
namespace JoRPA.Blazor.Tests.UI;

/// <summary>
/// UI tests for the TabsContainer component
/// Tests tab rendering, selection, and event callbacks
/// </summary>
public class TabsContainerTests : TestContext
{
    [Fact]
    public void TabsContainer_Renders_No_Tabs_When_Null()
    {
        // Arrange & Act
        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, null)
            .Add(p => p.ActiveTab, null));

        // Assert
        var tabs = cut.FindAll(".tab");
        Assert.Empty(tabs);
    }

    [Fact]
    public void TabsContainer_Renders_Single_Tab()
    {
        // Arrange
        var tabs = new List<TabsContainer.TabDefinition>
        {
            new() { Id = "tab1", Label = "Tab 1" }
        };

        // Act
        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, tabs)
            .Add(p => p.ActiveTab, "tab1"));

        // Assert
        var tabElements = cut.FindAll(".tab");
        Assert.Single(tabElements);
        Assert.Contains("Tab 1", tabElements[0].TextContent);
    }

    [Fact]
    public void TabsContainer_Renders_Multiple_Tabs()
    {
        // Arrange
        var tabs = new List<TabsContainer.TabDefinition>
        {
            new() { Id = "tab1", Label = "Tab 1" },
            new() { Id = "tab2", Label = "Tab 2" },
            new() { Id = "tab3", Label = "Tab 3" }
        };

        // Act
        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, tabs)
            .Add(p => p.ActiveTab, "tab1"));

        // Assert
        var tabElements = cut.FindAll(".tab");
        Assert.Equal(3, tabElements.Count);
        Assert.Contains("Tab 1", tabElements[0].TextContent);
        Assert.Contains("Tab 2", tabElements[1].TextContent);
        Assert.Contains("Tab 3", tabElements[2].TextContent);
    }

    [Fact]
    public void TabsContainer_Sets_Active_Tab_Class()
    {
        // Arrange
        var tabs = new List<TabsContainer.TabDefinition>
        {
            new() { Id = "tab1", Label = "Tab 1" },
            new() { Id = "tab2", Label = "Tab 2" }
        };

        // Act
        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, tabs)
            .Add(p => p.ActiveTab, "tab2"));

        // Assert
        var tabElements = cut.FindAll(".tab");
        Assert.DoesNotContain("active", tabElements[0].ClassName);
        Assert.Contains("active", tabElements[1].ClassName);
    }

    [Fact]
    public void TabsContainer_Displays_Tab_Count()
    {
        // Arrange
        var tabs = new List<TabsContainer.TabDefinition>
        {
            new() { Id = "tab1", Label = "Tab 1", Count = 5 },
            new() { Id = "tab2", Label = "Tab 2", Count = 10 }
        };

        // Act
        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, tabs)
            .Add(p => p.ActiveTab, "tab1"));

        // Assert
        var tabElements = cut.FindAll(".tab");
        Assert.Contains("(5)", tabElements[0].TextContent);
        Assert.Contains("(10)", tabElements[1].TextContent);
    }

    [Fact]
    public void TabsContainer_Does_Not_Display_Count_When_Zero()
    {
        // Arrange
        var tabs = new List<TabsContainer.TabDefinition>
        {
            new() { Id = "tab1", Label = "Tab 1", Count = 0 }
        };

        // Act
        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, tabs)
            .Add(p => p.ActiveTab, "tab1"));

        // Assert
        var tabElement = cut.Find(".tab");
        Assert.DoesNotContain("(0)", tabElement.TextContent);
        Assert.Contains("Tab 1", tabElement.TextContent);
    }

    [Fact]
    public void TabsContainer_Does_Not_Display_Count_When_Null()
    {
        // Arrange
        var tabs = new List<TabsContainer.TabDefinition>
        {
            new() { Id = "tab1", Label = "Tab 1", Count = null }
        };

        // Act
        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, tabs)
            .Add(p => p.ActiveTab, "tab1"));

        // Assert
        var tabElement = cut.Find(".tab");
        Assert.Equal("Tab 1", tabElement.TextContent);
    }

    [Fact]
    public void TabsContainer_Invokes_OnTabChange_Callback()
    {
        // Arrange
        var tabs = new List<TabsContainer.TabDefinition>
        {
            new() { Id = "tab1", Label = "Tab 1" },
            new() { Id = "tab2", Label = "Tab 2" }
        };
        string? selectedTabId = null;

        // Act
        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, tabs)
            .Add(p => p.ActiveTab, "tab1")
            .Add(p => p.OnTabChange, EventCallback.Factory.Create<string>(this, id => selectedTabId = id)));

        var tab2 = cut.FindAll(".tab")[1];
        tab2.Click();

        // Assert
        Assert.Equal("tab2", selectedTabId);
    }

    [Fact]
    public void TabsContainer_Tab_Button_Has_Type_Button()
    {
        // Arrange
        var tabs = new List<TabsContainer.TabDefinition>
        {
            new() { Id = "tab1", Label = "Tab 1" }
        };

        // Act
        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, tabs)
            .Add(p => p.ActiveTab, "tab1"));

        // Assert
        var tab = cut.Find(".tab");
        Assert.Equal("button", tab.GetAttribute("type"));
    }

    [Fact]
    public void TabsContainer_Multiple_OnTabChange_Calls()
    {
        // Arrange
        var tabs = new List<TabsContainer.TabDefinition>
        {
            new() { Id = "tab1", Label = "Tab 1" },
            new() { Id = "tab2", Label = "Tab 2" },
            new() { Id = "tab3", Label = "Tab 3" }
        };
        var selectedTabs = new List<string>();

        // Act
        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, tabs)
            .Add(p => p.ActiveTab, "tab1")
            .Add(p => p.OnTabChange, EventCallback.Factory.Create<string>(this, id => selectedTabs.Add(id))));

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

        // Assert - give EventCallbacks time to execute
        cut.WaitForAssertion(() => Assert.Equal(new[] { "tab2", "tab3" }, selectedTabs));
    }

    [Fact]
    public void TabsContainer_Renders_Empty_Label()
    {
        // Arrange
        var tabs = new List<TabsContainer.TabDefinition>
        {
            new() { Id = "tab1", Label = "" }
        };

        // Act
        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, tabs)
            .Add(p => p.ActiveTab, "tab1"));

        // Assert
        var tabElement = cut.Find(".tab");
        // Should still render the button element
        Assert.NotNull(tabElement);
    }

    [Fact]
    public void TabsContainer_Handles_Special_Characters_In_Label()
    {
        // Arrange
        var tabs = new List<TabsContainer.TabDefinition>
        {
            new() { Id = "tab1", Label = "Tab & Special <Chars>" }
        };

        // Act
        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, tabs)
            .Add(p => p.ActiveTab, "tab1"));

        // Assert
        var tabElement = cut.Find(".tab");
        Assert.Contains("Tab & Special <Chars>", tabElement.TextContent);
    }
}





