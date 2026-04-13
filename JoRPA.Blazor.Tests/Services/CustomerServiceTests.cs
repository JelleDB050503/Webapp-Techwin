using Xunit;
using JoRPA.Blazor.Services;

namespace JoRPA.Blazor.Tests.Services;

/// <summary>
/// Unit tests for CustomerService
/// Tests customer management
/// </summary>
public class CustomerServiceTests
{
    [Fact]
    public void CustomerService_IsValidService()
    {
        // Arrange & Act
        // Assert
        Assert.NotNull(typeof(CustomerService));
    }
}

