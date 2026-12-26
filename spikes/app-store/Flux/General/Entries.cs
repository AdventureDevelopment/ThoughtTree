using AppStore.Shared;
using AppStore.Shared.Events;
using AppStore.Shared.Persist;
using AppStore.Shared.Tree;
using Fluxor;
using Microsoft.Extensions.DependencyInjection;

namespace AppStore.Flux.General;

/// What the start of the app lists: one per feature or part. It alone names what belongs to it.
public interface IEntry
{
    string Name { get; }

    void Register(Registry registry);
}

public sealed class Registry(IServiceCollection services)
{
    private readonly IServiceCollection services = services;
    private readonly List<Type> types = [];

    public IReadOnlyList<Type> Types => this.types;

    /// Slices and listeners. They are named one by one: Fluxor would otherwise also find those of an entry that was taken off.
    public Registry Hears(params Type[] slicesAndListeners)
    {
        this.types.AddRange(slicesAndListeners);
        return this;
    }

    public Registry Offers<TOffer>()
        where TOffer : class, ICommandOffer
    {
        this.services.AddScoped<ICommandOffer, TOffer>();
        return this;
    }

    public Registry Fills(string place, Type component, string name = "")
    {
        this.services.AddSingleton(new Filling(place, name, component));
        return this;
    }

    public Registry Says(Words words)
    {
        this.services.AddSingleton(words);
        return this;
    }

    public Registry Brings<TService, TImplementation>()
        where TService : class
        where TImplementation : class, TService
    {
        this.services.AddScoped<TService, TImplementation>();
        return this;
    }

    public Registry Brings<TService>()
        where TService : class
    {
        this.services.AddScoped<TService>();
        return this;
    }
}

public static class AppSetup
{
    public static IServiceCollection AddApp(this IServiceCollection services, Func<IServiceProvider, Ports> ports, IEnumerable<IEntry> entries)
    {
        var registry = new Registry(services).Hears(typeof(TreeFeature), typeof(TreeReducers), typeof(TreeCommandEffects));
        foreach (var entry in entries)
        {
            entry.Register(registry);
        }

        return services
            .AddSingleton(ports)
            .AddSingleton(provider => provider.GetRequiredService<Ports>().Tree)
            .AddSingleton(provider => provider.GetRequiredService<Ports>().Ids)
            .AddSingleton(provider => new SliceSaver(provider.GetRequiredService<Ports>().Storage))
            .AddSingleton<Fillings>()
            .AddScoped<IMiddleware, TreeStart>()
            .AddFluxor(options => options.ScanTypes(registry.Types[0], [.. registry.Types.Skip(1)]));
    }

    /// Not Fluxor's AddMiddleware: that one scans the whole assembly for slices.
    public static IServiceProvider WithMiddleware(this IServiceProvider services)
    {
        var store = services.GetRequiredService<IStore>();
        foreach (var middleware in services.GetServices<IMiddleware>())
        {
            store.AddMiddleware(middleware);
        }

        return services;
    }
}

/// Something that kept states over a restart.
public interface IRemembers
{
    Task<SavedStates> Recall(IStore store);
}

/// A slice names what of it is worth saving, piece by piece, so that a typed letter does not save the ticks again.
public interface ISavedSlice
{
    IReadOnlyList<SavedPiece> Pieces { get; }
}

public sealed record SavedPiece(SavedAs SavedAs, object? Now, Func<object> ToSave);

/// Holds the start back until the tree and the saved states are there.
public sealed class TreeStart(TreeStore tree, IEnumerable<IRemembers> memories) : Middleware
{
    private readonly TreeStore tree = tree;
    private readonly IEnumerable<IRemembers> memories = memories;

    public override async Task InitializeAsync(IDispatcher dispatcher, IStore store)
    {
        this.tree.Arrived += dispatcher.Dispatch;
        await this.tree.Load();
        var saved = this.memories.SingleOrDefault() is { } memory ? await memory.Recall(store) : new SavedStates(new Dictionary<string, object>());
        dispatcher.Dispatch(new Rehydrated(saved, this.tree.Tree));
    }
}
