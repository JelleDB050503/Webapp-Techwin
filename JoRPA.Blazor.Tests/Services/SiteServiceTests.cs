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
/// Unittests voor SiteService
/// Test site/werkplaats CRUD-operaties en gerelateerde entiteiten
/// </summary>
public class SiteServiceTests
{
    private readonly Mock<IODataService> _mockODataService;
    private readonly Mock<IErrorService> _mockErrorService;
    private readonly Mock<ReviewService> _mockReviewService;
    private readonly SiteService _service;

    public SiteServiceTests()
    {
        _mockODataService = new Mock<IODataService>(MockBehavior.Loose);
        _mockErrorService = new Mock<IErrorService>(MockBehavior.Loose);
        _mockReviewService = new Mock<ReviewService>(_mockODataService.Object, _mockErrorService.Object);
        _service = new SiteService(_mockODataService.Object, _mockErrorService.Object, _mockReviewService.Object);
    }

    [Fact]
    public async Task GetAllAsync_WithValidResponse_ReturnsAllSites()
    {
        // Arrange
        var sites = new List<Site>
        {
            new() { Id = 1, Name = "Site A", Address = "Street 1", ResidentName = "John" },
            new() { Id = 2, Name = "Site B", Address = "Street 2", ResidentName = "Jane" }
        };

        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new JoRPA.Blazor.Models.ODataResponse<Site> { Value = sites }),
                System.Text.Encoding.UTF8,
                new MediaTypeHeaderValue("application/json"))
        };

        _mockODataService.Setup(o => o.GetAsync("Sites", null))
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal("Site A", result[0].Name);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ReturnsSiteWithDetails()
    {
        // Arrange
        var site = new Site { Id = 1, Name = "Site A", Address = "Street 1", ResidentName = "John" };
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new JoRPA.Blazor.Models.ODataResponse<Site> { Value = new List<Site> { site } }),
                System.Text.Encoding.UTF8,
                new MediaTypeHeaderValue("application/json"))
        };

        _mockODataService.Setup(o => o.GetAsync("Sites", It.IsAny<ODataQueryOptions>()))
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Site A", result.Name);
    }

    [Fact]
    public void Constructor_WithValidDependencies_Succeeds()
    {
        // Act & Assert
        Assert.NotNull(_service);
    }
}

