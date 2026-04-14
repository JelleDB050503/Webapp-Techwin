using Xunit;
using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services;
using JoRPA.Blazor.Services.Interfaces;
using Moq;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;

namespace JoRPA.Blazor.Tests.Services;

public class ToDoItemServiceTests
{
    private readonly Mock<IODataService> _mockODataService;
    private readonly Mock<IErrorService> _mockErrorService;
    private readonly ToDoItemService _service;

    public ToDoItemServiceTests()
    {
        _mockODataService = new Mock<IODataService>(MockBehavior.Loose);
        _mockErrorService = new Mock<IErrorService>(MockBehavior.Loose);
        _service = new ToDoItemService(_mockODataService.Object, _mockErrorService.Object);
    }

    [Fact]
    public async Task GetAllAsync_WithValidResponse_ReturnsAllToDoItems()
    {
        var items = new List<ParameterProductionToDoItem>
        {
            new() { Id = 1, ProductionName = "Production A", ParameterName = "Param 1" },
            new() { Id = 2, ProductionName = "Production B", ParameterName = "Param 2" }
        };

        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(new JoRPA.Blazor.Models.ODataResponse<ParameterProductionToDoItem> { Value = items }),
                System.Text.Encoding.UTF8,
                new MediaTypeHeaderValue("application/json"))
        };

        _mockODataService.Setup(o => o.GetAsync("ToDoItems", null))
            .ReturnsAsync(response);

        var result = await _service.GetAllAsync();

        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal("Production A", result[0].ProductionName);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ReturnsToDoItem()
    {
        var item = new ParameterProductionToDoItem { Id = 1, ProductionName = "Production A", ParameterName = "Param 1" };
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                JsonSerializer.Serialize(item),
                System.Text.Encoding.UTF8,
                new MediaTypeHeaderValue("application/json"))
        };

        _mockODataService.Setup(o => o.GetByIdAsync("ToDoItems", 1, null))
            .ReturnsAsync(response);

        var result = await _service.GetByIdAsync(1);

        Assert.NotNull(result);
        Assert.Equal("Production A", result.ProductionName);
    }

    [Fact]
    public void Constructor_WithValidDependencies_Succeeds()
    {
        Assert.NotNull(_service);
    }
}

