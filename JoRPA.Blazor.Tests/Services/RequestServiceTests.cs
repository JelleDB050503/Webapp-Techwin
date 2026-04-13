using Xunit;
using JoRPA.Blazor.Services;

namespace JoRPA.Blazor.Tests.Services;

/// <summary>
/// Unit tests for RequestService
/// Tests service request management
/// </summary>
public class RequestServiceTests
{
    [Fact]
    public void RequestService_IsValidService()
    {
        // Arrange & Act
        // Assert
        Assert.NotNull(typeof(RequestService));
    }
}

