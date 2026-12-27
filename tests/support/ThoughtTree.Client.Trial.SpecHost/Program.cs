using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using ThoughtTree.Client.Trial;
using ThoughtTree.Client.Trial.App.Core;
using ThoughtTree.Client.Trial.SpecHost;

const string without = "#without-";

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<TrialRoot>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddSingleton<IOpenTree>(TrialHooks.Tree);

var fragment = new Uri(builder.Services.BuildServiceProvider().GetRequiredService<NavigationManager>().Uri).Fragment;
var takenOff = fragment.StartsWith(without, StringComparison.Ordinal) ? fragment[without.Length..] : "";
builder.Services.AddTrial([.. Features.All.Where(feature => feature.Name.Value != takenOff), new SampleSheetFeature()]);

var app = builder.Build();
TrialHooks.Services = app.Services;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.CurrentUICulture;
await app.RunAsync();
