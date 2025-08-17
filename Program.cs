using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using EventEase;
using EventEase.Services; 


var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

builder.Services.AddScoped<UserSessionService>();
builder.Services.AddSingleton<AttendanceService>();
builder.Logging.SetMinimumLevel(LogLevel.Debug);
builder.Services.AddScoped<EventEase.Services.UserSessionService>();
builder.Services.AddScoped<EventEase.Services.AttendanceService>();

await builder.Build().RunAsync();