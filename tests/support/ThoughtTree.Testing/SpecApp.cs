using System.Runtime.ExceptionServices;
using Fluxor;
using Microsoft.Extensions.DependencyInjection;
using ThoughtTree.Client.App;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Files;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Testing;

public sealed class SpecApp
{
    private readonly ServiceProvider services;
    private readonly Queue<Exception> errors = [];

    public SpecApp(TimeProvider time, TreeStart start, FeatureLog log, IReadableFiles files, params IAppPart[] features)
    {
        this.services = new ServiceCollection()
            .AddSingleton(time)
            .AddSingleton<IIdGenerator, CountingIds>()
            .AddSingleton(start)
            .AddSingleton(log)
            .AddSingleton(files)
            .AddSingleton<TreeInMemory>()
            .AddSingleton<OutlineScreen>()
            .AddAppStore([.. FeaturesOfTheApp(), .. features])
            .BuildServiceProvider();
        var started = this.Get<IStore>().InitializeAsync();
        if (!started.IsCompletedSuccessfully)
        {
            throw new InvalidOperationException("The app store did not start at once.");
        }

        this.Get<ListenerErrors>().Happened += this.errors.Enqueue;
    }

    public OutlineScreen Screen => this.Get<OutlineScreen>();

    public void Give(object command)
    {
        this.Get<IDispatcher>().Dispatch(command);
        this.ThrowWhatAListenerThrew();
    }

    public void ThrowWhatAListenerThrew()
    {
        if (this.errors.TryDequeue(out var error))
        {
            ExceptionDispatchInfo.Capture(error).Throw();
        }
    }

    public TService Get<TService>()
        where TService : notnull => this.services.GetRequiredService<TService>();

    private static IEnumerable<IAppPart> FeaturesOfTheApp() =>
        typeof(IAppPart).Assembly.GetExportedTypes().Where(type => type.IsClass && type.IsAssignableTo(typeof(IAppPart))).Select(type => (IAppPart)Activator.CreateInstance(type)!);
}
