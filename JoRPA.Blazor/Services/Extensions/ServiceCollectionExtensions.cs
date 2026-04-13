namespace JoRPA.Blazor.Services.Extensions;

using Microsoft.Extensions.DependencyInjection;
using JoRPA.Blazor.Services;
using JoRPA.Blazor.Services.Interfaces;

/// <summary>
/// Extension methods for IServiceCollection to register application services
/// Provides organized, reusable service registration methods
///
/// USAGE in Program.cs:
/// builder.Services.AddApplicationServices(builder.Configuration);
/// builder.Services.AddDataServices();
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Register core application services
    /// - Singleton services: AppState, NotificationService, LocalizationService
    /// - Scoped services: ErrorService, LoadingService, ConfigurationService
    /// </summary>
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Singleton services (shared across entire application lifetime)
        services.AddSingleton<AppState>();
        services.AddSingleton<NotificationService>();
        services.AddSingleton<LocalizationService>();

        // Scoped services (new instance per component hierarchy)
        services.AddScoped<ConfigurationService>();
        services.AddScoped<LoadingService>();
        services.AddScoped<MapsService>();

        services.AddScoped(sp => new ErrorService(
            sp.GetRequiredService<NotificationService>(),
            sp.GetRequiredService<LocalizationService>()
        ));

        return services;
    }

    /// <summary>
    /// Register HTTP communication services
    /// - HttpClientFactory with retry logic
    /// - Authentication service
    /// </summary>
    public static IServiceCollection AddHttpServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped(sp => new HttpClientFactory(
            sp.GetRequiredService<HttpClient>(),
            sp.GetRequiredService<ErrorService>(),
            sp.GetRequiredService<LocalizationService>()
        ));

        services.AddScoped(sp => new AuthService(
            sp.GetRequiredService<IHttpClientWrapper>(),
            configuration,
            sp.GetRequiredService<IErrorService>()
        ));

        return services;
    }

    /// <summary>
    /// Register OData and entity-specific data access services
    /// - Base OData service for API communication
    /// - CRUD services for each entity type
    /// </summary>
    public static IServiceCollection AddDataServices(this IServiceCollection services)
    {
        // Base OData service
        services.AddScoped<ODataService>();

        // Entity-specific CRUD services
        services.AddScoped<ProductionService>();
        services.AddScoped<SiteService>();
        services.AddScoped<CustomerService>();
        services.AddScoped<ReviewService>();
        services.AddScoped<RequestService>();
        services.AddScoped<TeamService>();
        services.AddScoped<PlanningService>();
        services.AddScoped<ToDoItemService>();

        return services;
    }
}

