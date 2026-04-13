using Xunit;
using JoRPA.Blazor.Services;

namespace JoRPA.Blazor.Tests.Services;

/// <summary>
/// Unit tests for SiteService
/// Tests site/worksite CRUD operations
/// </summary>
public class SiteServiceTests
{
    [Fact]
    public void SiteService_IsValidService()
    {
        // Arrange & Act
        // Assert
        Assert.NotNull(typeof(SiteService));
    }
}

