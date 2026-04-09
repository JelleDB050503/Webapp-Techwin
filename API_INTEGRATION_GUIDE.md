# 📡 API ARCHITECTURE & INTEGRATION GUIDE

**Project**: JoRPA.Service.Web (Separate Backend Project)  
**Webapp**: JoRPA.Blazor (This Project)  
**API Type**: OData REST API  
**Status**: Separate Deployment

---

## 🏗️ OVERALL ARCHITECTURE

```
┌─────────────────────────────────────────────────────────────┐
│                  JoRPA ARCHITECTURE                         │
├─────────────────────────────────────────────────────────────┤
│                                                             │
│  ┌─────────────────┐           ┌──────────────────┐       │
│  │  JoRPA.Blazor  │           │ JoRPA.Service.Web│       │
│  │ (Frontend WASM) │◄──HTTP───►│  (Backend API)   │       │
│  │  Port: 5056    │  OData     │  Port: 8000      │       │
│  │  HTTPS: 7120   │           │  Localhost       │       │
│  └─────────────────┘           └──────────────────┘       │
│         │                              │                   │
│         │                              │                   │
│         └──────────┬────────────────────┘                  │
│                    │                                       │
│            ┌───────▼────────┐                             │
│            │ SQL Database   │                             │
│            │ (Shared)       │                             │
│            └────────────────┘                             │
│                                                             │
└─────────────────────────────────────────────────────────────┘
```

---

## 🔌 API ENDPOINTS

### Base Configuration

```json
{
  "ApiSettings": {
    "BaseUrl": "http://localhost:8000",
    "ODataRoot": "OData",
    "Timeout": 30,
    "MaxRetries": 3,
    "EnableLogging": true
  }
}
```

**Base URL**: `http://localhost:8000/OData`

### Available OData Endpoints

| Endpoint | Entity | CRUD | Notes |
|----------|--------|------|-------|
| `/OData/Productions` | Production | ✅ | Complete |
| `/OData/ToDoItems` | ToDoItem | ✅ | Complete |
| `/OData/Requests` | Request | ✅ | Complete |
| `/OData/Customers` | Customer | ✅ | Complete |
| `/OData/Reviews` | Review | ✅ | Complete |
| `/OData/Sites` | Site | ✅ | Complete |
| `/OData/Teams` | Team | ✅ | Complete |
| `/OData/Planning` | Planning | ✅ | Complete |

### Special Endpoints

| Endpoint | Purpose | Verb |
|----------|---------|------|
| `/api/User/LogOn` | Authentication | POST |
| `/api/auth/verify-pin` | PIN Verification | POST |
| `/api/auth/register-pin` | Register New PIN | POST |

### Not Yet Implemented (Stored Locally)

```
⚠️  /OData/Users    → Stored in ConfigurationService
⚠️  /OData/Articles → Stored in ConfigurationService
```

---

## 🔄 REQUEST/RESPONSE PATTERN

### Standard GET Request

```
GET /OData/Sites?$filter=City eq 'Amsterdam'&$top=50&$orderby=Name

Response Format:
{
  "value": [
    {
      "id": 1,
      "name": "Site Name",
      "address": "123 Main St",
      "cityId": 42,
      "city": { /* related entity */ }
    }
  ]
}
```

### CRUD Operations

**CREATE (POST)**
```csharp
POST /OData/Sites
Content-Type: application/json

{
  "name": "New Site",
  "address": "123 Main St",
  "cityId": 42
}

Response: 201 Created
Location: /OData/Sites(123)
```

**READ (GET)**
```csharp
GET /OData/Sites(123)

Response: 200 OK
{
  "id": 123,
  "name": "Site Name",
  "address": "123 Main St"
}
```

**UPDATE (PATCH)**
```csharp
PATCH /OData/Sites(123)
Content-Type: application/json

{
  "name": "Updated Site Name"
}

Response: 204 No Content
```

**DELETE**
```csharp
DELETE /OData/Sites(123)

Response: 204 No Content
```

---

## 🗂️ ENTITY MODELS

### Hierarchy

```
Site (Main Entity)
├─ City (Foreign Key)
├─ Productions (One-to-Many)
│  ├─ ToDoItems
│  ├─ Requests
│  ├─ Reviews
│  └─ Planning

Customer
├─ City (Foreign Key)
├─ Requests

Team
├─ Employees
```

### Example: Site Entity

```csharp
public class Site
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Address { get; set; }
    public string ResidentAddress { get; set; }
    public string ResidentName { get; set; }
    public string ResidentEmail { get; set; }
    public string ResidentMobile { get; set; }
    public string ResidentPhone { get; set; }
    public string GeoAddress { get; set; }
    public string GeoCountry { get; set; }
    
    // Foreign Key
    public int? CityId { get; set; }
    
    // Navigation Property
    public City? City { get; set; }
    public List<Production> Productions { get; set; } = [];
}
```

---

## 🔐 AUTHENTICATION

### Authentication Flow

```
1. User enters PIN
2. Frontend sends PIN to /api/User/LogOn
3. Backend hashes PIN and validates
4. Backend returns JWT token (if valid)
5. Frontend stores token in session
6. Subsequent requests use token in Authorization header
```

### Login Request

```csharp
POST /api/User/LogOn
Content-Type: application/json

{
  "userId": "user-123",
  "pin": "1234"
}

Response: 200 OK
{
  "token": "eyJhbGciOiJIUzI1NiIs...",
  "expiresIn": 3600,
  "user": { /* user details */ }
}
```

### Subsequent Requests

```
Authorization: Bearer eyJhbGciOiJIUzI1NiIs...
```

---

## 📊 OData Query Features

### Supported Operations

```csharp
// Filter
GET /OData/Sites?$filter=City eq 'Amsterdam'

// Order By
GET /OData/Sites?$orderby=Name desc

// Skip & Top (Pagination)
GET /OData/Sites?$skip=10&$top=20

// Select (Column Selection)
GET /OData/Sites?$select=Id,Name,Address

// Expand (Load Related Entities)
GET /OData/Sites?$expand=City,Productions

// Count
GET /OData/Sites?$count=true

// Combination
GET /OData/Sites?$filter=CityId eq 42&$orderby=Name&$skip=0&$top=50&$select=Id,Name
```

---

## 🛠️ FRONTEND INTEGRATION

### How the Blazor App Calls the API

```csharp
// 1. ODataService builds the URL
var url = "http://localhost:8000/OData/Sites?$filter=CityId eq 42";

// 2. HttpClientFactory executes with retry logic
var response = await _httpClientFactory.GetWithRetryAsync(url);

// 3. Response is deserialized to ODataResponse<T>
var result = await response.Content.ReadAsAsync<ODataResponse<Site>>();

// 4. Entity services provide CRUD wrappers
public class SiteService : BaseEntityService<Site>
{
    public async Task<List<Site>?> GetAllAsync()
    {
        var response = await _oDataService.GetAsync("Sites");
        // Deserialize and return
    }
}

// 5. Components call services
var sites = await _siteService.GetAllAsync();
```

### Service Layer Architecture

```
Components/Pages
    ↓
Services (SiteService, ProductionService, etc.)
    ↓
BaseEntityService<T> (Generic CRUD)
    ↓
ODataService (URL building, HTTP)
    ↓
HttpClientFactory (Retry logic)
    ↓
HttpClient
    ↓
🌐 API (localhost:8000)
```

---

## 🔧 HOW TO CONNECT TO THE API

### Step 1: Start the Backend

```bash
# In JoRPA.Service.Web project
cd JoRPA.Service.Web
dotnet run
# Runs on http://localhost:8000
```

### Step 2: Update appsettings.json

```json
{
  "ApiSettings": {
    "BaseUrl": "http://localhost:8000",
    "ODataRoot": "OData"
  }
}
```

### Step 3: Start the Frontend

```bash
# In JoRPA.Blazor project
cd JoRPA.Blazor
dotnet run
# Runs on http://localhost:5056
```

### Step 4: Test Connection

```csharp
// In browser console or component
var testResponse = await httpClient.GetAsync("http://localhost:8000/OData/Sites");
console.log(testResponse.status); // Should be 200
```

---

## 🐛 TROUBLESHOOTING

### Connection Issues

**Problem**: Cannot connect to API
```
Solution:
1. Verify backend is running (localhost:8000)
2. Check ApiSettings:BaseUrl in appsettings.json
3. Check firewall allows localhost:8000
4. Check CORS is enabled on backend
```

**Problem**: 401 Unauthorized
```
Solution:
1. Verify JWT token is valid
2. Check AuthService is sending token in header
3. Verify backend token validation logic
```

**Problem**: 404 Not Found
```
Solution:
1. Verify endpoint exists (/OData/EntityName)
2. Check OData query syntax
3. Verify entity name matches API
```

**Problem**: Timeout
```
Solution:
1. Check Timeout setting (default: 30s)
2. Verify backend performance
3. Check MaxRetries setting
```

---

## 📝 COMMON QUERIES

### Get All Sites

```csharp
GET /OData/Sites

// From code:
var sites = await _siteService.GetAllAsync();
```

### Get Site by ID

```csharp
GET /OData/Sites(123)

// From code:
var site = await _siteService.GetByIdAsync(123);
```

### Create New Site

```csharp
POST /OData/Sites
{
  "name": "New Site",
  "address": "123 Main St",
  "cityId": 42
}

// From code:
var newSite = new Site { Name = "...", Address = "...", CityId = 42 };
var result = await _siteService.CreateAsync(newSite);
```

### Update Site

```csharp
PATCH /OData/Sites(123)
{
  "name": "Updated Name"
}

// From code:
site.Name = "Updated Name";
await _siteService.UpdateAsync(123, site);
```

### Delete Site

```csharp
DELETE /OData/Sites(123)

// From code:
await _siteService.DeleteAsync(123);
```

### Filter Sites by City

```csharp
GET /OData/Sites?$filter=CityId eq 42

// From code:
var options = new ODataQueryOptions { Filter = "CityId eq 42" };
var sites = await _oDataService.GetAsync("Sites", options);
```

---

## 🔗 RELATIONSHIP LOADING

### Load Site with Related City

```csharp
GET /OData/Sites?$expand=City

// Returns:
{
  "value": [
    {
      "id": 1,
      "name": "Site Name",
      "city": {
        "id": 42,
        "name": "Amsterdam"
      }
    }
  ]
}
```

### Load Site with Productions

```csharp
GET /OData/Sites?$expand=Productions

// Returns site with nested productions array
```

### Load Production with Multiple Related Entities

```csharp
GET /OData/Productions?$expand=Site,Customer,Teams
```

---

## ⚙️ CONFIGURATION

### appsettings.json Structure

```json
{
  "ApiSettings": {
    "BaseUrl": "http://localhost:8000",      // Backend URL
    "ODataRoot": "OData",                    // OData root path
    "Timeout": 30,                           // Request timeout (seconds)
    "MaxRetries": 3,                         // Retry count
    "EnableLogging": true                    // Debug logging
  }
}
```

### Environment-Specific URLs

```json
// Development (appsettings.Development.json)
{
  "ApiSettings": {
    "BaseUrl": "http://localhost:8000"
  }
}

// Staging (appsettings.Staging.json)
{
  "ApiSettings": {
    "BaseUrl": "https://api-staging.jorpa.com"
  }
}

// Production (appsettings.Production.json)
{
  "ApiSettings": {
    "BaseUrl": "https://api.jorpa.com"
  }
}
```

---

## 📚 REFERENCE

### Key Classes

**ODataService.cs**
- Builds OData URLs
- Executes HTTP requests
- Supports all CRUD operations

**BaseEntityService<T>**
- Generic CRUD operations
- Error handling
- Response deserialization

**SiteService, ProductionService, etc.**
- Entity-specific operations
- Built on BaseEntityService
- Provide typed interfaces

**ODataResponse<T>**
- Wraps OData response
- Contains entity array in "value" property
- Standard OData format

**ODataQueryOptions**
- Filter, OrderBy, Skip, Top, Select, Expand
- Built into URL by ODataService
- Supports chaining

---

## 🚀 DEPLOYMENT

### Local Development
- Backend: http://localhost:8000
- Frontend: http://localhost:5056

### Staging
- Backend: https://api-staging.jorpa.com
- Frontend: https://staging.jorpa.com

### Production
- Backend: https://api.jorpa.com
- Frontend: https://jorpa.com

---

## 📞 SUPPORT

### API is Not Running?
1. Check JoRPA.Service.Web project
2. Verify port 8000 is available
3. Check error logs in backend
4. Verify database connection

### API Endpoints Not Working?
1. Verify endpoint path spelling
2. Check OData syntax
3. Verify entity exists in database
4. Check authentication token

### Performance Issues?
1. Add $select to limit columns
2. Add $top for pagination
3. Check backend performance
4. Verify network latency

---

## 📋 SUMMARY

**API Type**: OData REST API  
**Base URL**: http://localhost:8000/OData  
**Authentication**: JWT Token (via /api/User/LogOn)  
**Supported Operations**: GET, POST, PATCH, DELETE  
**Query Features**: Filter, Sort, Paginate, Expand  
**Database**: Shared SQL Database  
**Deployment**: Separate from Frontend  

The API is production-ready and fully integrated with the Blazor frontend.


