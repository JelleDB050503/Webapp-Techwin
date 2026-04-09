# Architecture & Code Structure Guide

## Project Overview
**JoRPA.Blazor** is a Blazor WebAssembly application for managing production operations, sites, customers, and reviews with a PIN-based authentication system.

## Directory Structure

### `/Services`
Core business logic and data access layer

#### `/Services/Base`
- **BaseEntityService.cs** - Generic base class providing common CRUD operations
  - Generic type parameter: `where TEntity : class`
  - Methods: `GetAllAsync()`, `GetByIdAsync()`, `UpdateAsync()`, `CreateAsync()`, `DeleteAsync()`
  - Handles error handling and response deserialization automatically

#### `/Services/Extensions`
- **ServiceCollectionExtensions.cs** - Dependency injection configuration helpers
  - `AddApplicationServices()` - Register core app services
  - `AddHttpServices()` - Register HTTP and auth services
  - `AddDataServices()` - Register data access services

#### Core Services
- **ODataService.cs** - Low-level OData API communication
  - Builds OData URLs with query options
  - Handles HTTP requests (GET, POST, PATCH, DELETE)
  - Integrates with HttpClientFactory for retries

- **ErrorService.cs** - Centralized error handling
  - Creates structured AppError objects
  - Manages error history
  - Integrates with NotificationService for user feedback

- **HttpClientFactory.cs** - HTTP client with retry logic
  - Implements retry policy for network failures
  - Automatic error handling
  - Request/response logging

- **AuthService.cs** - PIN-based authentication
  - Handles PIN registration and verification
  - Communicates with backend API
  - Configuration-based API URL management

- **NotificationService.cs** - Toast notification system
  - Show error, warning, info, success messages
  - Configurable durations
  - Notification history

- **LocalizationService.cs** - Multi-language support
  - Manages string resources
  - Language switching

- **AppState.cs** - Global application state
  - Current user
  - Authentication status
  - Global flags and settings

- **LoadingService.cs** - Loading states
  - Track operation completion
  - Global loading indicators

- **ConfigurationService.cs** - Application configuration
  - Reads from appsettings.json
  - Provides runtime configuration

#### Entity Services (Refactored)
All entity services inherit from `BaseEntityService<T>` and provide CRUD operations:
- **ProductionService** - Production entities
- **SiteService** - Site entities
- **CustomerService** - Customer entities
- **ReviewService** - Review entities
- **RequestService** - Request entities
- **TeamService** - Team entities
- **PlanningService** - Planning entities
- **ToDoItemService** - ToDoItem entities

### `/Models`
Data transfer objects and domain models

- **ApiModels.cs** - API entities from OData backend
  - Production, Site, Customer, Review, Request
  - Team, Planning, City, CityLanguage, Employee
  - ParameterProductionToDoItem, AuthTokenResponse
  - ODataQueryOptions, ODataResponse<T>

- **AppModels.cs** - Application domain models
  - User, InstallationItem, Note, Material
  - Enums: ProjectType, WorksiteStatus, ItemStatus, ItemType

- **CameraModels.cs** - Camera capture related models
- **PhotoModels.cs** - Photo storage and display models

### `/Components`
Reusable Blazor components

- **CameraCapture.razor** - Camera/photo capture functionality
- **SignaturePad.razor** - Digital signature capture
- **TabsContainer.razor** - Tabbed interface
- **NotificationContainer.razor** - Toast notification display
- **ErrorBoundary.razor** - Error boundary for error handling

### `/Pages`
Page components (routes)

- **Home.razor** - Application home page
- **Dashboard.razor** - Main dashboard
- **RoleSelection.razor** - Role/user selection
- **ItemRegistration.razor** - Register installation items
- **WorksiteDetail.razor** - Detailed worksite information
- **Report.razor** - Reports page
- **Signature.razor** - Digital signature page
- Weather, Counter, Error pages, etc.

### `/Layout`
Layout components

- **MainLayout.razor** - Root application layout
- **NavMenu.razor** - Navigation menu

### `/Constants`
Application constants and helpers

- **AppConstants.cs** - Application-wide constants
  - PIN validation rules and messages
  - Max login attempts, lockout duration
  - Error and success messages

### `/Utilities`
Helper classes and utilities

- **InputValidator.cs** - Form validation
- **A11yHelper.cs** - Accessibility helpers
- **ErrorMessages.cs** - Error message definitions

### `/wwwroot`
Static assets

- **appsettings.json** - Application configuration
- **index.html** - Main HTML page
- **favicon.png** - Browser icon
- **css/** - Stylesheets
- **js/** - JavaScript files

## Service Lifetimes

### Singleton (Shared across entire application)
- **AppState** - Global state
- **NotificationService** - Toast system
- **LocalizationService** - Language resources

### Scoped (New instance per component hierarchy)
- **ConfigurationService** - App configuration
- **LoadingService** - Loading states
- **ErrorService** - Error handling
- **HttpClientFactory** - HTTP client with retries
- **AuthService** - PIN authentication
- **MapsService** - Google Maps
- **ODataService** - API base service
- **Entity Services** - CRUD for each entity type

## Request Flow

### Typical API Request Flow
```
Component/Page
    ↓
Entity Service (e.g., ProductionService)
    ↓
BaseEntityService (CRUD logic)
    ↓
ODataService (Build URL, execute request)
    ↓
HttpClientFactory (Send request with retry)
    ↓
Backend API
    ↓
Response deserialization
    ↓
Error handling (if needed)
    ↓
Component callback/notification
```

### Error Handling Flow
```
Exception occurs
    ↓
ErrorService.HandleError()
    ↓
Create AppError object
    ↓
Add to error history
    ↓
Trigger OnErrorOccurred event
    ↓
Show notification to user
    ↓
Log to console (debug)
```

## Design Patterns Used

### 1. **Service Locator Pattern**
- Dependency injection via constructor
- Services resolve dependencies from DI container

### 2. **Repository Pattern**
- BaseEntityService acts as generic repository
- Abstracts data access logic
- Entity services implement CRUD operations

### 3. **Factory Pattern**
- HttpClientFactory creates configured HTTP clients
- Handles retry logic and error handling

### 4. **Observer Pattern**
- ErrorService events notify subscribers
- NotificationService listeners receive notifications

### 5. **Singleton Pattern**
- AppState, NotificationService, LocalizationService
- Shared across entire application

### 6. **Template Method Pattern**
- BaseEntityService defines algorithm structure
- Entity services customize entity-specific behavior

## Adding New Entity Service

### Step 1: Create Entity Model (if needed)
Add to `Models/ApiModels.cs`:
```csharp
public class MyEntity
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    // ... properties
}
```

### Step 2: Create Entity Service
Create `Services/MyEntityService.cs`:
```csharp
namespace JoRPA.Blazor.Services;

using JoRPA.Blazor.Models;
using JoRPA.Blazor.Services.Base;

public sealed class MyEntityService : BaseEntityService<MyEntity>
{
    public MyEntityService(ODataService oDataService, ErrorService errorService)
        : base(oDataService, errorService, "MyEntities")
    {
    }
    
    // Add custom methods as needed
}
```

### Step 3: Register Service
Add to `Program.cs` or `ServiceCollectionExtensions.cs`:
```csharp
builder.Services.AddScoped<MyEntityService>();
```

### Step 4: Use in Component
```csharp
@inject MyEntityService MyEntityService

@code {
    private List<MyEntity>? items;
    
    protected override async Task OnInitializedAsync()
    {
        items = await MyEntityService.GetAllAsync();
    }
}
```

## Best Practices

1. **Error Handling**: Always let services handle errors, don't catch exceptions in components
2. **Loading States**: Use LoadingService to show loading indicators
3. **Configuration**: Read from appsettings.json via ConfigurationService
4. **Notifications**: Use NotificationService for user feedback
5. **State Management**: Use AppState for global state
6. **Localization**: Use LocalizationService for user-facing strings
7. **API Calls**: Use entity services, not ODataService directly
8. **Testing**: Services are designed to be testable with mocked dependencies

## Configuration (appsettings.json)

```json
{
  "ApiSettings": {
    "BaseUrl": "https://api.example.com",
    "ODataRoot": "OData"
  }
}
```

## Deployment Considerations

- Services are registered in DI container once at startup
- Scoped services create new instances per request
- Singleton services persist across all requests
- HttpClientFactory manages connection pooling
- Error history is kept in memory (cleared on app restart)


