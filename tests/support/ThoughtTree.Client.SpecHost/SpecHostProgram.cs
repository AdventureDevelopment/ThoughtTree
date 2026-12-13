using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.JSInterop;
using ThoughtTree.Client.App;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Testing;

namespace ThoughtTree.Client.SpecHost;

public static class SpecHostProgram
{
    public static async Task Main(string[] args)
    {
        var builder = WebAssemblyHostBuilder.CreateDefault(args);
        Program.AddServices(builder);

        var clock = new SpecClock();
        builder.Services.Replace(ServiceDescriptor.Singleton<TimeProvider>(clock));
        builder.Services.Replace(ServiceDescriptor.Singleton<IIdGenerator, CountingIds>());
        builder.Services.Replace(ServiceDescriptor.Singleton(LoadedState.StartOf));

        var host = builder.Build();
        await SpecHooks.AttachAsync(host.Services.GetRequiredService<IJSRuntime>(), clock).ConfigureAwait(false);
        await host.RunAsync().ConfigureAwait(false);
    }
}
