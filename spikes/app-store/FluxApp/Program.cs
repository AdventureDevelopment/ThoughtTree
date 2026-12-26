using AppStore.Components;
using AppStore.Flux;
using AppStore.FluxShell;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<Root>("#app");
builder.Services.AddSingleton(services => Start.From(services.GetRequiredService<NavigationManager>().Uri));
builder.Services.AddFluxVersion(services => services.GetRequiredService<Start>().Ports(services.GetRequiredService<IJSRuntime>()));
await builder.Build().RunAsync();
