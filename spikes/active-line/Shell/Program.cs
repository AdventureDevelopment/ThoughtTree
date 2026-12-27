using LineSpike.App.General;
using LineSpike.App.Harness;
using LineSpike.Shell;
using LineSpike.Shell.A;
using LineSpike.Shell.General;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.JSInterop;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<Root>("#app");
var browser = (IJSInProcessRuntime)builder.Services.BuildServiceProvider().GetRequiredService<IJSRuntime>();
var (register, page) = new Uri(browser.Invoke<string>("spike.address")).Query switch
{
    "?A" => ((Action<Registry>)LineSpike.App.A.Entries.Register, typeof(LineSpike.Shell.A.Page)),
    "?C" => (LineSpike.App.C.Entries.Register, typeof(LineSpike.Shell.C.Page)),
    "?D" => (LineSpike.App.D.Entries.Register, typeof(LineSpike.Shell.D.Page)),
    _ => (LineSpike.App.B.Entries.Register, typeof(LineSpike.Shell.B.Page)),
};
Harness.Page = page;
builder.Services
    .AddScoped<Memory>().AddScoped<LocalStorage>().AddScoped<ITreeLog>(services => services.GetRequiredService<LocalStorage>())
    .AddScoped<IDevice>(services => services.GetRequiredService<LocalStorage>()).AddScoped<INames, Names>()
    .AddSingleton(new LinePlaces(new Dictionary<string, Type> { ["outline-gap"] = typeof(LineInOutlineField), ["capture-gap"] = typeof(LineInCaptureField), ["heading-field"] = typeof(LineInHeadingField) }))
    .AddApp(register);
var host = builder.Build();
Harness.Services = host.Services.Started();
await host.RunAsync();
