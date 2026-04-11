using JoRPA.Blazor.Services;
using JoRPA.Blazor.Models;
using System.Net;
using Moq;

namespace JoRPA.Blazor.Tests.Services;

/// <summary>
/// Unit tests for ErrorService - Central error handling and notification
/// Tests error creation, handling, history management, and notifications
///
/// CRITICAL: This service is core to application error handling and stability
/// </summary>
public class ErrorServiceTests
{
    private readonly ErrorService _errorService;
    private readonly Mock<NotificationService> _mockNotificationService;
    private readonly Mock<LocalizationService> _mockLocalizationService;

    public ErrorServiceTests()
    {
        _mockNotificationService = new Mock<NotificationService>();
        _mockLocalizationService = new Mock<LocalizationService>();

        // Setup default localization returns
        _mockLocalizationService
            .Setup(l => l.GetString(It.IsAny<string>()))
            .Returns((string key) => key); // Return key as value for testing

        _errorService = new ErrorService(_mockNotificationService.Object, _mockLocalizationService.Object);
    }

    #region Error Creation Tests

    [Fact]
    public void CreateHttpError_With404_CreatesNotFoundError()
    {
        // TODO: Implement test for HTTP 404 error creation
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.NotFound)
        {
            ReasonPhrase = "Not Found",
            Content = new StringContent("")
        };

        // Act
        var error = _errorService.CreateHttpError(response, "Resource not found");

        // Assert
        Assert.NotNull(error);
        Assert.Equal(ErrorType.NotFound, error.Type);
        Assert.Equal("404", error.ErrorCode);
        Assert.Contains("not found", error.Message.ToLower());
    }

    [Fact]
    public void CreateHttpError_With500_CreatesServerError()
    {
        // TODO: Implement test for HTTP 500 error creation
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.InternalServerError)
        {
            ReasonPhrase = "Internal Server Error",
            Content = new StringContent("")
        };

        // Act
        var error = _errorService.CreateHttpError(response);

        // Assert
        Assert.NotNull(error);
        Assert.Equal(ErrorType.ServerError, error.Type);
        Assert.Equal("500", error.ErrorCode);
    }

    [Fact]
    public void CreateHttpError_With401_CreatesUnauthorizedError()
    {
        // TODO: Implement test for HTTP 401 error creation
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.Unauthorized)
        {
            ReasonPhrase = "Unauthorized",
            Content = new StringContent("")
        };

        // Act
        var error = _errorService.CreateHttpError(response);

        // Assert
        Assert.NotNull(error);
        Assert.Equal(ErrorType.Unauthorized, error.Type);
        Assert.Equal("401", error.ErrorCode);
    }

    [Fact]
    public void CreateExceptionError_WithException_CreatesGeneralError()
    {
        // TODO: Implement test for generic exception error creation
        // Arrange
        var exception = new Exception("Test exception message");
        var customMessage = "Custom error message";

        // Act
        var error = _errorService.CreateExceptionError(exception, customMessage);

        // Assert
        Assert.NotNull(error);
        Assert.Equal(ErrorType.General, error.Type);
        Assert.Equal(customMessage, error.Message);
        Assert.Contains("Exception", error.ErrorCode);
        Assert.NotNull(error.StackTrace);
    }

    [Fact]
    public void CreateHttpRequestException_CreatesNetworkError()
    {
        // TODO: Implement test for network/HTTP request exception
        // Arrange
        var exception = new HttpRequestException("Network connection failed");

        // Act
        var error = _errorService.CreateExceptionError(exception);

        // Assert
        Assert.NotNull(error);
        Assert.Equal(ErrorType.Network, error.Type);
        Assert.Contains("Network", error.ErrorCode);
    }

    [Fact]
    public void CreateTaskCanceledExpception_CreatesTimeoutError()
    {
        // TODO: Implement test for timeout exception
        // Arrange
        var exception = new TaskCanceledException("Operation timed out");

        // Act
        var error = _errorService.CreateExceptionError(exception);

        // Assert
        Assert.NotNull(error);
        Assert.Equal(ErrorType.Timeout, error.Type);
    }

    [Fact]
    public void CreateValidationError_WithFieldName_CreatesValidationError()
    {
        // TODO: Implement test for validation error creation
        // Arrange
        var fieldName = "Email";

        // Act
        var error = _errorService.CreateValidationError(fieldName, "Invalid email format");

        // Assert
        Assert.NotNull(error);
        Assert.Equal(ErrorType.Validation, error.Type);
        Assert.Equal("VALIDATION", error.ErrorCode);
        Assert.Contains("Email", error.Context!["FieldName"].ToString()!);
    }

    [Fact]
    public void CreateOfflineError_CreatesOfflineError()
    {
        // TODO: Implement test for offline error creation
        // Act
        var error = _errorService.CreateOfflineError();

        // Assert
        Assert.NotNull(error);
        Assert.Equal(ErrorType.Offline, error.Type);
        Assert.Equal("OFFLINE", error.ErrorCode);
    }

    [Fact]
    public void CreateTimeoutError_CreatesTimeoutError()
    {
        // TODO: Implement test for timeout error creation
        // Arrange
        var customMessage = "Request timed out after 30 seconds";

        // Act
        var error = _errorService.CreateTimeoutError(customMessage);

        // Assert
        Assert.NotNull(error);
        Assert.Equal(ErrorType.Timeout, error.Type);
        Assert.Equal("TIMEOUT", error.ErrorCode);
        Assert.Equal(customMessage, error.Message);
    }

    #endregion

    #region Error Handling Tests

    [Fact]
    public void HandleError_AddsToHistory()
    {
        // TODO: Implement test for error history tracking
        // Arrange
        var error = new AppError
        {
            Title = "Test Error",
            Message = "Test message",
            Type = ErrorType.General
        };

        // Act
        _errorService.HandleError(error);
        var history = _errorService.GetErrorHistory();

        // Assert
        Assert.NotEmpty(history);
        Assert.Contains(error, history);
    }

    [Fact]
    public void HandleError_TriggersEvent()
    {
        // TODO: Implement test for error event notification
        // Arrange
        var error = new AppError
        {
            Title = "Test Error",
            Message = "Test message",
            Type = ErrorType.General
        };
        var eventTriggered = false;

        _errorService.OnErrorOccurred += (e) => { eventTriggered = true; };

        // Act
        _errorService.HandleError(error);

        // Assert
        Assert.True(eventTriggered);
    }

    [Fact]
    public void HandleError_CallsNotificationService()
    {
        // TODO: Implement test for notification service integration
        // Arrange
        var error = new AppError
        {
            Title = "Test Error",
            Message = "Test error message",
            Type = ErrorType.General
        };

        // Act
        _errorService.HandleError(error);

        // Assert
        _mockNotificationService.Verify(n => n.ShowError(It.IsAny<string>(), It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public void HandleValidationError_ShowsWarning()
    {
        // TODO: Implement test for validation error notification
        // Arrange
        var error = new AppError
        {
            Title = "Validation Error",
            Message = "Please enter valid data",
            Type = ErrorType.Validation
        };

        // Act
        _errorService.HandleError(error);

        // Assert
        _mockNotificationService.Verify(n => n.ShowWarning(It.IsAny<string>(), It.IsAny<int>()), Times.Once);
    }

    [Fact]
    public void HandleOfflineError_ShowsInfo()
    {
        // TODO: Implement test for offline error notification
        // Arrange
        var error = new AppError
        {
            Title = "Offline",
            Message = "You are offline",
            Type = ErrorType.Offline
        };

        // Act
        _errorService.HandleError(error);

        // Assert
        _mockNotificationService.Verify(n => n.ShowInfo(It.IsAny<string>(), It.IsAny<int>()), Times.Once);
    }

    #endregion

    #region Error History Tests

    [Fact]
    public void GetErrorHistory_ReturnsAllErrors()
    {
        // TODO: Implement test for complete error history retrieval
        // Arrange
        var error1 = new AppError { Title = "Error 1", Message = "Message 1", Type = ErrorType.General };
        var error2 = new AppError { Title = "Error 2", Message = "Message 2", Type = ErrorType.Network };

        _errorService.HandleError(error1);
        _errorService.HandleError(error2);

        // Act
        var history = _errorService.GetErrorHistory();

        // Assert
        Assert.Equal(2, history.Count);
    }

    [Fact]
    public void GetRecentErrors_ReturnsLastNErrors()
    {
        // TODO: Implement test for recent errors filtering
        // Arrange
        for (int i = 0; i < 15; i++)
        {
            var error = new AppError { Title = $"Error {i}", Message = $"Message {i}", Type = ErrorType.General };
            _errorService.HandleError(error);
        }

        // Act
        var recent = _errorService.GetRecentErrors(5);

        // Assert
        Assert.Equal(5, recent.Count);
    }

    [Fact]
    public void ClearErrorHistory_EmptiesHistory()
    {
        // TODO: Implement test for error history clearing
        // Arrange
        var error = new AppError { Title = "Test", Message = "Test", Type = ErrorType.General };
        _errorService.HandleError(error);
        Assert.NotEmpty(_errorService.GetErrorHistory());

        // Act
        _errorService.ClearErrorHistory();

        // Assert
        Assert.Empty(_errorService.GetErrorHistory());
    }

    [Fact]
    public void HandleError_LimitsHistorySize()
    {
        // TODO: Implement test for history size limit (max 100)
        // Arrange
        for (int i = 0; i < 150; i++)
        {
            var error = new AppError { Title = $"Error {i}", Message = $"Message {i}", Type = ErrorType.General };
            _errorService.HandleError(error);
        }

        // Act
        var history = _errorService.GetErrorHistory();

        // Assert
        Assert.True(history.Count <= 100);
    }

    [Fact]
    public void ExportErrorHistoryAsJson_ReturnsValidJson()
    {
        // TODO: Implement test for JSON export functionality
        // Arrange
        var error = new AppError { Title = "Test", Message = "Test", Type = ErrorType.General };
        _errorService.HandleError(error);

        // Act
        var json = _errorService.ExportErrorHistoryAsJson();

        // Assert
        Assert.NotEmpty(json);
        Assert.Contains("[", json);
        Assert.Contains("]", json);
    }

    #endregion

    #region Error Context Tests

    [Fact]
    public void Error_IncludesTimestamp()
    {
        // TODO: Implement test for error timestamp inclusion
        // Arrange
        var beforeTime = DateTime.UtcNow;
        var error = _errorService.CreateValidationError("test");
        var afterTime = DateTime.UtcNow;

        // Assert
        Assert.True(error.Timestamp >= beforeTime && error.Timestamp <= afterTime);
    }

    [Fact]
    public void HttpError_IncludesStatusCode()
    {
        // TODO: Implement test for HTTP error status code context
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.BadRequest)
        {
            ReasonPhrase = "Bad Request",
            Content = new StringContent("")
        };

        // Act
        var error = _errorService.CreateHttpError(response);

        // Assert
        Assert.NotNull(error.Context);
        Assert.Equal(400, error.Context["StatusCode"]);
    }

    [Fact]
    public void ExceptionError_IncludesExceptionType()
    {
        // TODO: Implement test for exception type context
        // Arrange
        var exception = new ArgumentException("Invalid argument");

        // Act
        var error = _errorService.CreateExceptionError(exception);

        // Assert
        Assert.NotNull(error.Context);
        Assert.Contains("ArgumentException", error.Context["ExceptionType"].ToString()!);
    }

    #endregion
}

