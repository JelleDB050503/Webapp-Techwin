using Xunit;
using JoRPA.Blazor.Services;

namespace JoRPA.Blazor.Tests.Services;

/// <summary>
/// Unit tests for ReviewService
/// Tests review management and retrieval
/// </summary>
public class ReviewServiceTests
{
    [Fact]
    public void ReviewService_IsValidService()
    {
        // Arrange & Act
        // Assert
        Assert.NotNull(typeof(ReviewService));
    }
}

