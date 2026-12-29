using Fluxor;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.JSInterop;
using ThoughtTree.Client.App;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Testing;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.Specs.Support;

public sealed class ComposedApp : IAsyncDisposable
{
    private const string Address = "https://app.example/";

    private readonly ServiceProvider services;
    private readonly IReadOnlyList<Type> composed;

    public ComposedApp(params IReadOnlyList<IAppPart> parts)
        : this(null, parts)
    {
    }

    public ComposedApp(string? tree, IReadOnlyList<IAppPart> parts)
    {
        var composed = new ServiceCollection().AddLogging();
        Program.AddServices(composed, Address, parts);
        if (tree is not null)
        {
            composed.Replace(ServiceDescriptor.Singleton(new TreeStart(IndentedTree.Parse(tree), new TitleText("Inbox"))));
        }

        this.composed = [.. composed.Select(service => service.ServiceType).Where(type => !type.IsGenericTypeDefinition).Distinct()];
        this.services = composed
            .AddSingleton<IJSRuntime, NoBrowser>()
            .AddSingleton<NavigationManager, StayingWhereItIs>()
            .Replace(ServiceDescriptor.Singleton<TimeProvider>(new SpecClock()))
            .Replace(ServiceDescriptor.Singleton<IIdGenerator>(new CountingIds()))
            .BuildServiceProvider();
    }

    public IServiceProvider Services => this.services;

    public IReadOnlyList<string> Missing() => [.. this.composed.Select(type => Record.Exception(() => this.services.GetServices(type).ToList())).OfType<Exception>().Select(error => error.Message)];

    public async Task StartAsync() => await this.services.GetRequiredService<IStore>().InitializeAsync();

    public void Give(object happened) => this.services.GetRequiredService<IDispatcher>().Dispatch(happened);

    public async Task<string> DrawAsync<TComponent>(Dictionary<string, object?> parameters)
        where TComponent : IComponent
    {
        await using var renderer = new HtmlRenderer(this.services, this.services.GetRequiredService<ILoggerFactory>());
        return await renderer.Dispatcher.InvokeAsync(async () => (await renderer.RenderComponentAsync<TComponent>(ParameterView.FromDictionary(parameters))).ToHtmlString());
    }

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
