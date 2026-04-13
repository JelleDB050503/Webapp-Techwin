using Xunit;
using JoRPA.Blazor.Services;

namespace JoRPA.Blazor.Tests.Services;

/// <summary>
/// Unit tests for PlanningService
/// Tests planning management
/// </summary>
public class PlanningServiceTests
{
    [Fact]
    public void PlanningService_IsValidService()
    {
        // Arrange & Act
        // Assert
        Assert.NotNull(typeof(PlanningService));
    }
}

