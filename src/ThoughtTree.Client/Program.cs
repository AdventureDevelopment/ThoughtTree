using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using ThoughtTree.Client;
using ThoughtTree.Client.Adapters;
using ThoughtTree.Client.App;
using ThoughtTree.Client.App.Outline;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<Root>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddLocalization();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IIdGenerator, RandomIds>();
builder.Services.AddSingleton(TutorialTree.Empty);
builder.Services.AddSingleton<OutlineScreen>();

await builder.Build().RunAsync().ConfigureAwait(false);
