using Fluxor;
using Microsoft.Extensions.DependencyInjection;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Parts.History;
using ThoughtTree.Client.App.Parts.Logging;
using ThoughtTree.Client.App.Parts.Menus;
using ThoughtTree.Client.App.Parts.Message;
using ThoughtTree.Client.App.Parts.Sheets;

namespace ThoughtTree.Client.App;

public static class AppStoreSetup
{
    private static readonly IReadOnlyList<IAppPart> Parts = [new MessagePart(), new SheetsPart(), new HistoryPart(), new LoggingPart(), new MenusPart(), new CoveredScreenPart(), new ScreenLogPart()];

    public static IServiceCollection AddAppStore(this IServiceCollection services, IEnumerable<IAppPart> features)
    {
        var registry = new PartsRegistry(services);
        foreach (var part in Parts.Concat(features))
        {
            part.Register(registry);
        }

        return services
            .AddSingleton<ListenerErrors>()
            .AddSingleton<ITreeReading>(provider => provider.GetRequiredService<TreeInMemory>())
            .AddSingleton<ITreeWriting>(provider => provider.GetRequiredService<TreeInMemory>())
            .AddFluxor(options => options.WithLifetime(StoreLifetime.Singleton).ScanTypes(registry.SlicesAndListeners[0], [.. registry.SlicesAndListeners.Skip(1)]));
    }
}
