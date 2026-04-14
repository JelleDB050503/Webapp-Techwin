using Xunit;
using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services;
using JoRPA.Blazor.Services.Interfaces;
using Moq;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace JoRPA.Blazor.Tests.Services;

public class PlanningServiceTests
{
    private readonly Mock<IODataService> _mockODataService;
    private readonly Mock<IErrorService> _mockErrorService;
    private readonly PlanningService _service;

    public PlanningServiceTests()
    {
        _mockODataService = new Mock<IODataService>(MockBehavior.Loose);
        _mockErrorService = new Mock<IErrorService>(MockBehavior.Loose);
        _service = new PlanningService(_mockODataService.Object, _mockErrorService.Object);
    }

    [Fact]
    public async Task GetAllAsync_WithValidResponse_ReturnsAllPlannings()
    {
        var plannings = new List<Planning>
        {
            new() { Id = 1, TeamId = 1, Memo = "Planning A", KeepTime = true },
            new() { Id = 2, TeamId = 2, Memo = "Planning B", KeepTime = false }
        };

        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new JoRPA.Blazor.Models.ODataResponse<Planning> { Value = plannings }),
                System.Text.Encoding.UTF8,
                new MediaTypeHeaderValue("application/json"))
        };

        _mockODataService.Setup(o => o.GetAsync("Planning", null))
            .ReturnsAsync(response);

        var result = await _service.GetAllAsync();

        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ReturnsPlanning()
    {
        var planning = new Planning { Id = 1, TeamId = 1, Memo = "Planning A", KeepTime = true };
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(planning),
                System.Text.Encoding.UTF8,
                new MediaTypeHeaderValue("application/json"))
        };

        _mockODataService.Setup(o => o.GetByIdAsync("Planning", 1, null))
            .ReturnsAsync(response);

        var result = await _service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal(1, result.TeamId);
    }

    [Fact]
    public void Constructor_WithValidDependencies_Succeeds()
    {
        Assert.NotNull(_service);
    }
}

