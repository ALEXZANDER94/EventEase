using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using EventEase;
using EventEase.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });
builder.Services.AddSingleton<BrowserStorage>();
builder.Services.AddSingleton<EventService>();
builder.Services.AddSingleton<UserSessionService>();

var host = builder.Build();

// Load saved state before the first render so pages never show stale or empty data.
// BrowserStorage already handles storage errors, so a failure here just means defaults.
await host.Services.GetRequiredService<EventService>().InitializeAsync();
await host.Services.GetRequiredService<UserSessionService>().InitializeAsync();

await host.RunAsync();
