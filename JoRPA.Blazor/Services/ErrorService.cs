using System.Net;

namespace JoRPA.Blazor.Services;

using JoRPA.Blazor.Services.Interfaces;

/// <summary>
/// Gestructureerde error informatie met context
/// </summary>
public sealed class AppError
{
    public required string Title { get; init; }
    public required string Message { get; init; }
    public string? Details { get; init; }
    public ErrorType Type { get; init; }
    public string? ErrorCode { get; init; }
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;
    public string? StackTrace { get; init; }
    public Dictionary<string, object>? Context { get; init; }
}

/// <summary>
/// Error type classificatie
/// </summary>
public enum ErrorType
{
    /// <summary>Validatiefouten in input</summary>
    Validation,
    /// <summary>Autorisatiefouten (401 Unauthorized)</summary>
    Unauthorized,
    /// <summary>Machtigingsfouten (403 Forbidden)</summary>
    Forbidden,
    /// <summary>Resource niet gevonden (404)</summary>
    NotFound,
    /// <summary>Serverfout (5xx)</summary>
    ServerError,
    /// <summary>Netwerkfout</summary>
    Network,
    /// <summary>Timeout fout</summary>
    Timeout,
    /// <summary>Offline status</summary>
    Offline,
    /// <summary>Algemene applicatiefout</summary>
    General
}

/// <summary>
/// Gecentraliseerde error handling service
/// Beheert error logging, display, en recovery
/// </summary>
public class ErrorService : IErrorService
{
    /// <summary>
    /// Maximum number of errors to keep in history
    /// Prevents unbounded memory growth from long-running sessions
    /// </summary>
    private const int MAX_ERROR_HISTORY = 100;

    private readonly NotificationService _notificationService;
    private readonly LocalizationService _localizationService;
    private readonly List<AppError> _errorHistory = [];

    public event Action<AppError>? OnErrorOccurred;

    public ErrorService(NotificationService notificationService, LocalizationService localizationService)
    {
        _notificationService = notificationService;
        _localizationService = localizationService;
    }

    /// <summary>
    /// Registreert een error en toont deze aan de gebruiker
    /// </summary>
    public void HandleError(AppError error)
    {
        // Log naar history
        _errorHistory.Add(error);

        // Begrens history grootte
        if (_errorHistory.Count > MAX_ERROR_HISTORY)
        {
            _errorHistory.RemoveAt(0);
        }

        // Trigger event
        OnErrorOccurred?.Invoke(error);

        // Toon notification
        ShowErrorNotification(error);

        // Console logging in development
        LogToConsole(error);
    }

    /// <summary>
    /// Maak een error van een HttpResponseMessage
    /// </summary>
    public AppError CreateHttpError(HttpResponseMessage response, string? customMessage = null)
    {
        var message = customMessage ?? GetHttpErrorMessage(response.StatusCode);
        var errorType = GetErrorTypeFromStatusCode(response.StatusCode);

        return new AppError
        {
            Title = _localizationService.GetString("Error.Title"),
            Message = message,
            Type = errorType,
            ErrorCode = ((int)response.StatusCode).ToString(),
            Details = response.ReasonPhrase,
            Context = new()
            {
                { "StatusCode", (int)response.StatusCode },
                { "ReasonPhrase", response.ReasonPhrase ?? "Unknown" },
                { "Timestamp", DateTime.UtcNow.ToString("O") }
            }
        };
    }

    /// <summary>
    /// Maak een error van een exception
    /// </summary>
    public AppError CreateExceptionError(Exception ex, string? customMessage = null)
    {
        var message = customMessage ?? _localizationService.GetString("Error.Generic");

        return new AppError
        {
            Title = _localizationService.GetString("Error.Title"),
            Message = message,
            Type = DetermineErrorType(ex),
            Details = ex.Message,
            StackTrace = ex.StackTrace,
            ErrorCode = ex.GetType().Name,
            Context = new()
            {
                { "ExceptionType", ex.GetType().Name },
                { "ExceptionMessage", ex.Message },
                { "Timestamp", DateTime.UtcNow.ToString("O") }
            }
        };
    }

    /// <summary>
    /// Maak een validatiefout
    /// </summary>
    public AppError CreateValidationError(string fieldName, string? customMessage = null)
    {
        var message = customMessage ?? _localizationService.GetString("Error.ValidationError");

        return new AppError
        {
            Title = _localizationService.GetString("Error.Title"),
            Message = message,
            Type = ErrorType.Validation,
            ErrorCode = "VALIDATION",
            Context = new()
            {
                { "FieldName", fieldName },
                { "Timestamp", DateTime.UtcNow.ToString("O") }
            }
        };
    }

    /// <summary>
    /// Maak een offline error
    /// </summary>
    public AppError CreateOfflineError()
    {
        return new AppError
        {
            Title = _localizationService.GetString("Error.Title"),
            Message = _localizationService.GetString("Error.Offline"),
            Type = ErrorType.Offline,
            ErrorCode = "OFFLINE",
            Context = new()
            {
                { "Timestamp", DateTime.UtcNow.ToString("O") }
            }
        };
    }

    /// <summary>
    /// Maak een timeout error
    /// </summary>
    public AppError CreateTimeoutError(string? customMessage = null)
    {
        var message = customMessage ?? _localizationService.GetString("Error.Timeout");

        return new AppError
        {
            Title = _localizationService.GetString("Error.Title"),
            Message = message,
            Type = ErrorType.Timeout,
            ErrorCode = "TIMEOUT",
            Context = new()
            {
                { "Timestamp", DateTime.UtcNow.ToString("O") }
            }
        };
    }

    /// <summary>
    /// Haalt error geschiedenis op
    /// </summary>
    public IReadOnlyList<AppError> GetErrorHistory() => _errorHistory.AsReadOnly();

    /// <summary>
    /// Haalt recente errors op (laatste X fouten)
    /// </summary>
    public IReadOnlyList<AppError> GetRecentErrors(int count = 10)
        => _errorHistory.TakeLast(count).ToList().AsReadOnly();

    /// <summary>
    /// Wist error geschiedenis
    /// </summary>
    public void ClearErrorHistory() => _errorHistory.Clear();

    /// <summary>
    /// Exporteert error geschiedenis als JSON (voor debugging)
    /// </summary>
    public string ExportErrorHistoryAsJson()
    {
        try
        {
            return System.Text.Json.JsonSerializer.Serialize(_errorHistory, new System.Text.Json.JsonSerializerOptions { WriteIndented = true });
        }
        catch
        {
            return "[]";
        }
    }

    // === PRIVATE HELPERS ===

   private void ShowErrorNotification(AppError error)
    {
        switch (error.Type)
        {
            case ErrorType.Validation:

                _notificationService.ShowWarning(error.Message);
                break;
            case ErrorType.Offline:
                _notificationService.ShowInfo(error.Message);
                break;
            default:
                _notificationService.ShowError(error.Message, 5000);
                break;
        }
    }

    private void LogToConsole(AppError error)
    {
#if DEBUG
        Console.WriteLine($"[{error.Type}] {error.Title}: {error.Message}");
        if (!string.IsNullOrEmpty(error.Details))
            Console.WriteLine($"Details: {error.Details}");
        if (!string.IsNullOrEmpty(error.StackTrace))
            Console.WriteLine($"Stack: {error.StackTrace}");
#endif
    }

    private string GetHttpErrorMessage(HttpStatusCode statusCode)
    {
        return statusCode switch
        {
            HttpStatusCode.BadRequest => _localizationService.GetString("Error.InvalidInput"),
            HttpStatusCode.Unauthorized => _localizationService.GetString("Error.Unauthorized"),
            HttpStatusCode.Forbidden => _localizationService.GetString("Error.Forbidden"),
            HttpStatusCode.NotFound => _localizationService.GetString("Error.NotFound"),
            HttpStatusCode.RequestTimeout => _localizationService.GetString("Error.Timeout"),
            HttpStatusCode.InternalServerError => _localizationService.GetString("Error.ServerError"),
            HttpStatusCode.ServiceUnavailable => _localizationService.GetString("Error.ServerError"),
            HttpStatusCode.GatewayTimeout => _localizationService.GetString("Error.Timeout"),
            _ when (int)statusCode >= 500 => _localizationService.GetString("Error.ServerError"),
            _ when (int)statusCode >= 400 => _localizationService.GetString("Error.Generic"),
            _ => _localizationService.GetString("Error.Generic")
        };
    }

    private ErrorType GetErrorTypeFromStatusCode(HttpStatusCode statusCode)
    {
        return statusCode switch
        {
            HttpStatusCode.BadRequest => ErrorType.Validation,
            HttpStatusCode.Unauthorized => ErrorType.Unauthorized,
            HttpStatusCode.Forbidden => ErrorType.Forbidden,
            HttpStatusCode.NotFound => ErrorType.NotFound,
            HttpStatusCode.RequestTimeout => ErrorType.Timeout,
            HttpStatusCode.InternalServerError => ErrorType.ServerError,
            HttpStatusCode.ServiceUnavailable => ErrorType.ServerError,
            HttpStatusCode.GatewayTimeout => ErrorType.Timeout,
            _ when (int)statusCode >= 500 => ErrorType.ServerError,
            _ => ErrorType.General
        };
    }

    private ErrorType DetermineErrorType(Exception ex)
    {
        return ex switch
        {
            HttpRequestException => ErrorType.Network,
            TaskCanceledException => ErrorType.Timeout,
            OperationCanceledException => ErrorType.Timeout,
            ArgumentException => ErrorType.Validation,
            InvalidOperationException => ErrorType.General,
            _ => ErrorType.General
        };
    }
}

