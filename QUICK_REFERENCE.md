# QUICK REFERENCE - API CHANGES CHEAT SHEET
## Snelle referentie voor alle endpoint wijzigingen

---

## 🔴 KRITIEK - ONMIDDELLIJK AANPASSEN

### Login: PIN → Username/Password

```csharp
// ❌ OUD
AuthService.VerifyPinAsync("0", "12345")

// ✅ NIEUW
AuthService.LogOnAsync("admin@example.com", "securepassword")
// Returns: ApiLogonResult { JwtToken, RefreshToken }
```

### RoleSelection.razor: PIN Form → Password Form

```razor
<!-- ❌ OUD -->
<input @bind="pinCode" type="text" placeholder="PIN Code" />

<!-- ✅ NIEUW -->
<input @bind="username" type="text" placeholder="Username" />
<input @bind="password" type="password" placeholder="Password" />
```

---

## 🟠 HOOG PRIORITEIT - VOLGENDE

### ODataService: Add languageId Parameter

```csharp
// ❌ OUD
await ODataService.GetAsync("Sites", options)

// ✅ NIEUW
await ODataService.GetAsync("Sites", options, languageId: 1)
```

### JWT Token Management

```csharp
// ✅ NIEUW REQUIRED
public async Task<bool> RefreshTokenAsync() { }
public async Task<bool> RevokeTokenAsync(string token) { }
```

---

## 📊 MODEL CHANGES

### User Model

```csharp
// ❌ REMOVE
public bool HasSetupPin { get; }

// ✅ KEEP
public string MailAddress { get; set; }
public int? LanguageId { get; set; }
public bool CanAccessWebAPI { get; set; }
```

### NEW CLASSES

```csharp
// ✅ ADD ApiLogonResult
public class ApiLogonResult {
    public int Id { get; set; }
    public string JwtToken { get; set; }
    public string RefreshToken { get; set; }
}

// ✅ ADD ContactAPI
public class ContactAPI {
    public string FullName { get; }
    public string PreferredPhone { get; }
    public string PreferredEmail { get; }
}
```

---

## API ENDPOINTS SUMMARY

| Endpoint | Old | New | Status |
|----------|-----|-----|--------|
| `/api/Authenticate/LogOn` | userId+pin | username+password | ✅ CHANGED |
| `/api/Authenticate/RefreshToken` | ❌ | ✅ | ✅ NEW |
| `/api/Authenticate/RevokeToken` | ❌ | ✅ | ✅ NEW |
| `/OData/{Entity}` | ✅ | ✅ ?languageId=1 | ✅ UPDATED |

---

## FILES TO MODIFY (Priority Order)

1. **AuthService.cs** ← START HERE (Done ✅)
   - Update login method

2. **AppModels.cs** ← (Done ✅)
   - Add ApiLogonResult, ContactAPI

3. **RoleSelection.razor** ← NEXT
   - Replace PIN form with username/password

4. **JwtTokenManager.cs**
   - Add RefreshTokenAsync, RevokeTokenAsync

5. **HttpClientWrapper.cs**
   - Add JWT token to all requests

6. **ODataService.cs**
   - Add languageId parameter support

7. **Program.cs**
   - Configure JWT token manager DI

8. **User model**
   - Remove HasSetupPin property

---

## COMPILATION CHECKLIST

After each change:
- [ ] Press Ctrl+Shift+B to build
- [ ] Check for red squiggly lines
- [ ] IntelliSense auto-complete works
- [ ] No broken references

---

## TEST COMMANDS (Browser DevTools)

### Check JWT Token
```javascript
// In browser console:
JSON.parse(atob(jwtToken.split('.')[1]))
```

### Monitor API Calls
- Open DevTools → Network tab
- Filter by "api/"
- Check Authorization header present
- Check response status 200, not 401

---

## COMMON ERRORS & FIXES

**Error**: "ApiLogonResult not found"
```
→ Rebuild solution (Ctrl+Shift+B)
```

**Error**: "Invalid username or password"
```
→ Check API expects 'username' not 'userId'
```

**Error**: "401 Unauthorized"
```
→ JWT token not being sent in Authorization header
→ Check HttpClientWrapper is adding Bearer token
```

**Error**: "CORS error"
```
→ Add header: X-Requested-With: XMLHttpRequest
```

---

## QUICK IMPLEMENTATION (Copy-Paste)

### AuthService.cs - New method:
```csharp
public async Task<ApiLogonResult> LogOnAsync(string username, string password)
{
    var request = new { username, password };
    var response = await _http.PostAsJsonAsync($"{GetApiUrl()}/api/Authenticate/LogOn", request);
    if (response.IsSuccessStatusCode)
    {
        var content = await response.Content.ReadAsStringAsync();
        return JsonSerializer.Deserialize<ApiLogonResult>(content, 
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
    }
    return null;
}
```

### JwtTokenManager.cs - New method:
```csharp
public async Task<bool> RefreshTokenAsync()
{
    var response = await _httpClient.PostAsync($"{_apiUrl}/api/Authenticate/RefreshToken", null);
    if (response.IsSuccessStatusCode)
    {
        var content = await response.Content.ReadAsStringAsync();
        var result = JsonSerializer.Deserialize<ApiLogonResult>(content, _jsonOptions);
        if (result?.JwtToken != null)
        {
            _currentToken = result.JwtToken;
            return true;
        }
    }
    return false;
}
```

### ODataService.cs - Updated method:
```csharp
public async Task<HttpResponseMessage> GetAsync(
    string entitySet,
    ODataQueryOptions? options = null,
    int? languageId = null)
{
    var url = BuildODataUrl(entitySet, options);
    if (languageId.HasValue)
    {
        var sep = url.Contains("?") ? "&" : "?";
        url += $"{sep}languageId={languageId}";
    }
    return await _httpClientFactory.GetWithRetryAsync(url);
}
```

---

## DOCUMENTATION REFERENCE

📄 **Full Details**: `API_AANPASSINGEN_VEREIST.md`  
📄 **Step-by-Step**: `IMPLEMENTATIE_STAPPEN.md`  
📄 **Current Endpoints**: `API_ENDPOINTS_USED.md`  

---

**Last updated**: 7 Mei 2026  
**Status**: Ready for implementation

