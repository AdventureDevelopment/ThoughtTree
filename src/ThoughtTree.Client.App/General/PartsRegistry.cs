using Microsoft.Extensions.DependencyInjection;

namespace ThoughtTree.Client.App.General;

public sealed class PartsRegistry
{
    private readonly List<Type> slicesAndListeners = [];

    internal PartsRegistry(IServiceCollection services) => this.Services = services;

    internal IServiceCollection Services { get; }

    internal IReadOnlyList<Type> SlicesAndListeners => this.slicesAndListeners;

    public PartsRegistry Fills(PlaceName place, Type component)
    {
        this.Services.AddSingleton(new Filling(place, component));
        return this;
    }

    public PartsRegistry Brings<TService>(TService service)
        where TService : class
    {
        this.Services.AddSingleton(service);
        return this;
    }

    internal PartsRegistry Offers(IItemCommand command) => this.Brings(command);

    internal PartsRegistry Hears(params Type[] types)
    {
        this.slicesAndListeners.AddRange(types);
        return this;
    }
}
