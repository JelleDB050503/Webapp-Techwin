using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using DevExpress.Blazor;
using JoRPA.Blazor;
using JoRPA.Blazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddSingleton<AppState>();
builder.Services.AddSingleton<NotificationService>();
builder.Services.AddSingleton<LocalizationService>();
builder.Services.AddScoped<MapsService>();
builder.Services.AddDevExpressBlazor();

await builder.Build().RunAsync();
