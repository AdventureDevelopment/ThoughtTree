using AppStore.Flux.Features.Archive;
using AppStore.Flux.Features.Import;
using AppStore.Flux.Features.Outline;
using AppStore.Flux.General;
using AppStore.Flux.Parts.Bar;
using AppStore.Flux.Parts.Interaction;
using AppStore.Flux.Parts.Message;
using AppStore.Flux.Parts.Persist;
using AppStore.Flux.Parts.Undo;
using AppStore.Shared;
using AppStore.Shared.Display;
using AppStore.Shared.Events;
using AppStore.Shared.Features.Import;
using AppStore.Shared.Parts.Sheets;
using AppStore.Shared.Parts.Writing;
using AppStore.Shared.Persist;
using AppStore.Shared.States;
using AppStore.Shared.Tree;
using Fluxor;
using Microsoft.Extensions.DependencyInjection;

namespace AppStore.Flux;

/// The composition root: with the page, the only place that knows features and parts by name.
public static class FluxSetup
{
    public static IServiceCollection AddFluxVersion(this IServiceCollection services, Func<IServiceProvider, Ports> ports) => services
        .AddSingleton(ports)
        .AddSingleton(provider => provider.GetRequiredService<Ports>().Tree)
        .AddSingleton(provider => provider.GetRequiredService<Ports>().Ids)
        .AddSingleton(provider => new SliceSaver(provider.GetRequiredService<Ports>().Storage))
        .AddFluxor(options => options.ScanAssemblies(typeof(FluxSetup).Assembly).AddMiddleware<PersistMiddleware>())
        .AddScoped<ICommandOffer, ArchiveOffer>()
        .AddScoped<ICommandOffer, ImportOffer>()
        .AddScoped<CommandBar>()
        .AddScoped<IUserActions, FluxActions>()
        .AddScoped<IRunningApp, FluxApp>();
}

/// The words of the messages, by the name a feature or part gave them.
public static class MessageTexts
{
    private static readonly Dictionary<MessageId, (string One, string Many)> Words = new()
    {
        [MessageFeature.Archived] = ("Archived 1 thought", "Archived {0:N0} thoughts"),
        [ImportEffects.Imported] = ("Imported 1 thought", "Imported {0:N0} thoughts"),
    };

    public static string? Of(ShownMessage? shown) => shown is null
        ? null
        : shown.Count == 1 ? Words[shown.Name].One : string.Format(Words[shown.Name].Many, shown.Count);
}

/// Stands in for the page in the tests and the measurement: dispatches what its components dispatch.
public sealed class FluxActions(IDispatcher dispatcher, CommandBar bar, IState<MessageState> message) : IUserActions
{
    private readonly IDispatcher dispatcher = dispatcher;
    private readonly CommandBar bar = bar;
    private readonly IState<MessageState> message = message;

    public void Tick(PaneId pane, ItemId item) => this.dispatcher.Dispatch(new ItemTicked(pane, item));

    public void Focus(PaneId pane, ItemId item) => this.dispatcher.Dispatch(new ItemFocused(pane, item));

    public void BeginWriting(PaneId pane, ItemId item) => this.dispatcher.Dispatch(new TitleTapped(pane, item));

    public void Type(string text) => this.dispatcher.Dispatch(new DraftTyped(text));

    public void FinishWriting() => this.dispatcher.Dispatch(new WritingConfirmed());

    public void DropWriting() => this.dispatcher.Dispatch(new WritingEnded());

    public void ArchiveTicked(PaneId pane) => this.bar.ChooseForItems(pane, "archive");

    public void Undo()
    {
        if (this.message.Value.Shown?.Undo is { } action)
        {
            this.dispatcher.Dispatch(new UndoAction(action));
        }
    }

    public void StartImport() => this.bar.ChooseForTheApp("import");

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

    public BoardView View => new(
        this.PaneOf(PaneId.Left),
        this.PaneOf(PaneId.Right),
        MessageTexts.Of(this.message.Value.Shown),
        SheetsDisplay.OpenSheet(this.screen.Value, this.writing.Value, this.tree.Value.Tree),
        ImportDisplay.Progress(this.import.Value),
        (this.import.Value as AskingUser)?.Count ?? 0);

    public Task Start() => this.store.InitializeAsync();

    private PaneView PaneOf(PaneId pane) => PaneDisplay.Of(pane, this.tree.Value, this.panes.Value, this.writing.Value, this.screen.Value);
}
