using AppStore.Components;
using AppStore.Own;
using AppStore.OwnShell;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<Root>("#app");
builder.Services.AddSingleton(services => Start.From(services.GetRequiredService<NavigationManager>().Uri));
builder.Services.AddSingleton(services => new OwnApp(services.GetRequiredService<Start>().Ports(services.GetRequiredService<IJSRuntime>())));
var host = builder.Build();
await host.Services.GetRequiredService<OwnApp>().Start();
await host.RunAsync();
