using AppStore.Components;
using AppStore.Flux.General;
using AppStore.FluxShell;
using AppStore.FluxShell.Harness;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<Root>("#app");
var start = Start.From(((IJSInProcessRuntime)builder.Services.BuildServiceProvider().GetRequiredService<IJSRuntime>()).Invoke<string>("deviceStore.address"));
builder.Services.AddApp(
    services => start.Ports(services.GetRequiredService<IJSRuntime>()),
    [.. AppEntries.Parts.Concat(AppEntries.Features).Where(entry => entry.Name != start.Without), new HarnessEntry()]);
var host = builder.Build();
host.Services.WithMiddleware();
await host.RunAsync();
