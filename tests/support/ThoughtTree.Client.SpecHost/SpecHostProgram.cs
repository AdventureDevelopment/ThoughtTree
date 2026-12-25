using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.JSInterop;
using ThoughtTree.Client.App;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.SpecHost;

public static class SpecHostProgram
{
    public static async Task Main(string[] args)
    {
        var builder = WebAssemblyHostBuilder.CreateDefault(args);
        Program.AddServices(builder);
        SpecRoot.TakeThePlaceOfRoot(builder.RootComponents);

        builder.Services.AddSingleton<SpecRun>();
        builder.Services.Replace(ServiceDescriptor.Transient<TimeProvider>(services => services.GetRequiredService<SpecRun>().Clock));
        builder.Services.Replace(ServiceDescriptor.Transient<IIdGenerator>(services => services.GetRequiredService<SpecRun>().Ids));
        builder.Services.Replace(ServiceDescriptor.Transient(services => services.GetRequiredService<SpecRun>().Screen));

        builder.Services.Replace(ServiceDescriptor.Transient(services => services.GetRequiredService<SpecRun>().Log));
        builder.Services.Replace(ServiceDescriptor.Transient(services => services.GetRequiredService<SpecRun>().Actions));
        builder.Services.Replace(ServiceDescriptor.Transient(services => services.GetRequiredService<SpecRun>().Reports));
        builder.Services.Replace(ServiceDescriptor.Transient(services => services.GetRequiredService<SpecRun>().Build));

        var host = builder.Build();
        await SpecHooks.AttachAsync(host.Services.GetRequiredService<IJSRuntime>(), host.Services.GetRequiredService<SpecRun>()).ConfigureAwait(false);
        await host.RunAsync().ConfigureAwait(false);
    }
}
