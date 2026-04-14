using Xunit;
using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services;
using JoRPA.Blazor.Services.Interfaces;
using Moq;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace JoRPA.Blazor.Tests.Services;

/// <summary>
/// Unittests voor ProductionService
/// Test productiebeheer - CRUD operaties via BaseEntityService
/// </summary>
public class ProductionServiceTests
{
    private readonly Mock<IODataService> _mockODataService;
    private readonly Mock<IErrorService> _mockErrorService;
    private readonly ProductionService _service;

    public ProductionServiceTests()
    {
        _mockODataService = new Mock<IODataService>(MockBehavior.Loose);
        _mockErrorService = new Mock<IErrorService>(MockBehavior.Loose);
        _service = new ProductionService(_mockODataService.Object, _mockErrorService.Object);
    }

    [Fact]
    public async Task GetAllAsync_WithValidResponse_ReturnsAllProductions()
    {
        // Arrange
        var productions = new List<Production>
        {
            new() { Id = 1, Name = "Production A", Code = "P001", Memo = "Test" },
            new() { Id = 2, Name = "Production B", Code = "P002", Memo = "Test 2" }
        };

        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new JoRPA.Blazor.Models.ODataResponse<Production> { Value = productions }),
                System.Text.Encoding.UTF8,
                new MediaTypeHeaderValue("application/json"))
        };

        _mockODataService.Setup(o => o.GetAsync("Productions", null))
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal("Production A", result[0].Name);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ReturnsProduction()
    {
        // Arrange
        var production = new Production { Id = 1, Name = "Production A", Code = "P001", Memo = "Test" };
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(production),
                System.Text.Encoding.UTF8,
                new MediaTypeHeaderValue("application/json"))
        };

        _mockODataService.Setup(o => o.GetByIdAsync("Productions", 1, null))
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Production A", result.Name);
    }

    [Fact]
    public void Constructor_WithValidDependencies_Succeeds()
    {
        // Act & Assert
        Assert.NotNull(_service);
    }
}

