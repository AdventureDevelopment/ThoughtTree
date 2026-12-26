using System.Text.Json;
using Fluxor;
using LineSpike.Domain;
using Microsoft.Extensions.DependencyInjection;

namespace LineSpike.App.General;

public interface IKept
{
    string Name { get; }

    string Now { get; }
}

public interface IDevice
{
    IReadOnlyDictionary<string, string> Load();

    void Keep(string name, string value);
}

public sealed class Registry(IServiceCollection services)
{
    private readonly List<Type> types = [];

    public IReadOnlyList<Type> Types => this.types;

    public IServiceCollection Services { get; } = services;

    public Registry Hears(params Type[] slicesAndListeners)
    {
        this.types.AddRange(slicesAndListeners);
        return this;
    }

    public Registry Brings<TService>()
        where TService : class
    {
        this.Services.AddScoped<TService>();
        return this;
    }

    /// The same one under another name.
    public Registry As<TService, TImplementation>()
        where TService : class
        where TImplementation : class, TService
    {
        this.Services.AddScoped<TService>(services => services.GetRequiredService<TImplementation>());
        return this;
    }
}

public static class Setup
{
    public static IServiceCollection AddApp(this IServiceCollection services, Action<Registry> variant)
    {
        var registry = new Registry(services).Hears(typeof(SheetsFeature), typeof(SheetsReducers)).Brings<SheetsDisplay>().Brings<TreeStore>().Brings<Start>();
        variant(registry);
        return services.AddFluxor(options => options.ScanTypes(registry.Types[0], [.. registry.Types.Skip(1)]));
    }

    public static IServiceProvider Started(this IServiceProvider services)
    {
        services.GetRequiredService<IStore>().AddMiddleware(services.GetRequiredService<Start>());
        return services;
    }
}

/// Hands Fluxor the tree and what was kept, and keeps what the keepers want kept after every event.
public sealed class Start(TreeStore tree, IDevice device, IServiceProvider services) : Middleware
{
    private const string NotSavedYet = "not-saved-yet";

    private readonly TreeStore tree = tree;
    private readonly IDevice device = device;
    private readonly IServiceProvider services = services;

    public override Task InitializeAsync(IDispatcher dispatcher, IStore store)
    {
        this.tree.Changed += dispatcher.Dispatch;
        var kept = this.device.Load();
        this.tree.Load();
        if (kept.TryGetValue(NotSavedYet, out var events))
        {
            this.tree.Write(JsonSerializer.Deserialize<TreeEvent[]>(events)!);
        }

        dispatcher.Dispatch(new Rehydrated(kept));
        return Task.CompletedTask;
    }

    public override void AfterDispatch(object action)
    {
        this.device.Keep(NotSavedYet, JsonSerializer.Serialize<IEnumerable<TreeEvent>>(this.tree.Unsaved));
        foreach (var kept in this.services.GetServices<IKept>())
        {
            this.device.Keep(kept.Name, kept.Now);
        }
    }
}
