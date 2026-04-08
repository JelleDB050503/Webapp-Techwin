# Quick Reference: Code Issues & Fixes

## Issue 1: Data Persistence (CRITICAL)

### Current Problem
```csharp
// AppState.cs - Data is only in memory
public sealed class AppState
{
    private readonly Dictionary<string, List<Photo>> _photos = [];  // Lost on refresh!
    public List<Worksite> Worksites { get; } = SeedData.CreateWorksites();
}
```

### Recommended Fix
Create a data service that persists to backend:
```csharp
public interface IWorksiteRepository
{
    Task<Worksite?> GetByIdAsync(string id);
    Task SaveAsync(Worksite worksite);
    Task DeleteAsync(string id);
}

// Register in Program.cs
builder.Services.AddScoped<IWorksiteRepository, WorksiteRepository>();
```

---

## Issue 2: Security - Client-Side PIN Hashing

### Current Problem (INSECURE)
```csharp
public string HashPin(string plainPin)
{
    using var sha256 = SHA256.Create();
    var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(plainPin));
    return Convert.ToBase64String(hashedBytes);  // ❌ Hash sent over network!
}
```

### Recommended Fix
Never hash on client:
```csharp
public sealed class AuthService
{
    public async Task<bool> LoginAsync(string userId, string plainPin)
    {
        // Send PIN over HTTPS (not the hash!)
        var request = new { userId, pin = plainPin };
        var response = await _http.PostAsJsonAsync("/api/auth/login", request);
        
        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsAsync<LoginResponse>();
            // Store JWT token securely
            await _storage.SetAsync("auth-token", content.Token);
            return true;
        }
        return false;
    }
}
```

---

## Issue 3: Null Checking & Validation

### Current Problem
```csharp
public void UpdateItemStatus(string worksiteId, string itemId, ItemStatus status, string? remark, List<string>? photos)
{
    var worksite = GetWorksite(worksiteId);
    var item = worksite?.Items.FirstOrDefault(i => i.Id == itemId);  // Silent failure!
    if (item is null)
    {
        return;  // No error thrown
    }
    // ... continues
}
```

### Better Approach
```csharp
public void UpdateItemStatus(string worksiteId, string itemId, ItemStatus status, string? remark, List<string>? photos)
{
    if (string.IsNullOrWhiteSpace(worksiteId))
        throw new ArgumentException("Worksite ID required", nameof(worksiteId));
    if (string.IsNullOrWhiteSpace(itemId))
        throw new ArgumentException("Item ID required", nameof(itemId));

    var worksite = GetWorksite(worksiteId) 
        ?? throw new InvalidOperationException($"Worksite '{worksiteId}' not found");
    var item = worksite.Items.FirstOrDefault(i => i.Id == itemId)
        ?? throw new InvalidOperationException($"Item '{itemId}' not found in worksite");

    item.Status = status;
    item.Remark = remark;
    if (photos is not null && photos.Count > 0)
    {
        item.Photos = photos;
    }
}
```

---

## Issue 4: Authorization (MISSING)

### Current Problem
```csharp
@page "/dashboard"
@using JoRPA.Blazor.Models
@using JoRPA.Blazor.Services

// No authorization check!
// Anyone can access any page
<section class="screen app-screen">
    <h1>Dashboard</h1>
</section>
```

### Recommended Fix
```csharp
@page "/dashboard"
@using JoRPA.Blazor.Models
@using Microsoft.AspNetCore.Components.Authorization

@attribute [Authorize(Roles = "Installer,TeamLeader")]  // Enforce roles!

@inject AuthenticationStateProvider AuthState

@if (isAuthorized)
{
    <section class="screen app-screen">
        <h1>Dashboard</h1>
    </section>
}
else
{
    <p>You don't have permission to access this page.</p>
}

@code {
    private bool isAuthorized;

    protected override async Task OnInitializedAsync()
    {
        var authState = await AuthState.GetAuthenticationStateAsync();
        isAuthorized = authState.User.IsInRole("Installer") || 
                       authState.User.IsInRole("TeamLeader");
    }
}
```

---

## Issue 5: Photo Storage (MEMORY INEFFICIENT)

### Current Problem
```csharp
public sealed class AppState
{
    private readonly Dictionary<string, List<Photo>> _photos = [];
    
    public void AddPhoto(string worksiteId, string itemId, string base64ImageData)
    {
        var key = $"{worksiteId}_{itemId}";
        if (!_photos.ContainsKey(key))
            _photos[key] = [];
        
        _photos[key].Add(new Photo
        {
            // Storing massive base64 strings in memory!
            ImageData = base64ImageData  // Could be 5-10MB per image
        });
    }
}
```

### Recommended Fix
Upload to cloud storage:
```csharp
public interface IPhotoService
{
    Task<string> UploadPhotoAsync(string worksiteId, string itemId, Stream imageStream);
    Task<Stream> DownloadPhotoAsync(string photoId);
    Task DeletePhotoAsync(string photoId);
}

public class AzurePhotoService : IPhotoService
{
    private readonly BlobContainerClient _containerClient;
    
    public async Task<string> UploadPhotoAsync(string worksiteId, string itemId, Stream imageStream)
    {
        var fileName = $"photos/{worksiteId}/{itemId}/{Guid.NewGuid()}.jpg";
        var blobClient = _containerClient.GetBlobClient(fileName);
        await blobClient.UploadAsync(imageStream, overwrite: true);
        return blobClient.Uri.ToString();
    }
}

// Register in Program.cs
builder.Services.AddScoped<IPhotoService, AzurePhotoService>();
```

---

## Issue 6: Magic Strings & Configuration

### Current Problem
```csharp
public sealed class HttpClientFactory
{
    public const int DefaultTimeoutSeconds = 30;      // ✓ Good
    public const int MaxRetries = 3;                  // ✓ Good
    public const int RetryDelayMilliseconds = 1000;   // ✓ Good
}

public sealed class AuthService
{
    private readonly string _apiUrl = "https://api.jorpa.internal/api";  // ❌ Hardcoded!
}
```

### Better Approach
```csharp
// appsettings.json
{
  "ApiSettings": {
    "BaseUrl": "https://api.jorpa.internal",
    "ApiPath": "/api",
    "Timeout": 30,
    "MaxRetries": 3
  }
}

// AuthService.cs
public sealed class AuthService
{
    private readonly HttpClient _http;
    private readonly IConfiguration _config;
    
    public AuthService(HttpClient http, IConfiguration config)
    {
        _http = http;
        _config = config;
        var apiUrl = config["ApiSettings:BaseUrl"];
        _http.BaseAddress = new Uri(apiUrl);
    }
}

// Program.cs
builder.Services.AddScoped<AuthService>();
```

---

## Issue 7: No Input Validation

### Current Problem
```csharp
public void AddNote(string worksiteId, string text, string author, bool isFollowUp, string? assignedTo)
{
    var worksite = GetWorksite(worksiteId);
    if (worksite is null)
        return;
    
    worksite.Notes.Add(new Note
    {
        Id = $"n-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}",
        Text = text,  // ❌ No validation - could be empty!
        Author = author,  // ❌ No validation
        // ...
    });
}
```

### Better Approach
```csharp
public void AddNote(string worksiteId, string text, string author, bool isFollowUp, string? assignedTo)
{
    if (string.IsNullOrWhiteSpace(worksiteId))
        throw new ArgumentException("Worksite ID required");
    if (string.IsNullOrWhiteSpace(text) || text.Length < 3)
        throw new ArgumentException("Note must be at least 3 characters");
    if (string.IsNullOrWhiteSpace(author))
        throw new ArgumentException("Author name required");
    if (isFollowUp && string.IsNullOrWhiteSpace(assignedTo))
        throw new ArgumentException("Follow-up must be assigned to someone");
    
    var worksite = GetWorksite(worksiteId) 
        ?? throw new InvalidOperationException($"Worksite not found");
    
    worksite.Notes.Add(new Note
    {
        Id = $"n-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}",
        Text = text.Trim(),
        Author = author.Trim(),
        IsFollowUp = isFollowUp,
        CreatedAt = DateTime.Now.ToString("HH:mm"),
        AssignedTo = isFollowUp ? assignedTo?.Trim() : null
    });
}
```

---

## Issue 8: No Logging

### Current Problem
Errors are shown to user but not logged for debugging:
```csharp
public void HandleError(AppError error)
{
    _errorHistory.Add(error);
    OnErrorOccurred?.Invoke(error);
    ShowErrorNotification(error);
    // Only console.WriteLine in DEBUG
}
```

### Add Serilog
```powershell
dotnet add package Serilog
dotnet add package Serilog.Sinks.File
```

```csharp
// Program.cs
using Serilog;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.BrowserConsole()
    .WriteTo.File("logs/app.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Services.AddLogging(cfg => cfg.AddSerilog(Log.Logger));

// Use in ErrorService
public sealed class ErrorService
{
    private readonly ILogger<ErrorService> _logger;
    
    public ErrorService(NotificationService notificationService, 
                       LocalizationService localizationService,
                       ILogger<ErrorService> logger)
    {
        _logger = logger;
    }
    
    public void HandleError(AppError error)
    {
        _errorHistory.Add(error);
        _logger.LogError("Error occurred: {Type} - {Message}", error.Type, error.Message);
        OnErrorOccurred?.Invoke(error);
        ShowErrorNotification(error);
    }
}
```

---

## Testing - Quick Win

Add 48 AppState tests:

```powershell
# Run existing tests
dotnet test

# Add BUnit for component tests
dotnet add package bunit
dotnet add package bunit.xunit
```

See CODE_ANALYSIS_AND_SUGGESTIONS.md for complete AppStateTests.cs code sample.

---

## Summary of Fixes by Priority

| Priority | Issue | Impact | Effort |
|----------|-------|--------|--------|
| 🔴 P0 | Data Persistence | Critical | High |
| 🔴 P0 | Authentication | Security | High |
| 🔴 P1 | Authorization | Security | Medium |
| 🔴 P1 | Testing | Quality | Medium |
| 🟡 P2 | Photo Storage | Performance | Medium |
| 🟡 P2 | Logging | Operations | Low |
| 🟡 P3 | Validation | Quality | Medium |
| 🟡 P3 | Configuration | Maintainability | Low |

