using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using DevExpress.Blazor;
using JoRPA.Blazor;
using JoRPA.Blazor.Services;
using JoRPA.Blazor.Services.Interfaces;

/// <summary>
/// Application Startup Configuration
/// Configures Blazor WebAssembly with dependency injection, HTTP client, and third-party libraries
///
/// SERVICE ORGANIZATION:
/// 1. Infrastructure services (HTTP, Configuration, Error handling)
/// 2. Core application services (State, Notifications, Localization)
/// 3. Data access services (OData base service)
/// 4. Entity-specific services (CRUD operations per entity)
/// 5. Third-party integrations (DevExpress)
/// </summary>
var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// ============================================================================
// INFRASTRUCTURE SERVICES
// ============================================================================
// HTTP client with default base address for API communication
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
});

// HTTP client wrapper for testability (enables mocking in unit tests)
builder.Services.AddScoped<IHttpClientWrapper>(sp => new HttpClientWrapper(
    sp.GetRequiredService<HttpClient>()
));

// ============================================================================
// CORE APPLICATION SERVICES (Singleton - shared across entire application)
// ============================================================================
builder.Services.AddSingleton<AppState>();              // Global state management
builder.Services.AddSingleton<NotificationService>();   // Toast notifications system
builder.Services.AddSingleton<LocalizationService>();   // Multi-language support

// ============================================================================
// SCOPED SERVICES (One instance per component hierarchy)
// ============================================================================

// Configuration & Error Handling
builder.Services.AddScoped<LoadingService>();           // Loading states management
builder.Services.AddScoped(sp => new ErrorService(
    sp.GetRequiredService<NotificationService>(),
    sp.GetRequiredService<LocalizationService>()
));                                                       // Centralized error handling
builder.Services.AddScoped<IErrorService>(sp => sp.GetRequiredService<ErrorService>());

// HTTP Communication
builder.Services.AddScoped(sp => new HttpClientFactory(
    sp.GetRequiredService<HttpClient>(),
    sp.GetRequiredService<ErrorService>(),
    sp.GetRequiredService<LocalizationService>()
));                                                       // HTTP client with retry logic

// HTTP service for safe HTTP operations
builder.Services.AddScoped<IHttpService>(sp => new HttpService(
    sp.GetRequiredService<IHttpClientWrapper>(),
    sp.GetRequiredService<IErrorService>()
));                                                       // Safe HTTP operations with error handling

// Authentication
builder.Services.AddScoped(sp => new AuthService(
    sp.GetRequiredService<IHttpClientWrapper>(),
    builder.Configuration,
    sp.GetRequiredService<IErrorService>()
));                                                       // PIN-based authentication (server-side validation)

// External Integrations
builder.Services.AddScoped<MapsService>();              // Google Maps integration

// ============================================================================
// DATA ACCESS SERVICES (OData operations)
// ============================================================================

// Base OData service for all API communication
builder.Services.AddScoped<ODataService>();
builder.Services.AddScoped<IODataService>(sp => sp.GetRequiredService<ODataService>());

// Entity-specific services - CRUD operations for each entity type
builder.Services.AddScoped<ProductionService>();        // Production entities
builder.Services.AddScoped<SiteService>();              // Site entities
builder.Services.AddScoped<CustomerService>();          // Customer entities
builder.Services.AddScoped<ReviewService>();            // Review entities
builder.Services.AddScoped<RequestService>();           // Request entities
builder.Services.AddScoped<TeamService>();              // Team entities
builder.Services.AddScoped<PlanningService>();          // Planning entities
builder.Services.AddScoped<ToDoItemService>();          // ToDoItem entities
builder.Services.AddScoped<IUserService, UserService>();              // User entities (replaces hardcoded ConfigurationService data)
builder.Services.AddScoped<IArticleService,ArticleService>();
builder.Services.AddScoped<IErrorService,ErrorService>(); // Article entities (replaces hardcoded ConfigurationService data)

// Configuration service (uses UserService and ArticleService with fallback to hardcoded data)
builder.Services.AddScoped(sp => new ConfigurationService(
    sp.GetRequiredService<UserService>(),
    sp.GetRequiredService<ArticleService>()
));

// ============================================================================
// THIRD-PARTY LIBRARIES
// ============================================================================
builder.Services.AddDevExpressBlazor();

// ============================================================================
// BUILD AND RUN
// ============================================================================
await builder.Build().RunAsync();


