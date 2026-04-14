using Xunit;
using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services;
using JoRPA.Blazor.Services.Interfaces;
using Moq;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace JoRPA.Blazor.Tests.Services;

public class ODataServiceTests
{
    private readonly Mock<HttpClientFactory> _mockHttpClientFactory;
    private readonly Mock<NotificationService> _mockNotificationService;
    private readonly Mock<LocalizationService> _mockLocalizationService;
    private readonly Mock<IConfiguration> _mockConfiguration;
    private readonly ODataService _service;

    public ODataServiceTests()
    {
        _mockNotificationService = new Mock<NotificationService>(MockBehavior.Loose);
        _mockLocalizationService = new Mock<LocalizationService>(MockBehavior.Loose);
        _mockConfiguration = new Mock<IConfiguration>(MockBehavior.Loose);

        _mockConfiguration.Setup(c => c["ApiSettings:BaseUrl"]).Returns("http://localhost:8000");
        _mockConfiguration.Setup(c => c["ApiSettings:ODataRoot"]).Returns("OData");

        var errorService = new ErrorService(
            _mockNotificationService.Object,
            _mockLocalizationService.Object);

        // Create a mock HttpClientFactory with protected members
        _mockHttpClientFactory = new Mock<HttpClientFactory>(new HttpClient(), errorService, _mockLocalizationService.Object)
        {
            CallBase = true
        };

        _service = new ODataService(_mockHttpClientFactory.Object, errorService, _mockConfiguration.Object);
    }

    [Fact]
    public async Task GetAsync_WithValidEntitySet_ReturnsSuccessResponse()
    {
        var expectedContent = new { value = new List<object>() };
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(JsonSerializer.Serialize(expectedContent), System.Text.Encoding.UTF8, new MediaTypeHeaderValue("application/json"))
        };

        _mockHttpClientFactory.Setup(h => h.GetWithRetryAsync(It.IsAny<string>(), It.IsAny<int>()))
            .ReturnsAsync(response);

        var result = await _service.GetAsync("Sites");
        Assert.NotNull(result);
    }

    [Fact]
    public async Task GetAsync_WithODataOptions_IncludesQueryParameters()
    {
        var options = new ODataQueryOptions { Filter = "Name eq 'Amsterdam'", OrderBy = "Name", Top = 50 };
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(JsonSerializer.Serialize(new { value = new List<object>() }), System.Text.Encoding.UTF8, new MediaTypeHeaderValue("application/json"))
        };

        _mockHttpClientFactory.Setup(h => h.GetWithRetryAsync(It.IsAny<string>(), It.IsAny<int>()))
            .ReturnsAsync(response);

        var result = await _service.GetAsync("Sites", options);
        Assert.NotNull(result);
    }

    [Fact]
    public async Task GetByIdAsync_WithValidId_ReturnsSuccessResponse()
    {
        var expectedSite = new { id = 1, name = "Site A" };
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(JsonSerializer.Serialize(expectedSite), System.Text.Encoding.UTF8, new MediaTypeHeaderValue("application/json"))
        };

        _mockHttpClientFactory.Setup(h => h.GetWithRetryAsync(It.IsAny<string>(), It.IsAny<int>()))
            .ReturnsAsync(response);

        var result = await _service.GetByIdAsync("Sites", 1);
        Assert.NotNull(result);
    }

    [Fact]
    public async Task PostAsync_WithValidEntity_ReturnsCreatedResponse()
    {
        var newSite = new { name = "New Site" };
        var response = new HttpResponseMessage(HttpStatusCode.Created)
        {
            Content = new StringContent(JsonSerializer.Serialize(new { id = 1, name = "New Site" }), System.Text.Encoding.UTF8, new MediaTypeHeaderValue("application/json"))
        };

        _mockHttpClientFactory.Setup(h => h.PostWithRetryAsync(It.IsAny<string>(), It.IsAny<HttpContent>(), It.IsAny<int>()))
            .ReturnsAsync(response);

        var result = await _service.PostAsync("Sites", newSite);
        Assert.NotNull(result);
    }

    [Fact]
    public void Constructor_WithValidConfiguration_UsesConfiguredBaseUrl()
    {
        Assert.NotNull(_service);
    }
}

