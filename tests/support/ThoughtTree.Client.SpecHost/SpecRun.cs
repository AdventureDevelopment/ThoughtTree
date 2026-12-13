using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Testing;

namespace ThoughtTree.Client.SpecHost;

public sealed class SpecRun
{
    private readonly IServiceProvider services;
    private LoadedState state;
    private OutlineScreen? screen;

    public SpecRun(IServiceProvider services)
    {
        this.services = services;
        this.state = LoadedState.ReadFrom((IJSInProcessRuntime)services.GetRequiredService<IJSRuntime>());
    }

    public event Action? Stopping;

    public event Action? Started;

    public SpecClock Clock { get; private set; } = new();

    public CountingIds Ids { get; private set; } = new();

    public OutlineScreen Screen => this.screen ??= new OutlineScreen(this.Clock, this.Ids, this.state.StartIn(this.services));

    public void StartAgainWith(LoadedState loaded)
    {
        this.Stopping?.Invoke();
        this.state = loaded;
        this.Clock = new SpecClock();
        this.Ids = new CountingIds();
        this.screen = null;
        this.Started?.Invoke();
    }
}
