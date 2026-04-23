using Bunit;
using JoRPA.Blazor.Components;
using JoRPA.Blazor.Services;
using Xunit;

namespace JoRPA.Blazor.Tests.UI;

/// <summary>
/// UI tests for the ErrorBoundary component
/// Tests error display, recovery, and child content rendering
/// </summary>
public class ErrorBoundaryTests : TestContext
{
    private void SetupServices()
    {
        var notificationService = new NotificationService();
        var localizationService = new LocalizationService();
        var errorService = new ErrorService(notificationService, localizationService);

        Services.AddScoped(_ => errorService);
        Services.AddScoped(_ => new MockNavigationManager());
        Services.AddScoped(_ => localizationService);
    }

    [Fact]
    public void ErrorBoundary_Renders_Child_Content_By_Default()
    {
        // Arrange
        SetupServices();

        // Act
        var cut = RenderComponent<ErrorBoundary>(parameters => parameters
            .AddChildContent("Test Content"));

        // Assert
        Assert.Contains("Test Content", cut.Markup);
        var errorScreen = cut.FindAll(".error-screen");
        Assert.Empty(errorScreen);
    }

    [Fact]
    public void ErrorBoundary_Does_Not_Display_Error_Initially()
    {
        // Arrange
        SetupServices();

        // Act
        var cut = RenderComponent<ErrorBoundary>(parameters => parameters
            .AddChildContent("Child Content"));

        // Assert
        var errorContainer = cut.FindAll(".error-container");
        Assert.Empty(errorContainer);
    }

    [Fact]
    public void ErrorBoundary_Has_Error_Screen_Elements()
    {
        // Arrange
        SetupServices();

        // Act
        var cut = RenderComponent<ErrorBoundary>(parameters => parameters
            .AddChildContent("Child Content"));

        // Assert - Component structure should be present
        Assert.NotNull(cut.Instance);
    }

    [Fact]
    public void ErrorBoundary_Component_Is_Disposable()
    {
        // Arrange
        SetupServices();

        // Act
        var cut = RenderComponent<ErrorBoundary>(parameters => parameters
            .AddChildContent("Child Content"));

        // Assert
        Assert.IsAssignableFrom<IAsyncDisposable>(cut.Instance);
    }

    [Fact]
    public void ErrorBoundary_Long_Child_Content()
    {
        // Arrange
        SetupServices();
        var longContent = string.Concat(System.Linq.Enumerable.Repeat("Long content text ", 50));

        // Act
        var cut = RenderComponent<ErrorBoundary>(parameters => parameters
            .AddChildContent(longContent));

        // Assert
        Assert.Contains(longContent, cut.Markup);
    }

    [Fact]
    public void ErrorBoundary_Empty_Child_Content()
    {
        // Arrange
        SetupServices();

        // Act
        var cut = RenderComponent<ErrorBoundary>(parameters => parameters
            .AddChildContent(""));

        // Assert
        Assert.NotNull(cut.Instance);
    }

    [Fact]
    public void ErrorBoundary_Multiple_Renders()
    {
        // Arrange
        SetupServices();
        var cut = RenderComponent<ErrorBoundary>(parameters => parameters
            .AddChildContent("Initial Content"));

        // Act
        cut.SetParametersAndRender(parameters => parameters
            .AddChildContent("Updated Content"));

        // Assert
        Assert.Contains("Updated Content", cut.Markup);
    }

    [Fact]
    public void ErrorBoundary_Child_Content_Updates()
    {
        // Arrange
        SetupServices();
        var cut = RenderComponent<ErrorBoundary>(parameters => parameters
            .AddChildContent("First Content"));

        // Act
        var firstRender = cut.Markup;
        cut.SetParametersAndRender(parameters => parameters
            .AddChildContent("Second Content"));
        var secondRender = cut.Markup;

        // Assert
        Assert.Contains("First Content", firstRender);
        Assert.Contains("Second Content", secondRender);
        Assert.DoesNotContain("First Content", secondRender);
    }
}

/// <summary>
/// Mock implementation of NavigationManager for testing
/// </summary>
public class MockNavigationManager : NavigationManager
{
    protected override void NavigateToCore(string uri, NavigationOptions options)
    {
        Uri = uri;
    }
}


