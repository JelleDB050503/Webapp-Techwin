using Xunit;
using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services;
using JoRPA.Blazor.Services.Interfaces;
using Moq;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace JoRPA.Blazor.Tests.Services;

public class TeamServiceTests
{
    private readonly Mock<IODataService> _mockODataService;
    private readonly Mock<IErrorService> _mockErrorService;
    private readonly TeamService _service;

    public TeamServiceTests()
    {
        _mockODataService = new Mock<IODataService>(MockBehavior.Loose);
        _mockErrorService = new Mock<IErrorService>(MockBehavior.Loose);
        _service = new TeamService(_mockODataService.Object, _mockErrorService.Object);
    }

    [Fact]
    public async Task GetAllAsync_WithValidResponse_ReturnsAllTeams()
    {
        var teams = new List<Team>
        {
            new() { Id = 1, Name = "Team A" },
            new() { Id = 2, Name = "Team B" },
            new() { Id = 3, Name = "Team C" }
        };

        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new JoRPA.Blazor.Models.ODataResponse<Team> { Value = teams }),
                System.Text.Encoding.UTF8,
                new MediaTypeHeaderValue("application/json"))
        };

        _mockODataService.Setup(o => o.GetAsync("Teams", null))
            .ReturnsAsync(response);

        var result = await _service.GetAllAsync();

        Assert.NotNull(result);
        Assert.Equal(3, result.Count);
        Assert.Equal("Team A", result[0].Name);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ReturnsTeam()
    {
        var team = new Team { Id = 1, Name = "Team A" };
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(team),
                System.Text.Encoding.UTF8,
                new MediaTypeHeaderValue("application/json"))
        };

        _mockODataService.Setup(o => o.GetByIdAsync("Teams", 1, null))
            .ReturnsAsync(response);

        var result = await _service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Team A", result.Name);
    }

    [Fact]
    public void Constructor_WithValidDependencies_Succeeds()
    {
        Assert.NotNull(_service);
    }
}

