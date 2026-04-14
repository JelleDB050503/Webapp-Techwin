using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services;
using JoRPA.Blazor.Services.Interfaces;
using Moq;
using System.Net;
using System.Text.Json;

namespace JoRPA.Blazor.Tests.Services;

/// <summary>
/// Unittests voor HttpService - Gecentraliseerde HTTP-aanvraagafhandeling met foutbeheer
/// Test GET-, POST-, DELETE-, PATCH-operaties met foutsituaties
/// </summary>
public class HttpServiceTests
{
    private readonly Mock<IHttpClientWrapper> _mockHttpClient;
    private readonly Mock<IErrorService> _mockErrorService;
    private readonly HttpService _service;

    public HttpServiceTests()
    {
        _mockHttpClient = new Mock<IHttpClientWrapper>();
        _mockErrorService = new Mock<IErrorService>();
        _service = new HttpService(_mockHttpClient.Object, _mockErrorService.Object);
    }

    #region GET Tests

    [Fact]
    public async Task GetAsync_WithSuccessResponse_ReturnsDeserializedData()
    {
        // Rangschikken
        var testData = new { Id = 1, Name = "Test" };
        var json = JsonSerializer.Serialize(testData);
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
        };

        _mockHttpClient.Setup(c => c.GetAsync(It.IsAny<string>()))
            .ReturnsAsync(response);

        // Handelen
        var result = await _service.GetAsync<dynamic>("http://api/test");

        // Controleren
        Assert.NotNull(result);
        _mockErrorService.Verify(e => e.HandleError(It.IsAny<AppError>()), Times.Never);
    }

    [Fact]
    public async Task GetAsync_WithFailureResponse_CallsErrorService()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.BadRequest)
        {
            ReasonPhrase = "Bad Request"
        };

        _mockHttpClient.Setup(c => c.GetAsync(It.IsAny<string>()))
            .ReturnsAsync(response);

        _mockErrorService.Setup(e => e.CreateHttpError(It.IsAny<HttpResponseMessage>(), It.IsAny<string?>()))
            .Returns(new AppError { Title = "Error", Type = ErrorType.Validation, Message = "Error" });

        // Act
        var result = await _service.GetAsync<dynamic>("http://api/test");

        // Assert
        Assert.Null(result);
        _mockErrorService.Verify(e => e.CreateHttpError(response, It.IsAny<string?>()), Times.Once);
        _mockErrorService.Verify(e => e.HandleError(It.IsAny<AppError>()), Times.Once);
    }

    [Fact]
    public async Task GetAsync_WithHttpRequestException_CreatesNetworkError()
    {
        // Arrange
        _mockHttpClient.Setup(c => c.GetAsync(It.IsAny<string>()))
            .ThrowsAsync(new HttpRequestException("Connection failed"));

        _mockErrorService.Setup(e => e.CreateExceptionError(It.IsAny<Exception>(), It.IsAny<string?>()))
            .Returns(new AppError { Title = "Error", Type = ErrorType.Network, Message = "Network error" });

        // Act
        var result = await _service.GetAsync<dynamic>("http://api/test");

        // Assert
        Assert.Null(result);
        _mockErrorService.Verify(e => e.CreateExceptionError(It.IsAny<HttpRequestException>(), It.IsAny<string?>()), Times.Once);
        _mockErrorService.Verify(e => e.HandleError(It.IsAny<AppError>()), Times.Once);
    }

    [Fact]
    public async Task GetAsync_WithTaskCanceledException_CreatesTimeoutError()
    {
        // Arrange
        _mockHttpClient.Setup(c => c.GetAsync(It.IsAny<string>()))
            .ThrowsAsync(new TaskCanceledException("Request timeout"));

        _mockErrorService.Setup(e => e.CreateTimeoutError(It.IsAny<string?>()))
            .Returns(new AppError { Title = "Error", Type = ErrorType.Timeout, Message = "Timeout" });

        // Act
        var result = await _service.GetAsync<dynamic>("http://api/test");

        // Assert
        Assert.Null(result);
        _mockErrorService.Verify(e => e.CreateTimeoutError(It.IsAny<string?>()), Times.Once);
        _mockErrorService.Verify(e => e.HandleError(It.IsAny<AppError>()), Times.Once);
    }

    [Fact]
    public async Task GetAsync_WithCustomErrorMessage_UsesProvidedMessage()
    {
        // Arrange
        var customMessage = "Custom error message";
        var response = new HttpResponseMessage(HttpStatusCode.InternalServerError);

        _mockHttpClient.Setup(c => c.GetAsync(It.IsAny<string>()))
            .ReturnsAsync(response);

        _mockErrorService.Setup(e => e.CreateHttpError(response, customMessage))
            .Returns(new AppError { Title = "Error", Message = customMessage });

        // Act
        await _service.GetAsync<dynamic>("http://api/test", customMessage);

        // Assert
        _mockErrorService.Verify(e => e.CreateHttpError(response, customMessage), Times.Once);
    }

    #endregion

    #region POST Tests

    [Fact]
    public async Task PostAsync_WithSuccessResponse_ReturnsDeserializedData()
    {
        // Arrange
        var testData = new { Id = 1, Name = "Created" };
        var json = JsonSerializer.Serialize(testData);
        var response = new HttpResponseMessage(HttpStatusCode.Created)
        {
            Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
        };

        _mockHttpClient.Setup(c => c.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>()))
            .ReturnsAsync(response);

        // Act
        var content = new StringContent("{}");
        var result = await _service.PostAsync<dynamic>("http://api/test", content);

        // Assert
        Assert.NotNull(result);
        _mockErrorService.Verify(e => e.HandleError(It.IsAny<AppError>()), Times.Never);
    }

    [Fact]
    public async Task PostAsync_WithFailureResponse_CallsErrorService()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.Conflict);

        _mockHttpClient.Setup(c => c.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>()))
            .ReturnsAsync(response);

        _mockErrorService.Setup(e => e.CreateHttpError(It.IsAny<HttpResponseMessage>(), It.IsAny<string?>()))
            .Returns(new AppError { Title = "Error", Type = ErrorType.ServerError, Message = "Error" });

        // Act
        var content = new StringContent("{}");
        var result = await _service.PostAsync<dynamic>("http://api/test", content);

        // Assert
        Assert.Null(result);
        _mockErrorService.Verify(e => e.HandleError(It.IsAny<AppError>()), Times.Once);
    }

    [Fact]
    public async Task PostAsync_WithException_HandlesError()
    {
        // Arrange
        _mockHttpClient.Setup(c => c.PostAsync(It.IsAny<string>(), It.IsAny<HttpContent>()))
            .ThrowsAsync(new Exception("Unexpected error"));

        _mockErrorService.Setup(e => e.CreateExceptionError(It.IsAny<Exception>(), It.IsAny<string?>()))
            .Returns(new AppError { Title = "Error", Type = ErrorType.General, Message = "Error" });

        // Act
        var content = new StringContent("{}");
        var result = await _service.PostAsync<dynamic>("http://api/test", content);

        // Assert
        Assert.Null(result);
        _mockErrorService.Verify(e => e.HandleError(It.IsAny<AppError>()), Times.Once);
    }

    #endregion

    #region DELETE Tests

    [Fact]
    public async Task DeleteAsync_WithSuccessResponse_ReturnsTrue()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.NoContent);

        _mockHttpClient.Setup(c => c.DeleteAsync(It.IsAny<string>()))
            .ReturnsAsync(response);

        // Act
        var result = await _service.DeleteAsync("http://api/test/1");

        // Assert
        Assert.True(result);
        _mockErrorService.Verify(e => e.HandleError(It.IsAny<AppError>()), Times.Never);
    }

    [Fact]
    public async Task DeleteAsync_WithFailureResponse_ReturnsFalse()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.NotFound);

        _mockHttpClient.Setup(c => c.DeleteAsync(It.IsAny<string>()))
            .ReturnsAsync(response);

        _mockErrorService.Setup(e => e.CreateHttpError(It.IsAny<HttpResponseMessage>(), It.IsAny<string?>()))
            .Returns(new AppError { Title = "Error", Type = ErrorType.NotFound, Message = "Not found" });

        // Act
        var result = await _service.DeleteAsync("http://api/test/1");

        // Assert
        Assert.False(result);
        _mockErrorService.Verify(e => e.HandleError(It.IsAny<AppError>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WithHttpRequestException_ReturnsFalse()
    {
        // Arrange
        _mockHttpClient.Setup(c => c.DeleteAsync(It.IsAny<string>()))
            .ThrowsAsync(new HttpRequestException("Network error"));

        _mockErrorService.Setup(e => e.CreateExceptionError(It.IsAny<HttpRequestException>(), It.IsAny<string?>()))
            .Returns(new AppError { Title = "Error", Type = ErrorType.Network, Message = "Network error" });

        // Act
        var result = await _service.DeleteAsync("http://api/test/1");

        // Assert
        Assert.False(result);
        _mockErrorService.Verify(e => e.HandleError(It.IsAny<AppError>()), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WithTaskCanceledException_ReturnsFalse()
    {
        // Arrange
        _mockHttpClient.Setup(c => c.DeleteAsync(It.IsAny<string>()))
            .ThrowsAsync(new TaskCanceledException("Timeout"));

        _mockErrorService.Setup(e => e.CreateTimeoutError(It.IsAny<string?>()))
            .Returns(new AppError { Title = "Error", Type = ErrorType.Timeout, Message = "Timeout" });

        // Act
        var result = await _service.DeleteAsync("http://api/test/1");

        // Assert
        Assert.False(result);
        _mockErrorService.Verify(e => e.CreateTimeoutError(It.IsAny<string?>()), Times.Once);
        _mockErrorService.Verify(e => e.HandleError(It.IsAny<AppError>()), Times.Once);
    }

    #endregion

    #region PATCH Tests

    [Fact]
    public async Task PatchAsync_WithSuccessResponse_ReturnsDeserializedData()
    {
        // Arrange
        var testData = new { Id = 1, Name = "Updated" };
        var json = JsonSerializer.Serialize(testData);
        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
        };

        _mockHttpClient.Setup(c => c.SendAsync(It.IsAny<HttpRequestMessage>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        // Act
        var content = new StringContent("{}");
        var result = await _service.PatchAsync<dynamic>("http://api/test/1", content);

        // Assert
        Assert.NotNull(result);
        _mockErrorService.Verify(e => e.HandleError(It.IsAny<AppError>()), Times.Never);
    }

    [Fact]
    public async Task PatchAsync_WithFailureResponse_CallsErrorService()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.BadRequest);

        _mockHttpClient.Setup(c => c.SendAsync(It.IsAny<HttpRequestMessage>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(response);

        _mockErrorService.Setup(e => e.CreateHttpError(It.IsAny<HttpResponseMessage>(), It.IsAny<string?>()))
            .Returns(new AppError { Title = "Error", Type = ErrorType.Validation, Message = "Error" });

        // Act
        var content = new StringContent("{}");
        var result = await _service.PatchAsync<dynamic>("http://api/test/1", content);

        // Assert
        Assert.Null(result);
        _mockErrorService.Verify(e => e.HandleError(It.IsAny<AppError>()), Times.Once);
    }

    #endregion

    #region Constructor Tests

    [Fact]
    public void Constructor_WithNullHttpClient_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new HttpService(null!, _mockErrorService.Object));
    }

    [Fact]
    public void Constructor_WithNullErrorService_ThrowsArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() => new HttpService(_mockHttpClient.Object, null!));
    }

    [Fact]
    public void Constructor_WithValidDependencies_Succeeds()
    {
        // Act & Assert
        var service = new HttpService(_mockHttpClient.Object, _mockErrorService.Object);
        Assert.NotNull(service);
    }

    #endregion

    #region Error Handling Tests

    [Fact]
    public async Task GetAsync_WithServerError_CreatesServerError()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.InternalServerError);

        _mockHttpClient.Setup(c => c.GetAsync(It.IsAny<string>()))
            .ReturnsAsync(response);

        _mockErrorService.Setup(e => e.CreateHttpError(response, It.IsAny<string?>()))
            .Returns(new AppError { Title = "Error", Message = "Error", Type = ErrorType.ServerError });

        // Act
        await _service.GetAsync<dynamic>("http://api/test");

        // Assert
        _mockErrorService.Verify(e => e.CreateHttpError(response, It.IsAny<string?>()), Times.Once);
    }

    [Fact]
    public async Task GetAsync_WithUnauthorized_CreatesUnauthorizedError()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.Unauthorized);

        _mockHttpClient.Setup(c => c.GetAsync(It.IsAny<string>()))
            .ReturnsAsync(response);

        _mockErrorService.Setup(e => e.CreateHttpError(response, It.IsAny<string?>()))
            .Returns(new AppError { Title = "Error", Message = "Error", Type = ErrorType.Unauthorized });

        // Act
        await _service.GetAsync<dynamic>("http://api/test");

        // Assert
        _mockErrorService.Verify(e => e.CreateHttpError(response, It.IsAny<string?>()), Times.Once);
    }

    #endregion
}





