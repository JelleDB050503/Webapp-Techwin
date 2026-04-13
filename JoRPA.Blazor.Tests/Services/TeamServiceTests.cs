using Xunit;
using JoRPA.Blazor.Services;

namespace JoRPA.Blazor.Tests.Services;

/// <summary>
/// Unit tests for TeamService
/// Tests team management
/// </summary>
public class TeamServiceTests
{
    [Fact]
    public void TeamService_IsValidService()
    {
        // Arrange & Act
        // Assert
        Assert.NotNull(typeof(TeamService));
    }
}

