# Error Handling System Documentation

## Overzicht

Het error handling systeem biedt **gestructureerde, meertalige foutafhandeling** throughout de hele applicatie met:

- ✅ Gecentraliseerde error service
- ✅ Meertalige error messages (EN, FR, NL)
- ✅ Retry logic met exponential backoff
- ✅ Error pages (404, 500, offline)
- ✅ In-page error banners
- ✅ Error logging & history tracking
- ✅ HTTP timeout handling

---

## Architecture

### Services

#### 1. **ErrorService** (`Services/ErrorService.cs`)
Centraal error management service.

**Key Methods:**
```csharp
// Handle error en toon aan gebruiker
void HandleError(AppError error);

// Create errors van verschillende bronnen
AppError CreateHttpError(HttpResponseMessage response);
AppError CreateExceptionError(Exception ex);
AppError CreateValidationError(string fieldName);
AppError CreateOfflineError();
AppError CreateTimeoutError();

// Error history
IReadOnlyList<AppError> GetErrorHistory();
IReadOnlyList<AppError> GetRecentErrors(int count);
void ClearErrorHistory();
string ExportErrorHistoryAsJson(); // For debugging
```

**Events:**
```csharp
event Action<AppError>? OnErrorOccurred; // Subscribe voor error notifications
```

#### 2. **HttpClientFactory** (`Services/HttpClientFactory.cs`)
Managed HTTP requests met retry logic.

**Key Methods:**
```csharp
Task<HttpResponseMessage?> GetWithRetryAsync(string url, int maxRetries = 3);
Task<HttpResponseMessage?> PostWithRetryAsync(string url, HttpContent content);
Task<HttpResponseMessage?> DeleteWithRetryAsync(string url);
Task<HttpResponseMessage?> PatchWithRetryAsync(string url, HttpContent content);
```

**Features:**
- Automatic retry met exponential backoff
- Timeout handling (default: 30 sec)
- Error logging via ErrorService

#### 3. **HttpClientExtensions** (`Services/HttpClientExtensions.cs`)
Extension methods voor safe HTTP calls.

```csharp
Task<T?> SafeGetAsync<T>(url, errorService);
Task<T?> SafePostAsync<T>(url, content, errorService);
Task<bool> SafeDeleteAsync(url, errorService);
Task<T?> SafePatchAsync<T>(url, content, errorService);
```

---

## Usage Examples

### Example 1: Basis Error Handling in Component

```razor
@page "/example"
@inject ErrorService ErrorService
@inject LocalizationService L10n
@inject NavigationManager Nav

<section class="screen">
    @if (hasError)
    {
        <div class="error-banner">
            <div class="error-content">
                <span class="error-icon">⚠️</span>
                <div>
                    <h3>@errorTitle</h3>
                    <p>@errorMessage</p>
                </div>
            </div>
            <button @onclick="ClearError">Dismiss</button>
        </div>
    }

    @if (isLoading)
    {
        <p>Loading...</p>
    }
    else
    {
        <!-- Your content here -->
    }
</section>

@code {
    private bool isLoading = false;
    private bool hasError = false;
    private string errorTitle = string.Empty;
    private string errorMessage = string.Empty;

    protected override async Task OnInitializedAsync()
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        try
        {
            isLoading = true;
            hasError = false;

            // Your API call here
            var result = await SomeApiCall();
            
            // Process result
        }
        catch (HttpRequestException ex)
        {
            var error = ErrorService.CreateExceptionError(ex, "Failed to load data");
            ErrorService.HandleError(error);
            SetError(error.Title, error.Message);
        }
        catch (Exception ex)
        {
            var error = ErrorService.CreateExceptionError(ex);
            ErrorService.HandleError(error);
            SetError(error.Title, error.Message);
        }
        finally
        {
            isLoading = false;
            StateHasChanged();
        }
    }

    private void SetError(string title, string message)
    {
        hasError = true;
        errorTitle = title;
        errorMessage = message;
        StateHasChanged();
    }

    private void ClearError()
    {
        hasError = false;
        StateHasChanged();
    }
}
```

### Example 2: HTTP Call met HttpClientFactory

```csharp
@inject HttpClientFactory HttpClientFactory
@inject ErrorService ErrorService

// In your method:
var response = await HttpClientFactory.GetWithRetryAsync("/api/worksites");

if (response == null)
{
    // Error was already handled by HttpClientFactory
    return;
}

if (!response.IsSuccessStatusCode)
{
    var error = ErrorService.CreateHttpError(response);
    ErrorService.HandleError(error);
    return;
}

var data = await response.Content.ReadAsAsync<List<Worksite>>();
```

### Example 3: Validation Error

```csharp
// Validate input
if (string.IsNullOrEmpty(pin))
{
    var error = ErrorService.CreateValidationError("PIN");
    ErrorService.HandleError(error);
    return;
}

// PIN will be validated, error message comes from LocalizationService
```

### Example 4: Subscribe to ErrorService Events

```csharp
@code {
    private ErrorService? _errorService;

    protected override void OnInitialized()
    {
        _errorService?.OnErrorOccurred += HandleError;
    }

    private void HandleError(AppError error)
    {
        // React to error programmatically
        if (error.Type == ErrorType.Offline)
        {
            // Show offline UI
        }
    }

    void IDisposable.Dispose()
    {
        _errorService?.OnErrorOccurred -= HandleError;
    }
}
```

---

## Error Types

```csharp
public enum ErrorType
{
    Validation,    // Input validation errors
    Unauthorized,  // 401 - Authentication required
    Forbidden,     // 403 - No permission
    NotFound,      // 404 - Resource not found
    ServerError,   // 5xx - Server error
    Network,       // Network connectivity issues
    Timeout,       // Request timeout
    Offline,       // Application is offline
    General        // Generic/unclassified error
}
```

---

## Error Pages

### 404 - Page Not Found
**Route:** `/404`
- Friendly error message
- Links to home
- Multilingual

### 500 - Server Error
**Route:** `/error`
- Error description
- Retry button
- Support contact link

### Offline
**Route:** `/offline`
- Offline status indicator
- Tips for offline mode
- Continue working button

---

## Localization Keys

Error messages zijn gelokaliseerd in `LocalizationService.cs`. Beschikbare keys:

```
Error.Title
Error.Generic
Error.NotFound
Error.Unauthorized
Error.Forbidden
Error.ServerError
Error.Timeout
Error.Offline
Error.OfflineWorking
Error.ValidationError
Error.InvalidInput
Error.NetworkError
Error.ApiError
Error.PinMismatch
Error.PinRequired
Error.PinInvalid
Error.PinIncorrect
Error.PinLocked
Error.RoleRequired
Error.UserNotSelected
Error.WorksiteNotFound
Error.ItemNotFound
Error.NoteNotSaved
Error.PhotoUploadFailed
Error.FormSaveFailed
Error.LoadingFailed
Error.DeletionFailed
Error.RetryButton
Error.GoHome
Error.GoBack
Error.ContactSupport
```

---

## CSS Classes

### Error Banner (in-page)
```html
<div class="error-banner">
    <div class="error-content">
        <span class="error-icon">⚠️</span>
        <div>
            <h3>Error Title</h3>
            <p>Error message</p>
        </div>
        <button class="close-btn">✕</button>
    </div>
    <button class="retry-btn">Retry</button>
</div>
```

### Error Screen (full page)
```html
<section class="screen error-screen">
    <div class="error-container">
        <div class="error-code">404</div>
        <h1>Error Title</h1>
        <p class="error-message">Message</p>
        <div class="error-actions">
            <!-- Buttons -->
        </div>
    </div>
</section>
```

### Offline Screen
```html
<section class="screen error-screen offline-screen">
    <div class="offline-container">
        <!-- Content -->
    </div>
</section>
```

---

## Best Practices

### 1. **Always Handle Async Errors**
```csharp
// ✅ GOOD
try
{
    var result = await LoadDataAsync();
}
catch (Exception ex)
{
    var error = ErrorService.CreateExceptionError(ex);
    ErrorService.HandleError(error);
}

// ❌ BAD
var result = await LoadDataAsync(); // What if it fails?
```

### 2. **Use Specific Error Messages**
```csharp
// ✅ GOOD
var error = ErrorService.CreateHttpError(response, "Failed to load worksites");

// ❌ BAD
var error = ErrorService.CreateHttpError(response); // Generic message
```

### 3. **Retry Transient Errors Only**
```csharp
// Use HttpClientFactory for network calls that should retry
var response = await HttpClientFactory.GetWithRetryAsync(url);

// Don't retry validation errors (4xx)
```

### 4. **Show User-Friendly Messages**
```csharp
// ✅ GOOD - Uses localized messages
var error = ErrorService.CreateExceptionError(ex, L10n.GetString("Error.LoadingFailed"));

// ❌ BAD - Shows technical details to user
var error = ErrorService.CreateExceptionError(ex, ex.StackTrace);
```

### 5. **Clear Errors When Action Succeeds**
```csharp
private async Task SaveAsync()
{
    try
    {
        hasError = false;
        await DoSave();
        NotificationService.ShowSuccess("Saved!");
    }
    catch (Exception ex)
    {
        SetError("Save Failed", "...");
    }
}
```

---

## Configuration

### Timeout
In `HttpClientFactory.cs`:
```csharp
public const int DefaultTimeoutSeconds = 30;
```

### Retry Count
In `HttpClientFactory.cs`:
```csharp
public const int MaxRetries = 3;
```

### Retry Delay
In `HttpClientFactory.cs`:
```csharp
public const int RetryDelayMilliseconds = 1000;
```

---

## Debugging

### View Error History
```csharp
var history = ErrorService.GetErrorHistory();
var recentErrors = ErrorService.GetRecentErrors(10);
var json = ErrorService.ExportErrorHistoryAsJson();
```

### Manual Error Testing
```csharp
// Create test error
var error = new AppError
{
    Title = "Test Error",
    Message = "This is a test",
    Type = ErrorType.General
};
ErrorService.HandleError(error);
```

---

## Migration Guide

### Old Code (Without Error Service)
```csharp
try
{
    var response = await _http.GetAsync("/api/data");
    // No error handling
}
catch { }
```

### New Code (With Error Service)
```csharp
try
{
    var response = await HttpClientFactory.GetWithRetryAsync("/api/data");
    if (response == null) return; // Already handled
    if (!response.IsSuccessStatusCode)
    {
        var error = ErrorService.CreateHttpError(response);
        ErrorService.HandleError(error);
        return;
    }
}
catch (Exception ex)
{
    var error = ErrorService.CreateExceptionError(ex);
    ErrorService.HandleError(error);
}
```

---

## Summary

Het error handling system biedt:
✅ Centralized error management  
✅ Multilingual support  
✅ Retry logic  
✅ User-friendly messages  
✅ Error tracking & debugging  
✅ Consistent UI across app  
✅ Offline support  

**Start using it today!** 🚀

