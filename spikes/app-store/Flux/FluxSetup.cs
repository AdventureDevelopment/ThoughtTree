using AppStore.Flux.Effects;
using AppStore.Flux.Features.Archive;
using AppStore.Flux.Features.Import;
using AppStore.Flux.Features.Undo;
using AppStore.Flux.Features.Writing;
using AppStore.Flux.States;
using AppStore.Shared;
using AppStore.Shared.Display;
using AppStore.Shared.Events;
using AppStore.Shared.Persist;
using AppStore.Shared.States;
using AppStore.Shared.Tree;
using Fluxor;
using Microsoft.Extensions.DependencyInjection;

namespace AppStore.Flux;

public static class FluxSetup
{
    public static IServiceCollection AddFluxVersion(this IServiceCollection services, Func<IServiceProvider, Ports> ports) => services
        .AddSingleton(ports)
        .AddSingleton(provider => provider.GetRequiredService<Ports>().Tree)
        .AddSingleton(provider => provider.GetRequiredService<Ports>().Ids)
        .AddSingleton(provider => new SliceSaver(provider.GetRequiredService<Ports>().Storage))
        .AddFluxor(options => options.ScanAssemblies(typeof(FluxSetup).Assembly).AddMiddleware<PersistMiddleware>())
        .AddScoped<IUserActions, FluxActions>()
        .AddScoped<IRunningApp, FluxApp>();
}

/// What a component would dispatch.
public sealed class FluxActions(IDispatcher dispatcher) : IUserActions
{
    private readonly IDispatcher dispatcher = dispatcher;

    public void Tick(PaneId pane, ItemId item) => this.dispatcher.Dispatch(new ItemTicked(pane, item));

    public void Focus(PaneId pane, ItemId item) => this.dispatcher.Dispatch(new ItemFocused(pane, item));

    public void BeginWriting(PaneId pane, ItemId item) => this.dispatcher.Dispatch(new BeginWriting(pane, item));

    public void Type(string text) => this.dispatcher.Dispatch(new DraftTyped(text));

    public void FinishWriting() => this.dispatcher.Dispatch(new FinishWriting());

    public void DropWriting() => this.dispatcher.Dispatch(new WritingEnded());

    public void ArchiveTicked(PaneId pane) => this.dispatcher.Dispatch(new ArchiveTicked(pane));

    public void Undo() => this.dispatcher.Dispatch(new UndoArchive());

    public void StartImport() => this.dispatcher.Dispatch(new StartImport());

    public void AnswerImport(bool yes) => this.dispatcher.Dispatch(new AnswerImport(yes));

    public void CancelImport() => this.dispatcher.Dispatch(new CancelImport());
}

/// The handle for the tests and the measurement; the components use the states directly.
public sealed class FluxApp : IRunningApp
{
    private readonly IStore store;
    private readonly IState<TreeState> tree;
    private readonly IState<PanesState> panes;
    private readonly IState<WritingState> writing;
    private readonly IState<MessageState> message;
    private readonly IState<ScreenState> screen;
    private readonly IState<ImportState> import;
    private readonly List<string> failures = [];

    public FluxApp(IStore store, IUserActions user, TreeStore treeStore, IState<TreeState> tree, IState<PanesState> panes, IState<WritingState> writing, IState<MessageState> message, IState<ScreenState> screen, IState<ImportState> import)
    {
        this.store = store;
        this.User = user;
        this.Tree = treeStore;
        this.tree = tree;
        this.panes = panes;
        this.writing = writing;
        this.message = message;
        this.screen = screen;
        this.import = import;
        this.store.UnhandledException += (_, failed) => this.failures.Add(failed.Exception.Message);
    }

    public IUserActions User { get; }

    public TreeStore Tree { get; }

    public IReadOnlyList<string> Failures => this.failures;

    public BoardView View => Displays.Board(
        this.tree.Value.Tree,
        this.panes.Value.Of(PaneId.Left),
        this.panes.Value.Of(PaneId.Right),
        this.writing.Value,
        this.message.Value,
        this.screen.Value,
        this.import.Value);

    public Task Start() => this.store.InitializeAsync();
}
