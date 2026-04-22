using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.AspNetCore.Components;
// using DevExpress.Blazor;  // TEMPORARILY DISABLED: Causing module loading errors
using JoRPA.Blazor;
using JoRPA.Blazor.Services;
using JoRPA.Blazor.Services.Interfaces;
using JoRPA.Blazor.Services.Mock;

/// <summary>
/// Applicatie opstartconfiguratie
/// Configureert Blazor WebAssembly met dependency injection, HTTP-client en bibliotheken van derden
///
/// SERVICEORGANISATIE:
/// 1. Infrastructuurservices (HTTP, Configuratie, Foutafhandeling)
/// 2. Kernmogelijkheden van de toepassing (Status, Meldingen, Lokalisatie)
/// 3. Gegevenstoegangsservices (OData basisservice)
/// 4. Entiteit-specifieke services (CRUD-operaties per entiteitstype)
/// 5. Integratie van derden (DevExpress)
/// </summary>
var builder = WebAssemblyHostBuilder.CreateDefault(args);

// ============================================================================
// CONFIGURATIEBESTANDEN LADEN
// ============================================================================
// DISABLED: Complex environment-specific config loading caused issues
// Sticking with HTTP for now - CreateDefault() loads base appsettings.json
/*
var http = new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) };
builder.Services.AddScoped(sp => http);

var environment = builder.HostEnvironment.Environment;
try
{
    var envConfigTask = http.GetAsync($"appsettings.{environment}.json");
    envConfigTask.Wait(5000);
    if (envConfigTask.Result.IsSuccessStatusCode)
    {
        var contentTask = envConfigTask.Result.Content.ReadAsStringAsync();
        contentTask.Wait();
        using var jsonDoc = System.Text.Json.JsonDocument.Parse(contentTask.Result);
        builder.Configuration.AddJsonStream(new System.IO.MemoryStream(
            System.Text.Encoding.UTF8.GetBytes(contentTask.Result)
        ));
    }
}
catch
{
    // If environment-specific config fails to load, that's OK
}
*/

// Check of we mock services moeten gebruiken
var useMockService = builder.Configuration.GetValue<bool>("ApiSettings:UseMockService");

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// ============================================================================
// INFRASTRUCTUURSERVICES
// ============================================================================
// HTTP-client met standaard basisadres voor API-communicatie
builder.Services.AddScoped(sp => new HttpClient
{
    BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
});

// HTTP-clientwrapper voor testbaarheid (mocking in unittests mogelijk maken)
builder.Services.AddScoped<IHttpClientWrapper>(sp => new HttpClientWrapper(
    sp.GetRequiredService<HttpClient>()
));

// ============================================================================
// KERNSERVICES VAN DE TOEPASSING (Singleton - gedeeld in de gehele toepassing)
// ============================================================================
builder.Services.AddSingleton<AppState>();              // Globaal statusbeheer
builder.Services.AddSingleton<NotificationService>();   // Tostsysteem voor meldingen
builder.Services.AddSingleton<LocalizationService>();   // Meertalige ondersteuning

// ============================================================================
// GESCPTE SERVICES (Eén exemplaar per componenthiërarchie)
// ============================================================================

// Configuratie & Foutafhandeling
builder.Services.AddScoped<LoadingService>();           // Beheer van laadstatussen
builder.Services.AddScoped(sp => new ErrorService(
    sp.GetRequiredService<NotificationService>(),
    sp.GetRequiredService<LocalizationService>()
));                                                       // Gecentraliseerde foutafhandeling
builder.Services.AddScoped<IErrorService>(sp => sp.GetRequiredService<ErrorService>());

// HTTP-communicatie
builder.Services.AddScoped(sp => new HttpClientFactory(
    sp.GetRequiredService<HttpClient>(),
    sp.GetRequiredService<ErrorService>(),
    sp.GetRequiredService<LocalizationService>()
));                                                       // HTTP-client met logica voor opnieuw proberen

// HTTP-service voor veilige HTTP-operaties
builder.Services.AddScoped<IHttpService>(sp => new HttpService(
    sp.GetRequiredService<IHttpClientWrapper>(),
    sp.GetRequiredService<IErrorService>()
));                                                       // Veilige HTTP-operaties met foutafhandeling

// Verificatie
builder.Services.AddScoped(sp => new AuthService(
    sp.GetRequiredService<IHttpClientWrapper>(),
    builder.Configuration,
    sp.GetRequiredService<IErrorService>()
));                                                       // PIN-gebaseerde verificatie (servervalidatie)

// Externe integraties
builder.Services.AddScoped<MapsService>();              // Google Maps-integratie

// ============================================================================
// GEGEVENSTOEGANGSSERVICES (OData-operaties)
// ============================================================================

// Basis OData-service voor alle API-communicatie
// Kan switchen naar MockODataService via appsettings
if (useMockService)
{
    builder.Services.AddScoped<IODataService, MockODataService>();
    System.Diagnostics.Debug.WriteLine("⚠️ MOCK MODE ENABLED: Using MockODataService with test data");
}
else
{
    builder.Services.AddScoped<ODataService>();
    builder.Services.AddScoped<IODataService>(sp => sp.GetRequiredService<ODataService>());
}

// Entiteit-specifieke services - CRUD-operaties voor elk entiteitstype
builder.Services.AddScoped<ProductionService>();        // Productie-entiteiten
builder.Services.AddScoped<SiteService>();              // Site-entiteiten
builder.Services.AddScoped<CustomerService>();          // Klant-entiteiten
builder.Services.AddScoped<ReviewService>();            // Beoordeling-entiteiten
builder.Services.AddScoped<RequestService>();           // Verzoek-entiteiten
builder.Services.AddScoped<TeamService>();              // Team-entiteiten
builder.Services.AddScoped<PlanningService>();          // Planning-entiteiten
builder.Services.AddScoped<ToDoItemService>();          // ToDoItem-entiteiten

// Gebruiker- en Artikel-entiteiten - registreer als concrete types EN interfaces
builder.Services.AddScoped<UserService>();              // Concrete UserService
builder.Services.AddScoped<IUserService>(sp => sp.GetRequiredService<UserService>()); // Interface mapping
builder.Services.AddScoped<ArticleService>();           // Concrete ArticleService
builder.Services.AddScoped<IArticleService>(sp => sp.GetRequiredService<ArticleService>()); // Interface mapping

// Configuratieservice (gebruikt UserService en ArticleService met fallback naar hardgecodeerde gegevens)
builder.Services.AddScoped(sp => new ConfigurationService(
    sp.GetRequiredService<UserService>(),
    sp.GetRequiredService<ArticleService>()
));

// ============================================================================
// BIBLIOTHEKEN VAN DERDEN
// ============================================================================
// TEMPORARILY DISABLED: DevExpress may be causing initialization errors with .NET 10
// and dynamic module loading. Comment this out if module loading errors persist.
// try
// {
//     builder.Services.AddDevExpressBlazor();
// }
// catch (Exception ex)
// {
//     Console.WriteLine($"Warning: DevExpress Blazor registration failed: {ex.Message}");
// }

// ============================================================================
// BOUWEN EN UITVOEREN - STANDALONE WEBASSEMBLY
// ============================================================================
var host = builder.Build();

// Add global error handling
host.Services.GetRequiredService<NotificationService>();

try
{
    await host.RunAsync();
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Fatal error: {ex}");
    throw;
}

