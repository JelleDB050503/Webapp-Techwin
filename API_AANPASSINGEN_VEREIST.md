# API-AANPASSINGEN VEREIST - JoRPA.Blazor Solution
## Analyse van Backend API wijzigingen & Vereiste Client-zijde aanpassingen

**Datum**: Mei 2026  
**Status**: KRITIEK - Directe actie vereist  
**Prioriteit**: HIGH

---

## EXECUTIVE SUMMARY

De collega heeft de backend API significant aangepast. De Blazor-client moet in verschillende punten worden gewijzigd om correct met de nieuwe API-structuur te communiceren. **BELANGRIJK**: De API-data mag NIET worden aangepast - alleen de Blazor-client moet worden aangepast.

---

## 🔴 KRITIEKE AANPASSINGEN VEREIST

### 1. **AUTHENTICATIE - LOGIN MECHANISM GEWIJZIGD**

#### ACHTERGROND:
- **Oude API**: PIN-gebaseerd login (POST `/api/Authenticate/LogOn` met userId + pin)
- **Nieuwe API**: Username/Password-gebaseerd login (POST `/api/Authenticate/LogOn` met username + password)

#### HUIDIGE CODE (FOUT):
```csharp
// JoRPA.Blazor\Services\AuthService.cs - MOET WIJZIGEN
var request = new { userId, pin = plainPin };
var response = await _http.PostAsJsonAsync($"{apiUrl}/api/Authenticate/LogOn", request);
```

#### BENODIGDE WIJZIGING:
```csharp
// AuthService.cs - AANGEPAST
public async Task<bool> LogOnAsync(string username, string password)
{
    try
    {
        var request = new { username, password };
        var apiUrl = GetApiUrl();
        var response = await _http.PostAsJsonAsync($"{apiUrl}/api/Authenticate/LogOn", request);

        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiLogonResult>(
                content,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
            );

            if (result != null && !string.IsNullOrEmpty(result.JwtToken))
            {
                // Token opslaan in AppState/SessionStorage
                // RefreshToken wordt automatisch in httpOnly cookie opgeslagen
                return true;
            }
        }
        return false;
    }
    catch (Exception ex)
    {
        // Foutafhandeling
        return false;
    }
}

public class ApiLogonResult
{
    public int Id { get; set; }
    public string UserName { get; set; }
    public string Email { get; set; }
    public string JwtToken { get; set; }
}
```

#### IMPACT:
- ❌ RoleSelection.razor - Moet username/password-formulier gebruiken in plaats van PIN
- ❌ AuthService - PIN-logica verwijderen
- ❌ AppState - Token-opslag aanpassen

---

### 2. **REFRESH TOKEN MANAGEMENT - NIEUW SYSTEEM**

#### ACHTERGROND:
- **Oude API**: Basic JWT, geen refresh tokens
- **Nieuwe API**: JWT + RefreshToken rotation system met HttpOnly cookies

#### VEREISTE ENDPOINTS:

```
POST /api/Authenticate/RefreshToken
- Haalt nieuwe JWT op via bestaande refresh token
- Refresh token wordt geroteerd (oud token vervangen door nieuw)
- Beide tokens worden als HttpOnly cookies opgeslagen

POST /api/Authenticate/Refresh
- Alternatieve refresh endpoint

POST /api/Authenticate/RevokeToken
- Revokes een token expliciet
```

#### BENODIGDE CODE IN JWTOKENMANAGER:

```csharp
// JoRPA.Blazor\Services\JwtTokenManager.cs - MOET UITBREIDEN
public async Task<bool> RefreshTokenAsync()
{
    try
    {
        var response = await _httpClient.PostAsync($"{_apiUrl}/api/Authenticate/RefreshToken", null);
        
        if (response.IsSuccessStatusCode)
        {
            var content = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<ApiLogonResult>(content, jsonOptions);
            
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
        LogError("Token refresh failed", ex);
        return false;
    }
}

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
        LogError("Token revocation failed", ex);
        return false;
    }
}
```

#### IMPACT:
- ❌ HttpClientWrapper - Automatic token refresh logic nodig
- ❌ Program.cs - HTTP client interceptor voor token refresh
- ❌ Logout functionaliteit - Must call RevokeToken endpoint

---

### 3. **USER ENTITY WIJZIGINGEN**

#### ACHTERGROND:
Meerdere velden zijn toegevoegd/gewijzigd in de User entity van de API:

#### VEREISTE WIJZIGINGEN IN AppModels.cs:

```csharp
// OUDE CODE - User.cs
public sealed class User
{
    public int IdValue { get; set; }  
    public string Id => IdValue.ToString();
    public string Name { get; set; }
    public string PinCode { get; set; }  // ← VERWIJDEREN
    public int? EmployeeId { get; set; }
    // ...
}

// NIEUWE CODE - User.cs - AANGEPAST
public sealed class User
{
    [System.Text.Json.Serialization.JsonPropertyName("Id")]
    public int IdValue { get; set; }
    public string Id => IdValue.ToString();

    [System.Text.Json.Serialization.JsonPropertyName("Name")]
    public string Name { get; set; } = string.Empty;

    // ❌ VERWIJDEREN: PinCode (niet meer gebruikt in authentication)
    
    [System.Text.Json.Serialization.JsonPropertyName("EmployeeId")]
    public int? EmployeeId { get; set; }

    // ✅ TOEVOEGEN: Nieuwe velden van API
    [System.Text.Json.Serialization.JsonPropertyName("Password")]
    public string Password { get; set; }

    [System.Text.Json.Serialization.JsonPropertyName("WindowsDomain")]
    public string WindowsDomain { get; set; }

    [System.Text.Json.Serialization.JsonPropertyName("WindowsUser")]
    public string WindowsUser { get; set; }

    [System.Text.Json.Serialization.JsonPropertyName("LanguageId")]
    public int? LanguageId { get; set; }

    [System.Text.Json.Serialization.JsonPropertyName("JoRPA")]
    public bool JoRPA { get; set; }

    [System.Text.Json.Serialization.JsonPropertyName("Guid")]
    public string Guid { get; set; }

    [System.Text.Json.Serialization.JsonPropertyName("Active")]
    public bool Active { get; set; } = true;

    [System.Text.Json.Serialization.JsonPropertyName("MailAddress")]
    public string MailAddress { get; set; }

    [System.Text.Json.Serialization.JsonPropertyName("CanAccessWebAPI")]
    public bool CanAccessWebAPI { get; set; }

    // Computed properties - BEHOUDEN
    public string Initials
    {
        get
        {
            if (string.IsNullOrEmpty(Name))
                return "?";
            var parts = Name.Split(' ');
            if (parts.Length >= 2)
                return $"{parts[0][0]}{parts[parts.Length - 1][0]}".ToUpper();
            return Name.Substring(0, Math.Min(2, Name.Length)).ToUpper();
        }
    }

    public List<string> Roles
    {
        get
        {
            var roles = new List<string>();
            if (JoRPA) roles.Add("JoRPA");
            if (!string.IsNullOrEmpty(WindowsUser)) roles.Add("Windows");
            if (CanAccessWebAPI) roles.Add("WebAPI");
            if (roles.Count == 0) roles.Add("User");
            return roles;
        }
    }

    // ❌ VERWIJDEREN: HasSetupPin property
}
```

#### IMPACT:
- ❌ RoleSelection.razor - PIN-veld verwijderen
- ❌ UserService - Deserialisatie aanpassen
- ❌ ConfigurationService - PIN-verificatie logica verwijderen

---

### 4. **SITE ENTITY WIJZIGINGEN**

#### ACHTERGROND:
Site heeft twee nieuwe velden gekregen in de API:

```csharp
// TOEVOEGEN aan Site model:
public string GeoAddress { get; set; }      // Geocoded adres
public string GeoCountry { get; set; }      // Geocoded land
```

#### IMPACT:
- ✅ Geen critical impact (optionele velden)
- 📝 Model uitbreiden in AppModels.cs
- 🗺️ Kan gebruikt worden voor verbeterde Google Maps integratie

---

### 5. **PLANNING DATA STRUCTUUR GEWIJZIGD**

#### ACHTERGROND:
De Planning API retourneert nu een complex object met contact-informatie:

#### OUDE STRUCTUUR (Huidige Blazor):
```csharp
// Eenvoudige Planning entiteit
public class Planning
{
    public int Id { get; set; }
    public DateTime Planned { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    // ...
}
```

#### NIEUWE STRUCTUUR (Backend API):
```csharp
// PlanningDataAPI - veel meer informatie
public class PlanningDataAPI
{
    public int? ProductionId { get; set; }
    public string ProductionName { get; set; }
    public string ProductionCode { get; set; }

    public List<ContactAPI> SiteContacts { get; set; }      // ← NIEUW
    public List<ContactAPI> CustomerContacts { get; set; }  // ← NIEUW

    public int? CustomerId { get; set; }
    public string CustomerName { get; set; }
    public string CustomerMobile { get; set; }              // ← NIEUW
    public string CustomerEmail { get; set; }               // ← NIEUW

    public int? SiteId { get; set; }
    public string SiteName { get; set; }
    public string SiteAddress { get; set; }

    public string SiteOwnerName { get; set; }               // ← NIEUW
    public string SiteOwnerMobile { get; set; }             // ← NIEUW
    public string SiteOwnerEmail { get; set; }              // ← NIEUW

    public DateTime PlanneDate { get; set; }
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }
    public string Memo { get; set; }
    public bool IsVacation { get; set; }
}
```

#### VEREISTE WIJZIGINGEN:

```csharp
// Toevoegen aan AppModels.cs:
public class ContactAPI
{
    public int ContactId { get; set; }
    public int ContactType { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string PhonePrivate { get; set; }
    public string PhoneWork { get; set; }
    public string MobilePrivate { get; set; }
    public string MobileWork { get; set; }
    public string EmailPrivate { get; set; }
    public string EmailWork { get; set; }

    public string FullName => $"{FirstName} {LastName}".Trim();
    public string PreferredPhone => PhoneWork ?? PhonePrivate ?? MobileWork ?? MobilePrivate;
    public string PreferredEmail => EmailWork ?? EmailPrivate;
}

// Uitbreiden Site model:
public class Site
{
    // ... bestaande velden ...
    public string GeoAddress { get; set; }
    public string GeoCountry { get; set; }
    
    // ← OPTIONEEL: Voor dashboard
    public List<ContactAPI> SiteContacts { get; set; } = new();
}
```

#### IMPACT:
- 📊 Dashboard pagina kan meer contactinformatie tonen
- 🔧 WorksiteDetail pagina kan contacten weergeven
- 📱 Telefoonnummers & e-mails kunnen direct gebeld/gemaild worden

---

### 6. **ITEM ENTITY WIJZIGINGEN**

#### ACHTERGROND:
Item krijgt een nieuw veld:

```csharp
// Toevoegen:
public int? QuickOrderQuantity { get; set; }
```

#### VEREISTE CODE:
```csharp
public sealed class Item
{
    // ... bestaande velden ...
    [System.Text.Json.Serialization.JsonPropertyName("QuickOrderQuantity")]
    public int? QuickOrderQuantity { get; set; }
}
```

#### IMPACT:
- ✅ Geen critical impact
- 📦 Gebruikt voor snelle orderfunctionaliteit

---

### 7. **ODATA QUERY FORMAT - GEBRUIKERSINFORMATIE FILTERING**

#### ACHTERGROND:
OData query nu ondersteunt taal-filteren via `languageId` query parameter:

#### HUIDIGE CODE:
```csharp
// ODataService.cs
private string BuildODataUrl(string entitySet, ODataQueryOptions? options = null)
{
    var baseUrl = $"{_apiBaseUrl}/{_odataRoot}/{entitySet}";
    if (options != null)
    {
        return baseUrl + options.ToString();
    }
    return baseUrl;
}
```

#### VEREISTE WIJZIGING:
```csharp
// ODataService.cs - AANGEPAST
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
    var response = await _httpClientFactory.GetWithRetryAsync(url);
    
    return response ?? new HttpResponseMessage(System.Net.HttpStatusCode.InternalServerError);
}

// Alle services die GetAsync aanroepen moeten languageId meegeven:
// Voorbeeld:
public async Task<List<User>?> GetAllUsersAsync(int? languageId = null)
{
    var response = await ODataService.GetAsync(EntitySet, languageId: languageId);
    // ...
}
```

#### IMPACT:
- 🌍 Taal-afhankelijke velden (CityLanguage, CountryLanguage, etc.) worden gefilterd
- 📋 Services moeten languageId parameter accepteren en doorsturen

---

## 🟠 MIDDELPRIORITEIT AANPASSINGEN

### 8. **REFRESH TOKEN COOKIE HANDLING**

#### ACHTERGROND:
De API stelt refresh tokens automatisch in HttpOnly cookies. Blazor moet deze afhandelen:

#### VEREISTE CODE:

```csharp
// HttpClientWrapper.cs - UITBREIDEN
public async Task<HttpResponseMessage> PostAsJsonAsync<T>(string url, T data)
{
    var request = new HttpRequestMessage(HttpMethod.Post, url)
    {
        Content = JsonContent.Create(data)
    };

    // ← TOEVOEGEN: Automatisch cookies meesturen
    request.Headers.Add("X-Requested-With", "XMLHttpRequest");

    var response = await SendAsync(request);

    // ← TOEVOEGEN: RefreshToken cookie extraction (indien nodig voor JS)
    if (response.Headers.TryGetValues("Set-Cookie", out var cookies))
    {
        foreach (var cookie in cookies)
        {
            if (cookie.Contains("refreshToken"))
            {
                // Cookie wordt automatisch opgeslagen in browser
                System.Diagnostics.Debug.WriteLine("RefreshToken cookie set");
            }
        }
    }

    return response;
}
```

#### IMPACT:
- 🔐 Token rotation automatisch afgehandeld
- 🍪 Cookies worden veilig opgeslagen door browser

---

### 9. **ERROR HANDLING - NIEUW ANTWOORDFORMAT**

#### ACHTERGROND:
API nu retourneert gestructureerde error responses:

```json
{
  "statusCode": 400,
  "message": "Invalid username or password",
  "details": "User not found"
}
```

#### VEREISTE CODE:

```csharp
// ErrorService.cs - UITBREIDEN
public async Task<AppError> CreateApiErrorAsync(HttpResponseMessage response)
{
    try
    {
        var content = await response.Content.ReadAsStringAsync();
        var apiError = JsonSerializer.Deserialize<ApiErrorResponse>(
            content,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        return new AppError
        {
            Type = ErrorType.ApiError,
            StatusCode = response.StatusCode.ToString(),
            Title = apiError?.Message ?? "API Error",
            Message = apiError?.Details ?? response.ReasonPhrase,
            Timestamp = DateTime.UtcNow
        };
    }
    catch
    {
        return CreateHttpError(response, "API error occurred");
    }
}

public class ApiErrorResponse
{
    public int StatusCode { get; set; }
    public string Message { get; set; }
    public string Details { get; set; }
}
```

#### IMPACT:
- 📊 Betere foutdiagnose voor gebruikers
- 🔍 API error details kunnen naar UI gestuurd worden

---

## 🟡 LAAGPRIORITEIT AANPASSINGEN

### 10. **DOCUMENTGEOMETRIE VELDEN**

#### ACHTERGROND:
Site entries krijgen geocoding-ondersteuning:

```csharp
public string GeoAddress { get; set; }    // Geocoded adres
public string GeoCountry { get; set; }    // Geocoded land
```

#### IMPACT:
- ✅ Optional - Kan voor toekomstige features gebruikt worden
- 🗺️ Verbeterde Google Maps integratie mogelijk

---

### 11. **BATCHOPERATIES ONDERSTEUNING**

#### ACHTERGROND:
API ondersteunt nu batch operations voor Performance:

```csharp
// Voorbeeld batch request (toekomstig)
POST /api/Batch
{
  "requests": [
    { "method": "GET", "url": "/OData/Sites(1)" },
    { "method": "GET", "url": "/OData/Users" }
  ]
}
```

#### STATUS:
- 📝 Niet kritiek voor huidige implementatie
- 🚀 Kan later toegevoegd worden voor performance

---

## 📋 IMPLEMENTATIEPLAN (PRIORITEIT VOLGORDE)

### **FASE 1 - KRITIEK (Week 1)**
1. ✅ AuthService - Login mechanism van PIN naar Username/Password
2. ✅ RoleSelection.razor - UI aanpassen (PIN → Username/Password)
3. ✅ JwtTokenManager - Refresh token handling
4. ✅ HttpClientWrapper - Token refresh interceptor
5. ✅ AppModels.cs - User entity updaten (PinCode verwijderen)

### **FASE 2 - HOOG (Week 2)**
6. ✅ ODataService - languageId parameter support
7. ✅ Alle Services - languageId doorsturen
8. ✅ Site model - GeoAddress, GeoCountry toevoegen
9. ✅ Planning data - Contact informatie handling
10. ✅ ErrorService - Nieuwe error response format

### **FASE 3 - MEDIUM (Week 3)**
11. ✅ Dashboard - Contacten weergeven
12. ✅ WorksiteDetail - Contactinformatie display
13. ✅ Item model - QuickOrderQuantity toevoegen

### **FASE 4 - OPTIONEEL (Later)**
14. ⏳ Batch operations ondersteuning
15. ⏳ Advanced geocoding features

---

## 🔧 BESTAND WIJZIGINGSLIJST

### Critical Files to Modify:
```
✏️ JoRPA.Blazor/Services/AuthService.cs
✏️ JoRPA.Blazor/Services/JwtTokenManager.cs
✏️ JoRPA.Blazor/Services/HttpClientWrapper.cs
✏️ JoRPA.Blazor/Models/AppModels.cs
✏️ JoRPA.Blazor/Pages/RoleSelection.razor
✏️ JoRPA.Blazor/Services/ODataService.cs
✏️ JoRPA.Blazor/Services/ErrorService.cs
✏️ JoRPA.Blazor/Program.cs (HTTP client configuration)
```

### Important Files to Review:
```
📖 JoRPA.Blazor/Pages/Dashboard.razor
📖 JoRPA.Blazor/Pages/WorksiteDetail.razor
📖 JoRPA.Blazor/Services/UserService.cs
📖 JoRPA.Blazor/Services/SiteService.cs
📖 JoRPA.Blazor/Services/ConfigurationService.cs
```

---

## ⚠️ BREAKING CHANGES SAMENVATTING

| Item | Oud | Nieuw | Impact |
|------|-----|-------|--------|
| Login | PIN-based | Username/Password | **CRITICAL** |
| Token Management | No refresh | JWT + RefreshToken rotation | **CRITICAL** |
| User.PinCode | Used | Removed | **CRITICAL** |
| OData Filtering | No language param | ?languageId=1 | **HIGH** |
| Error Format | Basic | Structured JSON | **MEDIUM** |
| Site Geo Fields | N/A | GeoAddress, GeoCountry | **LOW** |

---

## 📝 TESTEN CHECKLIST

- [ ] Login werkt met username/password
- [ ] Refresh token wordt automatisch geroteerd
- [ ] OData queries filteren op taal
- [ ] Error messages zijn consistent
- [ ] JWT token wordt automatisch vernieuwd
- [ ] Logout revokes token
- [ ] Contact informatie in Planning wordt correct getoond
- [ ] Dashboard toont nieuwe velden
- [ ] WorksiteDetail toont site contact info

---

## 📞 CONTACT & VRAGEN

Als onduidelijkheden:
1. Controleer de API webappi.txt voor meest actuele endpoint specs
2. Test in browser DevTools → Network tab
3. Controleer JWT token payload in jwt.io


