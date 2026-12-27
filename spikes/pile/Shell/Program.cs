using Contributions.App.Core.Writing;
using Contributions.App.Features.Where;
using Contributions.App.General;
using Contributions.App.Harness;
using Contributions.Shell;
using Contributions.Shell.Adapters;
using Contributions.Shell.Features.Outline;
using Contributions.Shell.Harness;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<Root>("#app");

// "?items=1000": that many items in one level; "&rows=near": only those near the screen; "&titles=mixed": some take two lines; "?without=search": without that entry; "&with=where": the contributor added last.
var address = ((IJSInProcessRuntime)builder.Services.BuildServiceProvider().GetRequiredService<IJSRuntime>()).Invoke<string>("spike.address");
var asked = new Uri(address).Query.TrimStart('?').Split('&').Select(part => part.Split('=')).Where(part => part.Length == 2).ToDictionary(part => part[0], part => part[1]);
builder.Services
    .AddScoped(_ => new Memory(asked.TryGetValue("items", out var items) ? int.Parse(items) : null, asked.GetValueOrDefault("titles") == "mixed"))
    .AddScoped<ITreeLog>(services => services.GetRequiredService<Memory>())
    .AddScoped<INames>(services => services.GetRequiredService<Memory>())
    .AddScoped<IPageVisibility, PageVisibility>()
    .AddSingleton(new RowDrawing(asked.GetValueOrDefault("rows") == "near" ? RowDrawingKind.NearTheScreen : RowDrawingKind.EveryRow))
    .AddApp([.. AppEntries.Parts.Concat(AppEntries.Features).Where(entry => entry.Name != asked.GetValueOrDefault("without")), .. asked.GetValueOrDefault("with") == "where" ? [new WhereEntry()] : Array.Empty<IEntry>(), new HarnessEntry()]);
var host = builder.Build();
host.Services.WithTree();
await host.RunAsync();
