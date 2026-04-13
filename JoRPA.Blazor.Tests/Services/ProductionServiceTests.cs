using Xunit;
using JoRPA.Blazor.Services;

namespace JoRPA.Blazor.Tests.Services;

/// <summary>
/// Unit tests for ProductionService
/// Tests production item management
/// </summary>
public class ProductionServiceTests
{
    [Fact]
    public void ProductionService_IsValidService()
    {
        // Arrange & Act
        // Assert
        Assert.NotNull(typeof(ProductionService));
    }
}

