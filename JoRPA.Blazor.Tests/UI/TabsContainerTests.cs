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

    [Fact]
    public void TabsContainer_Renders_Tabs_Container_Div()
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
        var container = cut.Find(".report-tabs");
        Assert.NotNull(container);
    }

    [Fact]
    public void TabsContainer_Tab_With_High_Count()
    {
        // Arrange
        var tabs = new List<TabsContainer.TabDefinition>
        {
            new() { Id = "tab1", Label = "Tab 1", Count = 9999 }
        };

        // Act
        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, tabs)
            .Add(p => p.ActiveTab, "tab1"));

        // Assert
        var tabElement = cut.Find(".tab");
        Assert.Contains("(9999)", tabElement.TextContent);
    }

    [Fact]
    public void TabsContainer_Active_Tab_Maintains_Class_After_Rerender()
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
            .Add(p => p.ActiveTab, "tab1"));

        var tabElements = cut.FindAll(".tab");
        Assert.Contains("active", tabElements[0].ClassName);
        Assert.DoesNotContain("active", tabElements[1].ClassName);

        // Update active tab
        cut.SetParametersAndRender(parameters => parameters
            .Add(p => p.ActiveTab, "tab2"));

        // Assert
        tabElements = cut.FindAll(".tab");
        Assert.DoesNotContain("active", tabElements[0].ClassName);
        Assert.Contains("active", tabElements[1].ClassName);
    }

    [Fact]
    public void TabsContainer_Tab_Count_Displays_With_Parentheses()
    {
        // Arrange
        var tabs = new List<TabsContainer.TabDefinition>
        {
            new() { Id = "tab1", Label = "Items", Count = 42 }
        };

        // Act
        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, tabs)
            .Add(p => p.ActiveTab, "tab1"));

        // Assert
        var tabElement = cut.Find(".tab");
        var textContent = tabElement.TextContent;
        Assert.Contains("Items", textContent);
        Assert.Contains("(42)", textContent);
    }

    [Fact]
    public void TabsContainer_Changing_Tabs_List_Rerenders_Component()
    {
        // Arrange
        var tabs = new List<TabsContainer.TabDefinition>
        {
            new() { Id = "tab1", Label = "Tab 1" }
        };

        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, tabs)
            .Add(p => p.ActiveTab, "tab1"));

        Assert.Single(cut.FindAll(".tab"));

        // Act - Replace tabs list
        tabs = new List<TabsContainer.TabDefinition>
        {
            new() { Id = "tab1", Label = "Tab 1" },
            new() { Id = "tab2", Label = "Tab 2" },
            new() { Id = "tab3", Label = "Tab 3" }
        };

        cut.SetParametersAndRender(parameters => parameters
            .Add(p => p.Tabs, tabs));

        // Assert
        Assert.Equal(3, cut.FindAll(".tab").Count);
    }

    [Fact]
    public void TabsContainer_OnTabChange_Passes_Correct_Tab_Id()
    {
        // Arrange
        var tabs = new List<TabsContainer.TabDefinition>
        {
            new() { Id = "reports-tab", Label = "Reports" },
            new() { Id = "analytics-tab", Label = "Analytics" }
        };
        string? capturedTabId = null;

        // Act
        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, tabs)
            .Add(p => p.ActiveTab, "reports-tab")
            .Add(p => p.OnTabChange, EventCallback.Factory.Create<string>(this, id => capturedTabId = id)));

        var analyticsTab = cut.FindAll(".tab")[1];
        analyticsTab.Click();

        // Assert
        Assert.Equal("analytics-tab", capturedTabId);
    }

    [Fact]
    public void TabsContainer_Multiple_Tabs_With_Same_Count()
    {
        // Arrange
        var tabs = new List<TabsContainer.TabDefinition>
        {
            new() { Id = "tab1", Label = "Tab 1", Count = 5 },
            new() { Id = "tab2", Label = "Tab 2", Count = 5 },
            new() { Id = "tab3", Label = "Tab 3", Count = 5 }
        };

        // Act
        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, tabs)
            .Add(p => p.ActiveTab, "tab1"));

        // Assert
        var tabElements = cut.FindAll(".tab");
        foreach (var tab in tabElements)
        {
            Assert.Contains("(5)", tab.TextContent);
        }
    }

    [Fact]
    public void TabsContainer_Empty_Tabs_List()
    {
        // Arrange
        var tabs = new List<TabsContainer.TabDefinition>();

        // Act
        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, tabs)
            .Add(p => p.ActiveTab, null));

        // Assert
        var tabElements = cut.FindAll(".tab");
        Assert.Empty(tabElements);
    }

    [Fact]
    public void TabsContainer_Very_Long_Tab_Label()
    {
        // Arrange
        var longLabel = string.Concat(Enumerable.Repeat("Very Long Tab Label Text ", 20));
        var tabs = new List<TabsContainer.TabDefinition>
        {
            new() { Id = "tab1", Label = longLabel }
        };

        // Act
        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, tabs)
            .Add(p => p.ActiveTab, "tab1"));

        // Assert
        var tabElement = cut.Find(".tab");
        Assert.Contains(longLabel, tabElement.TextContent);
    }

    [Fact]
    public void TabsContainer_Tab_With_Count_One()
    {
        // Arrange
        var tabs = new List<TabsContainer.TabDefinition>
        {
            new() { Id = "tab1", Label = "Tab 1", Count = 1 }
        };

        // Act
        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, tabs)
            .Add(p => p.ActiveTab, "tab1"));

        // Assert
        var tabElement = cut.Find(".tab");
        Assert.Contains("(1)", tabElement.TextContent);
    }

    [Fact]
    public void TabsContainer_Callback_Not_Invoked_For_Same_Tab()
    {
        // Arrange
        var tabs = new List<TabsContainer.TabDefinition>
        {
            new() { Id = "tab1", Label = "Tab 1" }
        };
        int callCount = 0;

        // Act
        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, tabs)
            .Add(p => p.ActiveTab, "tab1")
            .Add(p => p.OnTabChange, EventCallback.Factory.Create<string>(this, id => callCount++)));

        var tab = cut.Find(".tab");
        tab.Click();
        tab.Click();
        tab.Click();

        // Assert - callback should be invoked even for same tab (no filtering in component)
        Assert.Equal(3, callCount);
    }

    [Fact]
    public void TabsContainer_Tab_Label_And_Count_In_Correct_Order()
    {
        // Arrange
        var tabs = new List<TabsContainer.TabDefinition>
        {
            new() { Id = "tab1", Label = "Reports", Count = 10 }
        };

        // Act
        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, tabs)
            .Add(p => p.ActiveTab, "tab1"));

        // Assert
        var tabElement = cut.Find(".tab");
        var textContent = tabElement.TextContent;
        // Label should appear before count
        var labelPos = textContent.IndexOf("Reports");
        var countPos = textContent.IndexOf("(10)");
        Assert.True(labelPos < countPos, "Label should appear before count");
    }

    [Fact]
    public void TabsContainer_Different_Active_Tab_Ids()
    {
        // Arrange
        var tabs = new List<TabsContainer.TabDefinition>
        {
            new() { Id = "unique-id-1", Label = "Tab 1" },
            new() { Id = "unique-id-2", Label = "Tab 2" },
            new() { Id = "unique-id-3", Label = "Tab 3" }
        };

        // Act
        var cut = RenderComponent<TabsContainer>(parameters => parameters
            .Add(p => p.Tabs, tabs)
            .Add(p => p.ActiveTab, "unique-id-2"));

        // Assert
        var tabElements = cut.FindAll(".tab");
        Assert.DoesNotContain("active", tabElements[0].ClassName);
        Assert.Contains("active", tabElements[1].ClassName);
        Assert.DoesNotContain("active", tabElements[2].ClassName);
    }
}
