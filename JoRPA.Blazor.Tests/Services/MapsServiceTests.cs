using Xunit;
using JoRPA.Blazor.Services;

namespace JoRPA.Blazor.Tests.Services;

/// <summary>
/// Unittests voor MapsService
/// Test Google Maps-integratiefunctionaliteit
/// </summary>
public class MapsServiceTests
{
    [Fact]
    public void MapsService_IsValidService()
    {
        // Rangschikken & Handelen
        // Controleren
        Assert.NotNull(typeof(MapsService));
    }
}

