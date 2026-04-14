using JoRPA.Blazor.Services;
using System.Net;

namespace JoRPA.Blazor.Tests.Services;

/// <summary>
/// Unittests voor ErrorService
/// Test foutcreatie, -afhandeling, -geschiedenis en integratie van meldingen
/// Opmerking: Gebruikt echte exemplaren in plaats van mocks omdat NotificationService en LocalizationService sealed zijn
/// </summary>
public class ErrorServiceTests
{
    private readonly NotificationService _notificationService;
    private readonly LocalizationService _localizationService;
    private readonly ErrorService _service;

    public ErrorServiceTests()
    {
        _notificationService = new NotificationService();
        _localizationService = new LocalizationService();
        _service = new ErrorService(_notificationService, _localizationService);
    }

    #region CreateHttpError Tests

    [Fact]
    public void CreateHttpError_WithBadRequest_CreatesValidationError()
    {
        // Rangschikken
        var response = new HttpResponseMessage(HttpStatusCode.BadRequest)
        {
            ReasonPhrase = "Bad Request"
        };

        // Act
        var error = _service.CreateHttpError(response);

        // Assert
        Assert.NotNull(error);
        Assert.Equal(ErrorType.Validation, error.Type);
        Assert.Equal("400", error.ErrorCode);
        Assert.Equal("Bad Request", error.Details);
        Assert.NotNull(error.Context);
        Assert.Equal(400, error.Context["StatusCode"]);
    }

    [Fact]
    public void CreateHttpError_WithUnauthorized_CreatesUnauthorizedError()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.Unauthorized)
        {
            ReasonPhrase = "Unauthorized"
        };

        // Act
        var error = _service.CreateHttpError(response);

        // Assert
        Assert.NotNull(error);
        Assert.Equal(ErrorType.Unauthorized, error.Type);
        Assert.Equal("401", error.ErrorCode);
    }

    [Fact]
    public void CreateHttpError_WithForbidden_CreatesForbiddenError()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.Forbidden)
        {
            ReasonPhrase = "Forbidden"
        };

        // Act
        var error = _service.CreateHttpError(response);

        // Assert
        Assert.NotNull(error);
        Assert.Equal(ErrorType.Forbidden, error.Type);
        Assert.Equal("403", error.ErrorCode);
    }

    [Fact]
    public void CreateHttpError_WithNotFound_CreatesNotFoundError()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.NotFound)
        {
            ReasonPhrase = "Not Found"
        };

        // Act
        var error = _service.CreateHttpError(response);

        // Assert
        Assert.NotNull(error);
        Assert.Equal(ErrorType.NotFound, error.Type);
        Assert.Equal("404", error.ErrorCode);
    }

    [Fact]
    public void CreateHttpError_WithServerError_CreatesServerError()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.InternalServerError)
        {
            ReasonPhrase = "Internal Server Error"
        };

        // Act
        var error = _service.CreateHttpError(response);

        // Assert
        Assert.NotNull(error);
        Assert.Equal(ErrorType.ServerError, error.Type);
        Assert.Equal("500", error.ErrorCode);
    }

    [Fact]
    public void CreateHttpError_WithTimeout_CreatesTimeoutError()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.RequestTimeout)
        {
            ReasonPhrase = "Request Timeout"
        };

        // Act
        var error = _service.CreateHttpError(response);

        // Assert
        Assert.NotNull(error);
        Assert.Equal(ErrorType.Timeout, error.Type);
        Assert.Equal("408", error.ErrorCode);
    }

    [Fact]
    public void CreateHttpError_WithCustomMessage_UsesCustomMessage()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.BadRequest);
        var customMessage = "Custom error message";

        // Act
        var error = _service.CreateHttpError(response, customMessage);

        // Assert
        Assert.Equal(customMessage, error.Message);
    }


    [Fact]
    public void CreateHttpError_IncludesContextData()
    {
        // Arrange
        var response = new HttpResponseMessage(HttpStatusCode.BadRequest)
        {
            ReasonPhrase = "Bad Request"
        };

        // Act
        var error = _service.CreateHttpError(response);

        // Assert
        Assert.NotNull(error.Context);
        Assert.Contains("StatusCode", error.Context.Keys);
        Assert.Contains("ReasonPhrase", error.Context.Keys);
        Assert.Contains("Timestamp", error.Context.Keys);
    }

    #endregion

    #region CreateExceptionError Tests

    [Fact]
    public void CreateExceptionError_WithGenericException_CreatesGeneralError()
    {
        // Arrange
        var exception = new Exception("Test exception");

        // Act
        var error = _service.CreateExceptionError(exception);

        // Assert
        Assert.NotNull(error);
        Assert.Equal(ErrorType.General, error.Type);
        Assert.Equal("Test exception", error.Details);
        Assert.Equal(nameof(Exception), error.ErrorCode);
    }

    [Fact]
    public void CreateExceptionError_WithHttpRequestException_CreatesNetworkError()
    {
        // Arrange
        var exception = new HttpRequestException("Network error");

        // Act
        var error = _service.CreateExceptionError(exception);

        // Assert
        Assert.NotNull(error);
        Assert.Equal(ErrorType.Network, error.Type);
    }

    [Fact]
    public void CreateExceptionError_WithTaskCanceledException_CreatesTimeoutError()
    {
        // Arrange
        var exception = new TaskCanceledException("Operation timed out");

        // Act
        var error = _service.CreateExceptionError(exception);

        // Assert
        Assert.NotNull(error);
        Assert.Equal(ErrorType.Timeout, error.Type);
    }

    [Fact]
    public void CreateExceptionError_WithArgumentException_CreatesValidationError()
    {
        // Arrange
        var exception = new ArgumentException("Invalid argument");

        // Act
        var error = _service.CreateExceptionError(exception);

        // Assert
        Assert.NotNull(error);
        Assert.Equal(ErrorType.Validation, error.Type);
    }

    [Fact]
    public void CreateExceptionError_WithCustomMessage_UsesCustomMessage()
    {
        // Arrange
        var exception = new Exception("Original message");
        var customMessage = "Custom error message";

        // Act
        var error = _service.CreateExceptionError(exception, customMessage);

        // Assert
        Assert.Equal(customMessage, error.Message);
    }

    [Fact]
    public void CreateExceptionError_IncludesStackTrace()
    {
        // Arrange
        try
        {
            throw new InvalidOperationException("Test error");
        }
        catch (Exception ex)
        {
            // Act
            var error = _service.CreateExceptionError(ex);

            // Assert
            Assert.NotNull(error.StackTrace);
            Assert.NotEmpty(error.StackTrace);
        }
    }

    [Fact]
    public void CreateExceptionError_IncludesContextData()
    {
        // Arrange
        var exception = new Exception("Test exception");

        // Act
        var error = _service.CreateExceptionError(exception);

        // Assert
        Assert.NotNull(error.Context);
        Assert.Contains("ExceptionType", error.Context.Keys);
        Assert.Contains("ExceptionMessage", error.Context.Keys);
        Assert.Contains("Timestamp", error.Context.Keys);
    }

    #endregion

    #region CreateValidationError Tests

    [Fact]
    public void CreateValidationError_CreatesValidationError()
    {
        // Arrange
        var fieldName = "Email";

        // Act
        var error = _service.CreateValidationError(fieldName);

        // Assert
        Assert.NotNull(error);
        Assert.Equal(ErrorType.Validation, error.Type);
        Assert.Equal("VALIDATION", error.ErrorCode);
    }

    [Fact]
    public void CreateValidationError_WithCustomMessage_UsesCustomMessage()
    {
        // Arrange
        var fieldName = "Email";
        var customMessage = "Email format is invalid";

        // Act
        var error = _service.CreateValidationError(fieldName, customMessage);

        // Assert
        Assert.Equal(customMessage, error.Message);
    }

    [Fact]
    public void CreateValidationError_IncludesFieldNameInContext()
    {
        // Arrange
        var fieldName = "Email";

        // Act
        var error = _service.CreateValidationError(fieldName);

        // Assert
        Assert.NotNull(error.Context);
        Assert.Contains("FieldName", error.Context.Keys);
        Assert.Equal(fieldName, error.Context["FieldName"]);
    }

    #endregion

    #region CreateTimeoutError Tests

    [Fact]
    public void CreateTimeoutError_CreatesTimeoutError()
    {
        // Arrange & Act
        var error = _service.CreateTimeoutError();

        // Assert
        Assert.NotNull(error);
        Assert.Equal(ErrorType.Timeout, error.Type);
        Assert.Equal("TIMEOUT", error.ErrorCode);
    }

    [Fact]
    public void CreateTimeoutError_WithCustomMessage_UsesCustomMessage()
    {
        // Arrange
        var customMessage = "Request took too long";

        // Act
        var error = _service.CreateTimeoutError(customMessage);

        // Assert
        Assert.Equal(customMessage, error.Message);
    }

    #endregion

    #region CreateOfflineError Tests

    [Fact]
    public void CreateOfflineError_CreatesOfflineError()
    {
        // Arrange & Act
        var error = _service.CreateOfflineError();

        // Assert
        Assert.NotNull(error);
        Assert.Equal(ErrorType.Offline, error.Type);
        Assert.Equal("OFFLINE", error.ErrorCode);
    }

    #endregion

    #region HandleError Tests

    [Fact]
    public void HandleError_AddsErrorToHistory()
    {
        // Arrange
        var error = new AppError
        {
            Title = "Test Error",
            Message = "Test message",
            Type = ErrorType.General
        };

        // Act
        _service.HandleError(error);

        // Assert
        var history = _service.GetErrorHistory();
        Assert.Single(history);
        Assert.Equal(error.Message, history[0].Message);
    }

    [Fact]
    public void HandleError_TriggerErrorOccurredEvent()
    {
        // Arrange
        var error = new AppError
        {
            Title = "Test Error",
            Message = "Test message",
            Type = ErrorType.General
        };

        var eventRaised = false;
        AppError? raisedError = null;
        _service.OnErrorOccurred += (e) =>
        {
            eventRaised = true;
            raisedError = e;
        };

        // Act
        _service.HandleError(error);

        // Assert
        Assert.True(eventRaised);
        Assert.NotNull(raisedError);
        Assert.Equal(error.Message, raisedError.Message);
    }

    [Fact]
    public void HandleError_ShowsNotification()
    {
        // Arrange
        var error = new AppError
        {
            Title = "Test Error",
            Message = "Test message",
            Type = ErrorType.General
        };

        // Act
        _service.HandleError(error);

        // Assert - verify notification was added
        var notifications = _notificationService.GetNotifications();
        Assert.NotEmpty(notifications);
        Assert.Equal("Test message", notifications[0].Message);
    }

    [Fact]
    public void HandleError_WithValidationError_ShowsWarningNotification()
    {
        // Arrange
        var error = new AppError
        {
            Title = "Validation Error",
            Message = "Field is required",
            Type = ErrorType.Validation
        };

        // Act
        _service.HandleError(error);

        // Assert - verify warning notification was added
        var notifications = _notificationService.GetNotifications();
        Assert.NotEmpty(notifications);
        Assert.Equal(NotificationType.Warning, notifications[0].Type);
    }

    [Fact]
    public void HandleError_WithOfflineError_ShowsInfoNotification()
    {
        // Arrange
        var error = new AppError
        {
            Title = "Offline",
            Message = "No internet connection",
            Type = ErrorType.Offline
        };

        // Act
        _service.HandleError(error);

        // Assert - verify info notification was added
        var notifications = _notificationService.GetNotifications();
        Assert.NotEmpty(notifications);
        Assert.Equal(NotificationType.Info, notifications[0].Type);
    }

    [Fact]
    public void HandleError_MultipleErrors_AllAddedToHistory()
    {
        // Arrange
        var error1 = new AppError { Title = "Error 1", Message = "Message 1", Type = ErrorType.General };
        var error2 = new AppError { Title = "Error 2", Message = "Message 2", Type = ErrorType.General };
        var error3 = new AppError { Title = "Error 3", Message = "Message 3", Type = ErrorType.General };

        // Act
        _service.HandleError(error1);
        _service.HandleError(error2);
        _service.HandleError(error3);

        // Assert
        var history = _service.GetErrorHistory();
        Assert.Equal(3, history.Count);
    }

    [Fact]
    public void HandleError_HistorySizeLimitedTo100()
    {
        // Arrange - Add 101 errors
        for (int i = 0; i < 101; i++)
        {
            var error = new AppError
            {
                Title = $"Error {i}",
                Message = $"Message {i}",
                Type = ErrorType.General
            };
            _service.HandleError(error);
        }

        // Act
        var history = _service.GetErrorHistory();

        // Assert
        Assert.Equal(100, history.Count);
        // First error should be removed (oldest one)
        Assert.Equal("Error 1", history[0].Title);
    }

    #endregion

    #region GetErrorHistory Tests

    [Fact]
    public void GetErrorHistory_ReturnsEmptyList_WhenNoErrors()
    {
        // Act
        var history = _service.GetErrorHistory();

        // Assert
        Assert.NotNull(history);
        Assert.Empty(history);
    }

    [Fact]
    public void GetErrorHistory_ReturnsReadOnlyList()
    {
        // Arrange
        var error = new AppError { Title = "Test", Message = "Test", Type = ErrorType.General };
        _service.HandleError(error);

        // Act
        var history = _service.GetErrorHistory();

        // Assert
        Assert.IsAssignableFrom<IReadOnlyList<AppError>>(history);
    }

    #endregion

    #region GetRecentErrors Tests

    [Fact]
    public void GetRecentErrors_ReturnsLastNErrors()
    {
        // Arrange
        for (int i = 0; i < 20; i++)
        {
            var error = new AppError { Title = $"Error {i}", Message = $"Message {i}", Type = ErrorType.General };
            _service.HandleError(error);
        }

        // Act
        var recent = _service.GetRecentErrors(5);

        // Assert
        Assert.Equal(5, recent.Count);
        Assert.Equal("Error 15", recent[0].Title);
        Assert.Equal("Error 19", recent[4].Title);
    }

    [Fact]
    public void GetRecentErrors_WithDefaultCount_Returns10()
    {
        // Arrange
        for (int i = 0; i < 20; i++)
        {
            var error = new AppError { Title = $"Error {i}", Message = $"Message {i}", Type = ErrorType.General };
            _service.HandleError(error);
        }

        // Act
        var recent = _service.GetRecentErrors();

        // Assert
        Assert.Equal(10, recent.Count);
    }

    [Fact]
    public void GetRecentErrors_WithCountGreaterThanAvailable_ReturnsAllErrors()
    {
        // Arrange
        for (int i = 0; i < 5; i++)
        {
            var error = new AppError { Title = $"Error {i}", Message = $"Message {i}", Type = ErrorType.General };
            _service.HandleError(error);
        }

        // Act
        var recent = _service.GetRecentErrors(10);

        // Assert
        Assert.Equal(5, recent.Count);
    }

    [Fact]
    public void GetRecentErrors_ReturnsReadOnlyList()
    {
        // Arrange
        var error = new AppError { Title = "Test", Message = "Test", Type = ErrorType.General };
        _service.HandleError(error);

        // Act
        var recent = _service.GetRecentErrors();

        // Assert
        Assert.IsAssignableFrom<IReadOnlyList<AppError>>(recent);
    }

    #endregion

    #region ClearErrorHistory Tests

    [Fact]
    public void ClearErrorHistory_RemovesAllErrors()
    {
        // Arrange
        var error = new AppError { Title = "Test", Message = "Test", Type = ErrorType.General };
        _service.HandleError(error);
        Assert.Single(_service.GetErrorHistory());

        // Act
        _service.ClearErrorHistory();

        // Assert
        Assert.Empty(_service.GetErrorHistory());
    }

    [Fact]
    public void ClearErrorHistory_WhenEmpty_DoesNotThrow()
    {
        // Act & Assert (should not throw)
        _service.ClearErrorHistory();
        Assert.Empty(_service.GetErrorHistory());
    }

    #endregion

    #region ExportErrorHistoryAsJson Tests

    [Fact]
    public void ExportErrorHistoryAsJson_ReturnsValidJson()
    {
        // Arrange
        var error = new AppError { Title = "Test", Message = "Test message", Type = ErrorType.General };
        _service.HandleError(error);

        // Act
        var json = _service.ExportErrorHistoryAsJson();

        // Assert
        Assert.NotNull(json);
        Assert.NotEmpty(json);
        Assert.Contains("Test", json);
    }

    [Fact]
    public void ExportErrorHistoryAsJson_WithMultipleErrors_IncludesAll()
    {
        // Arrange
        var error1 = new AppError { Title = "Error 1", Message = "Message 1", Type = ErrorType.General };
        var error2 = new AppError { Title = "Error 2", Message = "Message 2", Type = ErrorType.General };
        _service.HandleError(error1);
        _service.HandleError(error2);

        // Act
        var json = _service.ExportErrorHistoryAsJson();

        // Assert
        Assert.Contains("Error 1", json);
        Assert.Contains("Error 2", json);
    }

    [Fact]
    public void ExportErrorHistoryAsJson_WhenEmpty_ReturnsEmptyArray()
    {
        // Act
        var json = _service.ExportErrorHistoryAsJson();

        // Assert
        Assert.NotNull(json);
        Assert.Contains("[]", json);
    }

    #endregion

    #region AppError Properties Tests

    [Fact]
    public void AppError_HasRequiredProperties()
    {
        // Arrange & Act
        var error = new AppError
        {
            Title = "Test Title",
            Message = "Test Message",
            Type = ErrorType.General
        };

        // Assert
        Assert.NotNull(error);
        Assert.Equal("Test Title", error.Title);
        Assert.Equal("Test Message", error.Message);
        Assert.Equal(ErrorType.General, error.Type);
    }

    [Fact]
    public void AppError_HasTimestampDefaultValue()
    {
        // Arrange & Act
        var error = new AppError
        {
            Title = "Test",
            Message = "Test",
            Type = ErrorType.General
        };

        // Assert
        Assert.NotEqual(DateTime.MinValue, error.Timestamp);
        Assert.True(DateTime.UtcNow.Subtract(error.Timestamp).TotalSeconds < 5);
    }

    [Fact]
    public void AppError_CanHaveOptionalProperties()
    {
        // Arrange & Act
        var error = new AppError
        {
            Title = "Test",
            Message = "Test",
            Type = ErrorType.General,
            Details = "Some details",
            ErrorCode = "TEST_CODE",
            StackTrace = "Stack trace here",
            Context = new() { { "key", "value" } }
        };

        // Assert
        Assert.Equal("Some details", error.Details);
        Assert.Equal("TEST_CODE", error.ErrorCode);
        Assert.Equal("Stack trace here", error.StackTrace);
        Assert.NotNull(error.Context);
        Assert.Contains("key", error.Context.Keys);
    }

    #endregion

    #region ErrorType Enum Tests

    [Fact]
    public void ErrorType_HasAllRequiredValues()
    {
        // Arrange & Act & Assert
        Assert.True(Enum.IsDefined(typeof(ErrorType), ErrorType.Validation));
        Assert.True(Enum.IsDefined(typeof(ErrorType), ErrorType.Unauthorized));
        Assert.True(Enum.IsDefined(typeof(ErrorType), ErrorType.Forbidden));
        Assert.True(Enum.IsDefined(typeof(ErrorType), ErrorType.NotFound));
        Assert.True(Enum.IsDefined(typeof(ErrorType), ErrorType.ServerError));
        Assert.True(Enum.IsDefined(typeof(ErrorType), ErrorType.Network));
        Assert.True(Enum.IsDefined(typeof(ErrorType), ErrorType.Timeout));
        Assert.True(Enum.IsDefined(typeof(ErrorType), ErrorType.Offline));
        Assert.True(Enum.IsDefined(typeof(ErrorType), ErrorType.General));
    }

    #endregion
}







