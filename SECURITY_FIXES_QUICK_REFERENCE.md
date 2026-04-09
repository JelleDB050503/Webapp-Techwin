# Security Fixes - Quick Reference

## High Priority Fixes (Do First)

### 1. Remove Hardcoded API URL from AppConstants.cs

**Current (❌ INSECURE):**
```csharp
public static class ApiConfig
{
    public const string BASE_URL = "https://api.jorpa.internal/api";  // ❌ DELETE THIS LINE
    public const int REQUEST_TIMEOUT_SECONDS = 30;
    public const int MAX_RETRIES = 3;
    public const int RETRY_DELAY_MS = 1000;
}
```

**Fixed (✅ SECURE):**
```csharp
public static class ApiConfig
{
    // Use configuration from appsettings.json instead
    // BASE_URL is already configured in ODataService and AuthService
    public const int REQUEST_TIMEOUT_SECONDS = 30;
    public const int MAX_RETRIES = 3;
    public const int RETRY_DELAY_MS = 1000;
}
```

**Implementation:** Just delete line 108

---

### 2. Fix AuthService Hardcoded Fallback URL

**Current (❌ INSECURE):**
```csharp
private string GetApiUrl()
{
    // Try to get from configuration first
    if (_config != null)
    {
        var baseUrl = _config["ApiSettings:BaseUrl"];
        if (!string.IsNullOrEmpty(baseUrl))
            return baseUrl;
    }

    // Fallback to environment-based default
    return "https://api.jorpa.internal";  // ❌ REMOVE THIS HARDCODED VALUE
}
```

**Fixed (✅ SECURE) - Option 1 (Strict):**
```csharp
private string GetApiUrl()
{
    if (_config == null)
        throw new InvalidOperationException("Configuration not provided to AuthService");
    
    var baseUrl = _config["ApiSettings:BaseUrl"];
    if (string.IsNullOrEmpty(baseUrl))
        throw new InvalidOperationException("ApiSettings:BaseUrl must be configured");
    
    return baseUrl;
}
```

**Fixed (✅ SECURE) - Option 2 (Development-friendly):**
```csharp
private string GetApiUrl()
{
    // Try to get from configuration first
    if (_config != null)
    {
        var baseUrl = _config["ApiSettings:BaseUrl"];
        if (!string.IsNullOrEmpty(baseUrl))
            return baseUrl;
    }

#if DEBUG
    // Development fallback - use localhost
    return "http://localhost:8000";
#else
    // Production must have configuration
    throw new InvalidOperationException("ApiSettings:BaseUrl is required in production");
#endif
}
```

**Recommendation:** Use Option 2 for better dev/prod handling

---

### 3. Fix launchSettings.json - Use HTTPS

**Current (❌ NOT SECURE):**
```json
{
  "profiles": {
    "http": {
      "commandName": "Project",
      "applicationUrl": "http://localhost:5056",
      ...
    },
    "https": {
      "commandName": "Project",
      "applicationUrl": "https://localhost:7120;http://localhost:5056",
      ...
    }
  }
}
```

**Fixed (✅ SECURE):**
```json
{
  "profiles": {
    "https": {
      "commandName": "Project",
      "dotnetRunMessages": true,
      "launchBrowser": true,
      "inspectUri": "{wsProtocol}://{url.hostname}:{url.port}/_framework/debug/ws-proxy?browser={browserInspectUri}",
      "applicationUrl": "https://localhost:7120",
      "environmentVariables": {
        "ASPNETCORE_ENVIRONMENT": "Development"
      }
    }
  }
}
```

**Steps:**
1. Remove the "http" profile entirely
2. Update the "https" profile to use only HTTPS URL
3. Certificate will auto-generate for localhost

---

### 4. Implement Session Timeout

**Add to AppState.cs:**

```csharp
/// <summary>
/// Session timeout duration in minutes
/// </summary>
private const int SESSION_TIMEOUT_MINUTES = 15;

/// <summary>
/// Last time user activity was recorded
/// </summary>
private DateTime _lastActivityTime = DateTime.UtcNow;

/// <summary>
/// Update activity timestamp (call on every user action)
/// </summary>
public void UpdateActivityTime()
{
    lock (_cacheLock)
    {
        _lastActivityTime = DateTime.UtcNow;
    }
}

/// <summary>
/// Check if session has expired
/// </summary>
public bool IsSessionExpired()
{
    lock (_cacheLock)
    {
        var elapsed = (DateTime.UtcNow - _lastActivityTime).TotalMinutes;
        return elapsed > SESSION_TIMEOUT_MINUTES;
    }
}
```

**Add to MainLayout.razor** (to monitor activity):
```razor
@code {
    [Inject] AppState State { get; set; } = null!;
    [Inject] NavigationManager Nav { get; set; } = null!;
    
    protected override async Task OnInitializedAsync()
    {
        // Check session every 5 minutes
        _ = Task.Run(async () =>
        {
            while (true)
            {
                await Task.Delay(TimeSpan.FromMinutes(5));
                
                if (State.CurrentUser != null && State.IsSessionExpired())
                {
                    State.Logout();
                    await InvokeAsync(() => Nav.NavigateTo("/", true));
                }
            }
        });
    }
    
    private void OnUserActivity()
    {
        State.UpdateActivityTime();
    }
}
```

---

### 5. Add Photo Size Limit

**Add to AppState.cs:**

```csharp
/// <summary>
/// Maximum photo size in MB (5 MB)
/// </summary>
private const int MAX_PHOTO_SIZE_MB = 5;
private const int MAX_PHOTO_SIZE_BYTES = MAX_PHOTO_SIZE_MB * 1024 * 1024;

/// <summary>
/// Voegt foto toe aan werkplaats-item met size validation
/// Key format: "worksiteId|itemId"
/// </summary>
public void AddPhoto(string worksiteId, string itemId, string imageData)
{
    // Validate size
    if (imageData.Length > MAX_PHOTO_SIZE_BYTES)
    {
        throw new InvalidOperationException(
            $"Photo too large. Maximum size: {MAX_PHOTO_SIZE_MB}MB, " +
            $"Actual size: {Math.Round(imageData.Length / (1024.0 * 1024), 2)}MB");
    }

    lock (_cacheLock)
    {
        var key = $"{worksiteId}|{itemId}";
        if (!_photos.ContainsKey(key))
        {
            _photos[key] = [];
        }
        
        _photos[key].Add(new Photo
        {
            Id = Guid.NewGuid().ToString(),
            WorksiteId = worksiteId,
            ItemId = itemId,
            FileName = $"photo_{DateTime.Now:yyyyMMdd_HHmmss}.png",
            ContentType = "image/png",
            FileSize = imageData.Length,
            CreatedAt = DateTime.Now,
            ImageData = imageData
        });
    }
}
```

---

## Medium Priority Fixes (This Sprint)

### 6. Create Environment-Specific Configuration

**Create file: `JoRPA.Blazor/wwwroot/appsettings.Development.json`**
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug",
      "Microsoft.AspNetCore": "Information"
    }
  },
  "ApiSettings": {
    "BaseUrl": "https://localhost:8000",
    "ODataRoot": "OData",
    "Timeout": 30,
    "MaxRetries": 3,
    "EnableLogging": true
  }
}
```

**Create file: `JoRPA.Blazor/wwwroot/appsettings.Production.json`**
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "ApiSettings": {
    "BaseUrl": "https://api.jorpa.internal",
    "ODataRoot": "OData",
    "Timeout": 30,
    "MaxRetries": 3,
    "EnableLogging": false
  }
}
```

**Update: `Program.cs`** (to load environment-specific config):
```csharp
var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Load environment-specific configuration
var environment = builder.HostEnvironment.Environment;
var configPath = $"appsettings.{environment}.json";
builder.Configuration.AddJsonFile(configPath, optional: false, reloadOnChange: true);

// ... rest of configuration
```

---

### 7. Fix MapsService Console.WriteLine

**Current (❌ NOT PRODUCTION-READY):**
```csharp
catch (Exception ex)
{
    Console.WriteLine($"Error opening maps: {ex.Message}");
}
```

**Fixed (✅ PRODUCTION-READY):**
```csharp
catch (Exception ex)
{
    System.Diagnostics.Debug.WriteLine($"Error opening maps: {ex.Message}");
    // Optional: Add proper logging here
}
```

---

## Implementation Timeline

### Week 1
- [ ] Fix AppConstants (Remove BASE_URL)
- [ ] Fix AuthService (Remove hardcoded URL)
- [ ] Fix launchSettings.json (HTTPS only)

### Week 2
- [ ] Implement session timeout
- [ ] Add photo size limits
- [ ] Create environment-specific configs
- [ ] Fix MapsService logging

### Week 3
- [ ] Test all changes
- [ ] Update documentation
- [ ] Deploy to production

---

## Testing Checklist

After implementing fixes:

- [ ] Application starts without errors
- [ ] Login flow works with PIN
- [ ] Photos can be uploaded (< 5MB)
- [ ] Photos cannot be uploaded (> 5MB) with appropriate error
- [ ] Session timeout works after 15 minutes of inactivity
- [ ] Logout clears all data
- [ ] Configuration loads from appsettings.json
- [ ] No hardcoded URLs visible in code
- [ ] No Console.WriteLine calls in production code
- [ ] HTTPS enforced in development

---

## Verification Commands

```powershell
# Check for remaining hardcoded URLs
grep -r "localhost:8000" JoRPA.Blazor/Services --exclude-dir=bin
grep -r "api.jorpa.internal" JoRPA.Blazor/Constants
grep -r "Console.WriteLine" JoRPA.Blazor/Services --exclude="MapsService.cs"

# Check for http:// (should be https://)
grep -r "http://" JoRPA.Blazor --exclude-dir=bin

# Check configuration is used
grep -r "_config\[" JoRPA.Blazor/Services
```

---

## Version Control

When committing these fixes:

```bash
git add -A
git commit -m "Security: Remove hardcoded URLs and implement session timeout

- Remove hardcoded API URL from AppConstants.cs
- Fix AuthService to use configuration-based URL
- Switch launchSettings.json to HTTPS only
- Implement 15-minute session timeout
- Add 5MB photo upload size limit
- Create environment-specific configuration files

Fixes #XXX"
```

---

## Questions?

Refer back to the main `SECURITY_AUDIT_REPORT.md` for detailed analysis and recommendations.

