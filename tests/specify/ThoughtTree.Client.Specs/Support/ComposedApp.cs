using Fluxor;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.JSInterop;
using ThoughtTree.Client.App;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Testing;

namespace ThoughtTree.Client.Specs.Support;

public sealed class ComposedApp : IAsyncDisposable
{
    private const string Address = "https://app.example/";

    private readonly ServiceProvider services;

    public ComposedApp(params IReadOnlyList<IAppPart> parts)
    {
        var composed = new ServiceCollection().AddLogging();
        Program.AddServices(composed, Address, parts);
        this.services = composed
            .AddSingleton<IJSRuntime, NoBrowser>()
            .AddSingleton<NavigationManager, StayingWhereItIs>()
            .Replace(ServiceDescriptor.Singleton<TimeProvider>(new SpecClock()))
            .Replace(ServiceDescriptor.Singleton<IIdGenerator>(new CountingIds()))
            .BuildServiceProvider();
    }

    public IServiceProvider Services => this.services;

    public async Task StartAsync() => await this.services.GetRequiredService<IStore>().InitializeAsync();

    public void Give(object happened) => this.services.GetRequiredService<IDispatcher>().Dispatch(happened);

    public async ValueTask DisposeAsync() => await this.services.DisposeAsync();

    private sealed class NoBrowser : IJSRuntime
    {
        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, object?[]? args) => ValueTask.FromResult<TValue>(default!);

        public ValueTask<TValue> InvokeAsync<TValue>(string identifier, CancellationToken cancellationToken, object?[]? args) => ValueTask.FromResult<TValue>(default!);
    }

    private sealed class StayingWhereItIs : NavigationManager
    {
        public StayingWhereItIs() => this.Initialize(Address, Address);
    }
}
