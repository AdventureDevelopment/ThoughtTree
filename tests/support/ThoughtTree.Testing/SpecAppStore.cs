using Fluxor;
using Microsoft.Extensions.DependencyInjection;
using ThoughtTree.Client.App;

namespace ThoughtTree.Testing;

public sealed class SpecAppStore
{
    private readonly ServiceProvider services;

    public SpecAppStore()
    {
        this.services = new ServiceCollection().AddAppStore().BuildServiceProvider();
        var started = this.Get<IStore>().InitializeAsync();
        if (!started.IsCompletedSuccessfully)
        {
            throw new InvalidOperationException("The app store did not start at once.");
        }
    }

    public IDispatcher Dispatcher => this.Get<IDispatcher>();

    public TService Get<TService>()
        where TService : notnull => this.services.GetRequiredService<TService>();
}
