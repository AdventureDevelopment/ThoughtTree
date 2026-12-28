using Fluxor;
using Microsoft.Extensions.DependencyInjection;
using ThoughtTree.Client.App;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Testing;

public sealed class SpecApp
{
    private readonly ServiceProvider services;

    public SpecApp(TimeProvider time, TreeStart start, FeatureLog log)
    {
        this.services = new ServiceCollection()
            .AddSingleton(time)
            .AddSingleton<IIdGenerator, CountingIds>()
            .AddSingleton(start)
            .AddSingleton(log)
            .AddSingleton<TreeInMemory>()
            .AddSingleton<OutlineScreen>()
            .AddAppStore([])
            .BuildServiceProvider();
        var started = this.Get<IStore>().InitializeAsync();
        if (!started.IsCompletedSuccessfully)
        {
            throw new InvalidOperationException("The app store did not start at once.");
        }
    }

    public OutlineScreen Screen => this.Get<OutlineScreen>();

    public TService Get<TService>()
        where TService : notnull => this.services.GetRequiredService<TService>();
}
