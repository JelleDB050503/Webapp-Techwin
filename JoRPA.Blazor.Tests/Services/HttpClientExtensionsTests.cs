using Moq;
using Xunit;
using JoRPA.Blazor.Services;
using JoRPA.Blazor.Services.Interfaces;
using System.Net;

namespace JoRPA.Blazor.Tests.Services;

/// <summary>
/// Unittests voor HttpClientExtensions
/// Test veilige HTTP-operaties met foutafhandeling
/// </summary>
public class HttpClientExtensionsTests
{
    private readonly Mock<IErrorService> _mockErrorService;
    private readonly HttpClient _httpClient;

    public HttpClientExtensionsTests()
    {
        _mockErrorService = new Mock<IErrorService>();
        _httpClient = new HttpClient();
    }

    #region SafeGetAsync Tests

    [Fact]
    public async Task SafeGetAsync_WithValidJson_ReturnsDeserializedObject()
    {
        // Rangschikken
        var mockHandler = new MockHttpMessageHandler(
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"id\":1,\"name\":\"Test\"}")
            }
        );
        var client = new HttpClient(mockHandler);

        // Handelen
        var result = await client.SafeGetAsync<dynamic>("http://api.test/data", _mockErrorService.Object);

        // Controleren
        Assert.NotNull(result);
        _mockErrorService.Verify(e => e.HandleError(It.IsAny<AppError>()), Times.Never);
    }

    [Fact]
    public async Task SafeGetAsync_With404_ReturnsNullAndHandlesError()
    {
        // Rangschikken
        var mockHandler = new MockHttpMessageHandler(
            new HttpResponseMessage(HttpStatusCode.NotFound)
        );
        var client = new HttpClient(mockHandler);

        // Act
        var result = await client.SafeGetAsync<dynamic>("http://api.test/notfound", _mockErrorService.Object);

        // Assert
        Assert.Null(result);
        _mockErrorService.Verify(e => e.HandleError(It.IsAny<AppError>()), Times.Once);
    }

    [Fact]
    public async Task SafeGetAsync_WithNetworkError_ReturnsNullAndHandlesError()
    {
        // Arrange
        var mockHandler = new MockHttpMessageHandler(
            new HttpRequestException("Network error")
        );
        var client = new HttpClient(mockHandler);

        // Act
        var result = await client.SafeGetAsync<dynamic>("http://api.test/error", _mockErrorService.Object);

        // Assert
        Assert.Null(result);
        _mockErrorService.Verify(e => e.HandleError(It.IsAny<AppError>()), Times.Once);
    }

    [Fact]
    public async Task SafeGetAsync_WithTimeout_ReturnsNullAndHandlesTimeoutError()
    {
        // Arrange
        var mockHandler = new MockHttpMessageHandler(
            new TaskCanceledException()
        );
        var client = new HttpClient(mockHandler);

        // Act
        var result = await client.SafeGetAsync<dynamic>("http://api.test/timeout", _mockErrorService.Object);

        // Assert
        Assert.Null(result);
        _mockErrorService.Verify(e => e.CreateTimeoutError(It.IsAny<string>()), Times.Once);
    }

    #endregion
}

/// <summary>
/// Mock HTTP-berichthandler voor testen
/// </summary>
public class MockHttpMessageHandler : HttpMessageHandler
{
    private readonly HttpResponseMessage? _response;
    private readonly Exception? _exception;

    public MockHttpMessageHandler(HttpResponseMessage response)
    {
        _response = response;
    }

    public MockHttpMessageHandler(Exception exception)
    {
        _exception = exception;
    }

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (_exception != null)
        {
            return Task.FromException<HttpResponseMessage>(_exception);
        }

        return Task.FromResult(_response!);
    }
}



