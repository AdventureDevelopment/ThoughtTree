using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.JSInterop;
using ThoughtTree.Client.Adapters;
using ThoughtTree.Client.App;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Formatting;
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
        builder.Services.Replace(ServiceDescriptor.Transient(services => services.GetRequiredService<SpecRun>().Build));
        builder.Services.Replace(ServiceDescriptor.Transient(services => services.GetRequiredService<SpecRun>().Start));
        builder.Services.MakeTheAppStoreAnewInEachRun();
        MakeAnewInEachRun<TreeInMemory>(builder.Services);
        MakeAnewInEachRun<OutlineScreen>(builder.Services);
        MakeAnewInEachRun<NoteFormatting>(builder.Services);
        MakeAnewInEachRun<AppLog>(builder.Services);
        MakeAnewInEachRun<PictureLog>(builder.Services);
        MakeAnewInEachRun<ActionLog>(builder.Services);
        MakeAnewInEachRun<PageLog>(builder.Services);
        MakeAnewInEachRun<FeatureLog>(builder.Services);
        builder.Services.Replace(ServiceDescriptor.Transient<IPageVisibility>(services => services.GetRequiredService<SpecRun>().Part<PageVisibilityEvents>()));

        var host = builder.Build();
        await SpecHooks.AttachAsync(host.Services.GetRequiredService<IJSRuntime>(), host.Services.GetRequiredService<SpecRun>()).ConfigureAwait(false);
        await host.RunAsync().ConfigureAwait(false);
    }

    private static void MakeAnewInEachRun<TPart>(IServiceCollection services)
        where TPart : class =>
        services.Replace(ServiceDescriptor.Transient(provider => provider.GetRequiredService<SpecRun>().Part<TPart>()));
}
