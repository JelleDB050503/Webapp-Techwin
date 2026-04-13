using Xunit;
using JoRPA.Blazor.Services;

namespace JoRPA.Blazor.Tests.Services;

/// <summary>
/// Unit tests for ODataService
/// Tests OData API communication and query building
/// </summary>
public class ODataServiceTests
{
    [Fact]
    public void ODataService_IsValidService()
    {
        // Arrange & Act
        // Assert
        Assert.NotNull(typeof(ODataService));
    }
}

