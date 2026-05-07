# IMPLEMENTATIE HANDLEIDING - API AANPASSINGEN
## Stap-voor-stap uitvoering van alle wijzigingen

**Status**: ✅ FASE 1 (Kritiek) - DEELS GEREED  
**Voltooide wijzigingen**: 2 van 8  
**Geschatte resterende tijd**: 4 uur

---

## ✅ REEDS AFGEROND

### 1. ✅ AuthService.cs - LOGIN LOGIC BIJGEWERKT
**Bestand**: `JoRPA.Blazor/Services/AuthService.cs`

**Wijzigingen**:
- ❌ Verwijderd: `RegisterNewPinAsync()` methode
- ❌ Verwijderd: PIN-verificatie logica
- ✅ Toegevoegd: `LogOnAsync(string username, string password)` methode
- ✅ Toegevoegd: JsonSerializerOptions voor API response parsing
- ✅ Gemarkeerd: `VerifyPinAsync()` als `[Obsolete]` voor backward compatibility

**Status**: ✅ KLAAR  
**Test**: Controleer of class compileert zonder errors

---

### 2. ✅ AppModels.cs - NIEUWE CLASSES TOEGEVOEGD
**Bestand**: `JoRPA.Blazor/Models/AppModels.cs`

**Toegevoegd**:
- ✅ `ApiLogonResult` - Login response model met JWT token
- ✅ `ContactAPI` - Contact informatie model
- ✅ Computed properties: `FullName`, `PreferredPhone`, `PreferredEmail`

**Status**: ✅ KLAAR  
**Test**: Controleer of models correct deserializen

---

## 🔨 TE DOEN - FASE 1 (KRITIEK)

### 3. ⏳ ODataService.cs - LANGUAGE PARAMETER SUPPORT
**Bestand**: `JoRPA.Blazor/Services/ODataService.cs`

**Vereiste wijzigingen**:

```csharp
// VERVANG BESTAANDE GetAsync:
public async Task<HttpResponseMessage> GetAsync(
    string entitySet,
    ODataQueryOptions? options = null)
{
    var url = BuildODataUrl(entitySet, options);
    // ... rest code
}

// DOOR:
public async Task<HttpResponseMessage> GetAsync(
    string entitySet,
    ODataQueryOptions? options = null,
    int? languageId = null)  // ← TOEVOEGEN
{
    var url = BuildODataUrl(entitySet, options);
    
    // ← TOEVOEGEN: Language parameter
    if (languageId.HasValue)
    {
        var separator = url.Contains("?") ? "&" : "?";
        url += $"{separator}languageId={languageId}";
    }

    System.Diagnostics.Debug.WriteLine($"[ODataService] GET {url}");
    return response ?? new HttpResponseMessage(System.Net.HttpStatusCode.InternalServerError);
}
```

**Status**: ⏳ TO DO  
**Prioriteit**: HOOG  
**Geschatte tijd**: 10 minuten

---

### 4. ⏳ RoleSelection.razor - UI AANPASSING
**Bestand**: `JoRPA.Blazor/Pages/RoleSelection.razor`

**Vereiste wijzigingen**:
- Vervang PIN-invoerveld door Username-invoerveld
- Vervang PIN-verificatie door username/password authenticatie
- Update login flow naar `AuthService.LogOnAsync()`

**Voorbeeld**:
```razor
@page "/login"
@inject AuthService AuthService
@inject AppState State
@inject NavigationManager Nav

<section class="screen auth-screen">
    <div class="auth-card">
        <h1>JoRPA Werfregistratie</h1>
        
        @if (hasError)
        {
            <div class="error-banner">...error...</div>
        }
        
        <div class="form-group">
            <label>Gebruikersnaam</label>
            <input type="text" @bind="username" placeholder="Voer gebruikersnaam in" />
        </div>
        
        <div class="form-group">
            <label>Wachtwoord</label>
            <input type="password" @bind="password" placeholder="Voer wachtwoord in" />
        </div>
        
        <button @onclick="HandleLogin" disabled="@isLoading">
            @if (isLoading) { <span class="spinner"></span> }
            Aanmelden
        </button>
    </div>
</section>

@code {
    private string username = "";
    private string password = "";
    private bool isLoading = false;
    private string errorMessage = "";
    private bool hasError = false;

    private async Task HandleLogin()
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            errorMessage = "Gebruikersnaam en wachtwoord zijn verplicht";
            hasError = true;
            return;
        }

        isLoading = true;
        var result = await AuthService.LogOnAsync(username, password);

        if (result != null)
        {
            // Login succesvol
            State.CurrentUser = new User 
            { 
                IdValue = result.Id,
                Name = result.UserName,
                MailAddress = result.Email
            };
            
            // Token opslaan (in JwtTokenManager)
            // Nav.NavigateTo("/role");
            Nav.NavigateTo("/dashboard");
        }
        else
        {
            errorMessage = "Authenticatie mislukt. Controleer uw gegevens.";
            hasError = true;
            isLoading = false;
        }
    }
}
```

**Status**: ⏳ TO DO  
**Prioriteit**: KRITIEK  
**Geschatte tijd**: 30 minuten

---

### 5. ⏳ JwtTokenManager.cs - TOKEN REFRESH LOGIC
**Bestand**: `JoRPA.Blazor/Services/JwtTokenManager.cs`

**Vereiste wijzigingen**:

```csharp
// TOEVOEGEN - Refresh token method
public async Task<bool> RefreshTokenAsync()
{
    try
    {
        var response = await _httpClient.PostAsync($"{_apiUrl}/api/Authenticate/RefreshToken", null);
        
        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiLogonResult>(content, _jsonOptions);
            
            if (result != null && !string.IsNullOrEmpty(result.JwtToken))
            {
                _currentToken = result.JwtToken;
                LastTokenRefreshTime = DateTime.UtcNow;
                return true;
            }
        }
        return false;
    }
    catch (Exception ex)
    {
        Debug.WriteLine($"Token refresh failed: {ex.Message}");
        return false;
    }
}

// TOEVOEGEN - Revoke token method
public async Task<bool> RevokeTokenAsync(string token = null)
{
    try
    {
        var request = new { token = token ?? _currentToken };
        var content = JsonContent.Create(request);
        var response = await _httpClient.PostAsync($"{_apiUrl}/api/Authenticate/RevokeToken", content);
        return response.IsSuccessStatusCode;
    }
    catch (Exception ex)
    {
        Debug.WriteLine($"Token revocation failed: {ex.Message}");
        return false;
    }
}
```

**Status**: ⏳ TO DO  
**Prioriteit**: HOOG  
**Geschatte tijd**: 20 minuten

---

### 6. ⏳ HttpClientWrapper.cs - TOKEN LIFECYCLE
**Bestand**: `JoRPA.Blazor/Services/HttpClientWrapper.cs`

**Vereiste wijzigingen**:

```csharp
// TOEVOEGEN - Automatic token refresh logic
public async Task<HttpResponseMessage> SendAsync(
    HttpRequestMessage request, 
    CancellationToken cancellationToken = default)
{
    // ← TOEVOEGEN: Check if token needs refresh
    if (_jwtTokenManager != null && _jwtTokenManager.ShouldRefreshToken())
    {
        var refreshed = await _jwtTokenManager.RefreshTokenAsync();
        if (refreshed)
        {
            var newToken = _jwtTokenManager.GetCurrentToken();
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", newToken);
        }
    }

    // ← TOEVOEGEN: Set Authorization header
    if (_jwtTokenManager != null)
    {
        var token = _jwtTokenManager.GetCurrentToken();
        if (!string.IsNullOrEmpty(token))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
    }

    return await _httpClient.SendAsync(request, cancellationToken);
}
```

**Status**: ⏳ TO DO  
**Prioriteit**: HOOG  
**Geschatte tijd**: 15 minuten

---

### 7. ⏳ User.cs Model - PINCODE VERWIJDEREN
**Bestand**: `JoRPA.Blazor/Models/AppModels.cs`

**Vereiste wijzigingen**:

```csharp
// ❌ VERWIJDEREN:
public bool HasSetupPin => !string.IsNullOrEmpty(PinCode);

// ✅ EVENTUEEL TOEVOEGEN (optioneel):
public bool CanAccessWebAPI { get; set; }
```

**Status**: ⏳ TO DO  
**Prioriteit**: MEDIUM  
**Geschatte tijd**: 5 minuten

---

### 8. ⏳ Program.cs - HTTP CLIENT REGISTRATION
**Bestand**: `JoRPA.Blazor/Program.cs`

**Vereiste wijzigingen**:

```csharp
// BIJWERKEN - HttpClient registration om JWT token manager in te stellen
services.AddScoped<JwtTokenManager>();
services.AddScoped<IHttpClientWrapper>(sp => 
{
    var httpClient = sp.GetRequiredService<HttpClient>();
    var jwtTokenManager = sp.GetRequiredService<JwtTokenManager>();
    return new HttpClientWrapper(httpClient, jwtTokenManager);
});

// TOEVOEGEN - API configuratie
builder.Services.Configure<HttpClientFactoryOptions>("API", options =>
{
    options.HttpClientActions.Add(client =>
    {
        client.BaseAddress = new Uri(builder.Configuration["ApiSettings:BaseUrl"] ?? "http://localhost:8000");
        client.Timeout = TimeSpan.FromSeconds(builder.Configuration.GetValue("ApiSettings:Timeout", 30));
    });
});
```

**Status**: ⏳ TO DO  
**Prioriteit**: HOOG  
**Geschatte tijd**: 10 minuten

---

## 🟡 FASE 2 (HOU) - Later

- [ ] ODataService - languageId parameter in alle services
- [ ] Site model - GeoAddress, GeoCountry fields toevoegen
- [ ] Dashboard - Contacten weergeven
- [ ] WorksiteDetail - Contact informatie display
- [ ] ErrorService - Nieuwe error response format

---

## 📋 TESTING CHECKLIST

Voor elke wijziging:
- [ ] Code compileert zonder errors
- [ ] IntelliSense werkt correct
- [ ] Geen broken references
- [ ] Unit tests (indien aanwezig) slagen

---

## 🚀 DEPLOYMENT CHECKLIST

Na alle wijzigingen:
1. [ ] Clean solution
2. [ ] Rebuild solution
3. [ ] Run unit tests
4. [ ] Test login flow met username/password
5. [ ] Test token refresh
6. [ ] Test logout (token revocation)
7. [ ] Test API calls met JWT header
8. [ ] Controleer error messages

---

## ⚠️ POTENTIËLE ISSUES & OPLOSSINGEN

### Issue: "ApiLogonResult not found"
**Oorzaak**: AppModels.cs niet opgeslagen  
**Oplossing**: Rebuild project na het opslaan van AppModels.cs

### Issue: "Invalid username or password"
**Oorzaak**: API verwacht username (niet userId)  
**Oplossing**: Zorg dat login form username stuurt (niet user ID)

### Issue: Token niet automatisch vernieuwd
**Oorzaak**: HttpClientWrapper heeft JwtTokenManager niet  
**Oplossing**: Controleer Program.cs dependency injection setup

### Issue: "CORS error" bij login
**Oorzaak**: Browser blockt request  
**Oplossing**: Controleer dat API CORS headers correct zet en X-Requested-With header is ingesteld

---

## 📞 CONTACT VOOR HULP

Zie `API_AANPASSINGEN_VEREIST.md` voor gedetailleerde documentatie van alle endpoint wijzigingen.


