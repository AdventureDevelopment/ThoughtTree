using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client;
using ThoughtTree.Client.Adapters;
using ThoughtTree.Client.App;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Outline;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<Root>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddLocalization();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IIdGenerator, RandomIds>();
builder.Services.AddSingleton(services => new TreeStart(
    TutorialTexts.Tree(services.GetRequiredService<IStringLocalizer<TutorialTexts>>()),
    new TitleText(services.GetRequiredService<IStringLocalizer<OutlineTexts>>()[OutlineTexts.Inbox].Value)));
builder.Services.AddSingleton<OutlineScreen>();
builder.Services.AddSingleton<IBrowserPage, BrowserPage>();
builder.Services.AddTransient<KeyboardFocus>();

await builder.Build().RunAsync().ConfigureAwait(false);
