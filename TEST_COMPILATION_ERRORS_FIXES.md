# Test Files Compilation Errors - Summary & Fixes

## Issue 1: AppError Requires Title and Message

**Error:** `CS9035: Required member 'AppError.Title' must be set`

**Root Cause:** The `AppError` model has two required properties:
```csharp
public sealed class AppError
{
    public required string Title { get; init; }
    public required string Message { get; init; }
    // ... other optional properties
}
```

**Fix:** Always provide both Title and Message when creating AppError objects:
```csharp
// ✗ WRONG
new AppError { Type = ErrorType.General, Message = "Error" }

// ✓ CORRECT
new AppError 
{ 
    Title = "General Error",
    Message = "An error occurred",
    Type = ErrorType.General 
}
```

---

## Issue 2: ODataQueryOptions Missing Using Statement

**Error:** `CS0246: The type or namespace name 'ODataQueryOptions' could not be found`

**Root Cause:** `ODataQueryOptions` is defined in `JoRPA.Blazor.Models` namespace in `ApiModels.cs`

**Fix:** Add using statement to test files:
```csharp
using JoRPA.Blazor.Models;  // For ODataQueryOptions and ODataResponse<T>
```

---

## Issue 3: ODataResponse Ambiguous Reference

**Error:** `CS0104: 'ODataResponse<>' is an ambiguous reference`

**Root Cause:** `ODataResponse<T>` is defined in both:
- `JoRPA.Blazor.Models.ODataResponse<T>` (ApiModels.cs)
- `JoRPA.Blazor.Services.ODataResponse<T>` (ProductionService.cs)

**Fix:** Explicitly qualify the reference:
```csharp
// Use Models version
var response = new JoRPA.Blazor.Models.ODataResponse<Article> { Value = articles };

// OR explicitly use with namespace at top
using JoRPA.Blazor.Models;  // This one wins if both imported
```

---

## Issue 4: Moq Expression Tree Optional Parameters

**Error:** `CS0854: An expression tree may not contain a call or invocation that uses optional arguments`

**Root Cause:** Methods with optional parameters (like `ODataService.GetAsync(string entitySet, ODataQueryOptions? options = null)`) cannot be used directly in Moq `It.Is<>()` expressions.

**Problem Code:**
```csharp
// ✗ WRONG - options is optional parameter
_mockODataService.Setup(o => o.GetAsync("Articles", It.IsAny<ODataQueryOptions>()))
```

**Fix:** Use one of these approaches:

**Option A - Match with null explicitly:**
```csharp
_mockODataService.Setup(o => o.GetAsync("Articles", null))
    .ReturnsAsync(response);
```

**Option B - Use It.IsAny but call it correctly:**
```csharp
_mockODataService.Setup(o => o.GetAsync(
    It.IsAny<string>(), 
    It.IsAny<ODataQueryOptions?>()))
    .ReturnsAsync(response);
```

**Option C - Simplest - just match the method:**
```csharp
_mockODataService.Setup(o => o.GetAsync(It.IsAny<string>(), It.IsAny<ODataQueryOptions>()))
    .ReturnsAsync(response);
```

---

## Issue 5: StringContent Initialization

**Error:** `CS1503: Argument 3: cannot convert from 'string' to 'System.Net.Http.Headers.MediaTypeHeaderValue?'`

**Root Cause:** `StringContent` constructor signature has changed or wrong parameters being passed

**Correct Usage:**
```csharp
// ✓ CORRECT
var content = new StringContent(
    JsonSerializer.Serialize(testData),
    System.Text.Encoding.UTF8,
    "application/json");
```

---

## Summary of Required Fixes per File

### 1. HttpServiceTests.cs
- Add `using JoRPA.Blazor.Models;`
- Fix all `AppError` creations to include both `Title` and `Message`

### 2. ODataServiceTests.cs
- Add `using JoRPA.Blazor.Models;`
- Replace ambiguous `ODataResponse<T>` with qualified reference
- Fix Moq Setup calls to avoid optional parameter issues
- Update AppError creations

### 3. ArticleServiceTests.cs
- Add `using JoRPA.Blazor.Models;`
- Fix Moq expression tree issues with optional parameters
- Fix AppError instantiations

### 4. UserServiceTests.cs
- Add `using JoRPA.Blazor.Models;`
- Fix ambiguous `ODataResponse<T>` references
- Fix StringContent initialization
- Fix AppError instantiations
- Fix Moq Setup calls with optional parameters

### 5. AuthServiceTests.cs
- Add `using Microsoft.Extensions.Configuration;`
- Fix AppError instantiations

---

## Quick Reference: Fixed AppError Examples

```csharp
// For validation errors
new AppError 
{ 
    Title = "Validation Error",
    Message = "Field is required",
    Type = ErrorType.Validation 
}

// For network errors
new AppError 
{ 
    Title = "Network Error",
    Message = "Connection failed",
    Type = ErrorType.Network 
}

// For timeout errors
new AppError 
{ 
    Title = "Request Timeout",
    Message = "The request took too long",
    Type = ErrorType.Timeout 
}

// For server errors
new AppError 
{ 
    Title = "Server Error",
    Message = "An error occurred on the server",
    Type = ErrorType.ServerError 
}
```

---

## Recommended Fix Priority

1. **HIGH:** Add missing `using` statements - This fixes many errors at once
2. **HIGH:** Fix all `AppError` creations - Required member errors
3. **MEDIUM:** Fix Moq optional parameter expressions - Prevents testing
4. **MEDIUM:** Fix ambiguous `ODataResponse<T>` references - Type clarity
5. **LOW:** Verify StringContent usage - Already correct in most cases

---

## Testing After Fixes

After applying fixes:
```bash
dotnet build JoRPA.Blazor.Tests/JoRPA.Blazor.Tests.csproj
dotnet test JoRPA.Blazor.Tests/JoRPA.Blazor.Tests.csproj
```

Expected result: All new test files should compile successfully with ~100+ new tests added.

