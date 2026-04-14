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
/// Unittests voor ReviewService
/// Test beheer en ophalen van beoordelingen
/// </summary>
public class ReviewServiceTests
{
    private readonly Mock<IODataService> _mockODataService;
    private readonly Mock<IErrorService> _mockErrorService;
    private readonly ReviewService _service;

    public ReviewServiceTests()
    {
        _mockODataService = new Mock<IODataService>(MockBehavior.Loose);
        _mockErrorService = new Mock<IErrorService>(MockBehavior.Loose);
        _service = new ReviewService(_mockODataService.Object, _mockErrorService.Object);
    }

    [Fact]
    public async Task GetAllAsync_WithValidResponse_ReturnsAllReviews()
    {
        // Arrange
        var reviews = new List<Review>
        {
            new() { Id = 1, Name = "Review A", Code = "R001", ProblemMemo = "Issue 1" },
            new() { Id = 2, Name = "Review B", Code = "R002", ProblemMemo = "Issue 2" }
        };

        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new JoRPA.Blazor.Models.ODataResponse<Review> { Value = reviews }),
                System.Text.Encoding.UTF8,
                new MediaTypeHeaderValue("application/json"))
        };

        _mockODataService.Setup(o => o.GetAsync("Reviews", null))
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal("Review A", result[0].Name);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ReturnsReview()
    {
        // Arrange
        var review = new Review { Id = 1, Name = "Review A", Code = "R001", ProblemMemo = "Issue 1" };
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(review),
                System.Text.Encoding.UTF8,
                new MediaTypeHeaderValue("application/json"))
        };

        _mockODataService.Setup(o => o.GetByIdAsync("Reviews", 1, null))
            .ReturnsAsync(response);

        // Act
        var result = await _service.GetByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Review A", result.Name);
    }

    [Fact]
    public void Constructor_WithValidDependencies_Succeeds()
    {
        // Act & Assert
        Assert.NotNull(_service);
    }
}

