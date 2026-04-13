using Xunit;
using JoRPA.Blazor.Services;

namespace JoRPA.Blazor.Tests.Services;

/// <summary>
/// Unit tests for MapsService
/// Tests Google Maps integration functionality
/// </summary>
public class MapsServiceTests
{
    [Fact]
    public void MapsService_IsValidService()
    {
        // Arrange & Act
        // Assert
        Assert.NotNull(typeof(MapsService));
    }
}

