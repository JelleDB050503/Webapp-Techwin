# JWT Bearer Token Integration Guide

## 📋 Overzicht

Je hebt nu JWT Bearer token authenticatie geïntegreerd met je OData endpoint. Het systeem werkt als volgt:

### Workflow
```
App Start
    ↓
UserService/SiteService aanroepen
    ↓
HttpClientWrapper.GetAsync() oproepen
    ↓
JwtTokenManager.GetOrRefreshTokenAsync()
    ↓
Is token verlopen? (15 minuten)
    ↓ Ja → Token vernieuwen via /auth/token
    ↓ Nee → Bestaande token gebruiken
    ↓
Bearer token toevoegen aan Authorization header
    ↓
API request uitvoeren met JWT token
```

## 🔧 Configuratie

### 1. appsettings.json (al ingesteld)
```json
"JwtSettings": {
  "TokenEndpoint": "http://localhost:8000/auth/token",
  "RefreshThresholdSeconds": 60
}
```

**Parameters:**
- `TokenEndpoint`: URL waar tokens worden verkregen (default: /auth/token)
- `RefreshThresholdSeconds`: Hoeveel seconden VOOR expiratie het token wordt vernieuwd (default: 60 = 1 minuut voor 15 minuten expiratie)

### 2. Je Backend API moet ondersteunde:

```bash
POST http://localhost:8000/auth/token
```

**Response opties (beiden ondersteund):**

**Option A: JSON object**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9..."
}
```

**Option B: Direct JWT string**
```
eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

## 📌 Hoe het werkt

### JwtTokenManager
Beheert:
- ✅ Token opslag en vernieuwing
- ✅ Token expiratie controle (vernieuwt 60 seconden voor expiratie)
- ✅ Automatische token refresh
- ✅ Error handling

### HttpClientWrapper
Update:
- ✅ Alle GET/POST/DELETE/PATCH aanvragen
- ✅ Voegt automatisch `Authorization: Bearer {token}` header toe
- ✅ Roept JwtTokenManager aan voordat elke request wordt verzonden

### Voorbeeld flow voor OData Sites

```csharp
// 1. SiteService.GetAllSitesAsync() aanroepen
var sites = await siteService.GetAllSitesAsync();

// 2. Achter de schermen:
//    - HttpClientWrapper.GetAsync() wordt aangeroepen
//    - JwtTokenManager checkt: is token verlopen?
//    - Zo nee: voeg token toe aan Authorization header
//    - Zo ja: vraag nieuw token aan van /auth/token
//    - Verzend GET http://localhost:8000/OData/Sites met JWT Bearer token
//    - Ontvang sites data met 200 OK
```

## 🚀 Gebruik in je applicatie

### Bestaande Services werken automatisch

Je hoeft **NIETS** te wijzigen! De token management werkt transparant:

```csharp
// Dit werkt nu automatisch met JWT token:
var sites = await siteService.GetAllSitesAsync();
var customers = await customerService.GetAllCustomersAsync();
var items = await itemService.GetAllItemsAsync();
```

### Custom API calls (als nodig)

```csharp
// Direct OData Service gebruiken:
var response = await oDataService.GetAsync("Sites");
// ↑ JWT token wordt automatisch toegevoegd

// Of HttpClientWrapper:
var http = serviceProvider.GetRequiredService<IHttpClientWrapper>();
var response = await http.GetAsync("http://localhost:8000/OData/Sites");
// ↑ JWT token wordt automatisch toegevoegd
```

## 🔐 Security Notes

### Goed
- ✅ JWT token wordt automatisch vernieuwd
- ✅ Token refresh gebeurt VOOR expiratie (geen gaten)
- ✅ HTTPS wordt aanbevolen in productie
- ✅ Token is in-memory (niet opgeslagen op disk)

### Verbeteringen voor productie
⚠️ Voor echte applicaties zou je kunnen overwegen:
1. **Token in localStorage**: Voor persistentie bij refresh
2. **Refresh Token Rotation**: Aparte refresh tokens
3. **Secure HttpOnly Cookies**: Voor extra veiligheid
4. **Token Expiration Handling**: Logout bij verlopen

## ❌ Troubleshooting

### Token refresh lukt niet
```
[JWT] Token vernieuwen via http://localhost:8000/auth/token
HTTP 404 - JWT token endpoint retourneerde geen geldig token
```
**Oplossing:** Check dat je `/auth/token` endpoint juist is geconfigureerd in `appsettings.json`

### Unauthorized errors (401) op OData endpoints
**Mogelijk:**
1. Token endpoint werkt niet → check `/auth/token` antwoord
2. JWT format niet correct → check of token geldige JWT is
3. Token expiration → check `RefreshThresholdSeconds` waarde

### Debug logging
```csharp
// In HttpClientWrapper:
System.Diagnostics.Debug.WriteLine($"[JWT] Token vernieuwen via {_tokenEndpoint}");
System.Diagnostics.Debug.WriteLine($"[JWT] Token succesvol vernieuwd, expireert op {_tokenExpiredAt:O}");
```

## 📊 Configuration Checklist

- [ ] `appsettings.json` heeft `JwtSettings:TokenEndpoint`
- [ ] Backend API `/auth/token` endpoint werkt en returnt geldig JWT
- [ ] `RefreshThresholdSeconds` juist ingesteld (standaard 60 seconden)
- [ ] HTTPS configuratie (productie)
- [ ] CORS ingesteld op backend voor /auth/token endpoint
- [ ] JWT token expiratie op backend is 15 minuten

## 📝 Bestandswijzigingen

**Nieuw:**
- `JoRPA.Blazor/Services/JwtTokenManager.cs` - Token beheer

**Aangepast:**
- `JoRPA.Blazor/Services/HttpClientWrapper.cs` - JWT headers toevoegen
- `JoRPA.Blazor/Program.cs` - Service registratie
- `JoRPA.Blazor/wwwroot/appsettings.json` - JWT configuratie

## 🔗 Gerelateerde Services

- `ODataService` - Gebruikt automatisch JWT via HttpClientWrapper
- `SiteService` - Gebruikt ODataService
- `CustomerService` - Gebruikt ODataService
- `ItemService` - Gebruikt ODataService
- Alle andere EntityServices erven JWT automatisch

---

**Vragen?** Check de debug output in browser console en/of Visual Studio output window.

