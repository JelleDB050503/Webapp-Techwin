namespace JoRPA.Blazor.Services.Interfaces;

/// <summary>
/// Interface for error handling service - enables mocking in tests
/// </summary>
public interface IErrorService
{
    /// <summary>
    /// Event fired when an error occurs
    /// </summary>
    event Action<AppError>? OnErrorOccurred;

    /// <summary>
    /// Handle and display an error
    /// </summary>
    void HandleError(AppError error);

    /// <summary>
    /// Get all errors from history
    /// </summary>
    IReadOnlyList<AppError> GetErrorHistory();

    /// <summary>
    /// Get recent errors
    /// </summary>
    IReadOnlyList<AppError> GetRecentErrors(int count = 10);

    /// <summary>
    /// Clear error history
    /// </summary>
    void ClearErrorHistory();

    /// <summary>
    /// Create an exception-based error
    /// </summary>
    AppError CreateExceptionError(Exception ex, string? customMessage = null);

    /// <summary>
    /// Create an HTTP response error
    /// </summary>
    AppError CreateHttpError(HttpResponseMessage response, string? context = null);

    /// <summary>
    /// Create a validation error
    /// </summary>
    AppError CreateValidationError(string fieldName, string? customMessage = null);

    /// <summary>
    /// Create a timeout error
    /// </summary>
    AppError CreateTimeoutError(string? customMessage = null);

    /// <summary>
    /// Create an offline error
    /// </summary>
    AppError CreateOfflineError();

    /// <summary>
    /// Export error history as JSON
    /// </summary>
    string ExportErrorHistoryAsJson();
}
