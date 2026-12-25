using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Testing;

namespace ThoughtTree.Client.SpecHost;

public sealed class SpecRun
{
    private readonly IServiceProvider services;
    private LoadedState state;
    private OutlineScreen? screen;
    private AppLog? log;
    private ActionLog? actions;
    private PageLog? reports;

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

    public AppLog Log => this.log ??= new AppLog(this.Clock, this.Ids, this.services.GetRequiredService<ILogStore>(), this.Build);

    public ActionLog Actions => this.actions ??= new ActionLog(this.Log, this.services.GetRequiredService<IPageReports>());

    public PageLog Reports => this.reports ??= new PageLog(this.Log, this.Actions, this.Clock);

    public OutlineScreen Screen => this.screen ??= new OutlineScreen(this.Clock, this.Ids, this.state.StartIn(this.services), this.Actions);

    public void StartAgainWith(LoadedState loaded)
    {
        this.Stopping?.Invoke();
        this.state = loaded;
        this.Clock = new SpecClock();
        this.Ids = new CountingIds();
        this.screen = null;
        this.log = null;
        this.actions = null;
        this.reports = null;
        this.Started?.Invoke();
    }
}
