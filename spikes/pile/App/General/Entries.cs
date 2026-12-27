using Contributions.App.Core;
using Contributions.App.Core.Writing;
using Fluxor;
using Microsoft.Extensions.DependencyInjection;

namespace Contributions.App.General;

/// What the start of the app lists: one per feature or part. It alone names what belongs to it.
public interface IEntry
{
    string Name { get; }

    void Register(Registry registry);
}

public static class PlaceNames
{
    public const string PageTop = "page.top";
    public const string PageBody = "page.body";
    public const string PageOver = "page.over";
    public const string PaneTop = "pane.top";
    public const string PaneBody = "pane.body";
    public const string PaneInstead = "pane.instead";
    public const string BarInstead = "bar.instead";

    public static string Over(string contents) => $"over.{contents}";
}

public sealed record Filling(string Place, Type Component);

public sealed class Fillings(IEnumerable<Filling> all)
{
    private readonly ILookup<string, Type> byPlace = all.ToLookup(filling => filling.Place, filling => filling.Component);

    public IEnumerable<Type> For(string place) => this.byPlace[place];
}

public sealed class Registry(IServiceCollection services)
{
    private readonly IServiceCollection services = services;
    private readonly List<Type> types = [];

    public IReadOnlyList<Type> Types => this.types;

    /// Slices and listeners, one by one: Fluxor would otherwise also find those of an entry that was taken off.
    public Registry Hears(params Type[] slicesAndListeners)
    {
        this.types.AddRange(slicesAndListeners);
        return this;
    }

    public Registry Offers<TOffer>()
        where TOffer : class, ICommandOffer => this.Brings<ICommandOffer, TOffer>();

    public Registry Shows<TSource>()
        where TSource : class, IViewSource => this.Brings<IViewSource, TSource>();

    public Registry Decorates<TDecorator>()
        where TDecorator : class, IDecorator => this.Brings<IDecorator, TDecorator>();

    public Registry Marks<TMark>()
        where TMark : class, ITitleMark => this.Brings<ITitleMark, TMark>();

    public Registry Fills(string place, Type component)
    {
        this.services.AddSingleton(new Filling(place, component));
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
    public static IServiceCollection AddApp(this IServiceCollection services, IEnumerable<IEntry> entries)
    {
        var registry = new Registry(services).Hears(typeof(TreeFeature), typeof(TreeReducers), typeof(TreeCommandEffects))
            .Hears(typeof(LinesFeature), typeof(LinesReducers), typeof(LinesEffects)).Brings<LineDisplay>().Brings<Targets>();
        foreach (var entry in entries)
        {
            entry.Register(registry);
        }

        return services
            .AddScoped<TreeStore>()
            .AddScoped<TreeStart>()
            .AddSingleton<Fillings>()
            .AddFluxor(options => options.ScanTypes(registry.Types[0], [.. registry.Types.Skip(1)]));
    }

    /// Not Fluxor's AddMiddleware: that one scans the whole assembly for slices.
    public static IServiceProvider WithTree(this IServiceProvider services)
    {
        services.GetRequiredService<IStore>().AddMiddleware(services.GetRequiredService<TreeStart>());
        return services;
    }
}
