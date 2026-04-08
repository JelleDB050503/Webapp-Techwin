using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using DevExpress.Blazor;
using JoRPA.Blazor;
using JoRPA.Blazor.Services;

/// <summary>
/// Configuratie van het opstarten van de applicatie
/// Configureert Blazor WebAssembly-host met:
/// - Root-component (App.razor) gekoppeld aan #app
/// - Serviceregistratie (Singleton en Scoped)
/// - HTTP-clientconfiguratie
/// - DevExpress Blazor-componenten
/// - Configuration loading from appsettings.json
/// </summary>
var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// HTTP-verzoeken met standaardadres inschakelen
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// Registereer applicatieservices
// Singleton-services (gedeelde staat voor hele app-lifetime)
builder.Services.AddSingleton<AppState>();        // Globaal state management
builder.Services.AddSingleton<NotificationService>(); // Toast-meldingen
builder.Services.AddSingleton<LocalizationService>(); // Meertalige stringbronnen

// Scoped-services (één exemplaar per componentenstructuur)
builder.Services.AddScoped<MapsService>();         // Google Maps-integratie
builder.Services.AddScoped(sp => new AuthService(
    sp.GetRequiredService<HttpClient>(),
    builder.Configuration,
    sp.GetRequiredService<ErrorService>()
));                                                  // Authenticatie - now with config support
builder.Services.AddScoped<LoadingService>();      // Loading states management
builder.Services.AddScoped(sp => new ErrorService(
    sp.GetRequiredService<NotificationService>(),
    sp.GetRequiredService<LocalizationService>()
));  // Fout afhandeling
builder.Services.AddScoped(sp => new HttpClientFactory(
    sp.GetRequiredService<HttpClient>(),
    sp.GetRequiredService<ErrorService>(),
    sp.GetRequiredService<LocalizationService>()
)); // HTTP Client factory met retry logica

// Third-party componentbibliotheken
builder.Services.AddDevExpressBlazor();

await builder.Build().RunAsync();
