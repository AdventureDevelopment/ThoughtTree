using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Testing;

namespace ThoughtTree.Client.SpecHost;

public sealed class SpecRun
{
    private readonly IServiceProvider services;
    private readonly Dictionary<ServiceDescriptor, object> partsByService = [];
    private readonly Dictionary<Type, object> parts = [];
    private LoadedState state;

    public SpecRun(IServiceProvider services)
    {
        this.services = services;
        this.state = LoadedState.ReadFrom((IJSInProcessRuntime)services.GetRequiredService<IJSRuntime>());
    }

    public event Action? Stopping;

    public event Action? Started;

    public SpecClock Clock { get; private set; } = new();

    public CountingIds Ids { get; private set; } = new();

    public AppBuild Build => this.state.Build;

    public TreeStart Start => this.state.StartIn(this.services);

    public TPart Part<TPart>()
        where TPart : class
    {
        if (!this.parts.TryGetValue(typeof(TPart), out var part))
        {
            part = ActivatorUtilities.CreateInstance<TPart>(this.services);
            this.parts.Add(typeof(TPart), part);
        }

        return (TPart)part;
    }

    public object Part(ServiceDescriptor service)
    {
        if (!this.partsByService.TryGetValue(service, out var part))
        {
            part = service.ImplementationFactory is { } factory ? factory(this.services) : ActivatorUtilities.CreateInstance(this.services, service.ImplementationType!);
            this.partsByService.Add(service, part);
        }

        return part;
    }

    public void StartAgainWith(LoadedState loaded)
    {
        this.Stopping?.Invoke();
        this.state = loaded;
        this.Clock = new SpecClock();
        this.Ids = new CountingIds();
        this.parts.Clear();
        this.partsByService.Clear();
        this.Started?.Invoke();
    }
}
