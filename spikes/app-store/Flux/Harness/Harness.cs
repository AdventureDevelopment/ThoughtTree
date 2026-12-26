using AppStore.Flux.Features.Capture;
using AppStore.Flux.Features.Import;
using AppStore.Flux.Features.Outline;
using AppStore.Flux.General;
using AppStore.Flux.Parts.Bar;
using AppStore.Flux.Parts.Interaction;
using AppStore.Flux.Parts.Message;
using AppStore.Flux.Parts.Undo;
using AppStore.Shared;
using AppStore.Shared.Display;
using AppStore.Shared.Events;
using AppStore.Shared.Features.Import;
using AppStore.Shared.States;
using AppStore.Shared.Tree;
using Fluxor;
using Microsoft.Extensions.DependencyInjection;

namespace AppStore.Flux.Harness;

/// Not part of the app: the handle for the tests and the measurement. It knows everything and bears that an entry is missing.
public sealed class FluxHarness : IRunningApp, IUserActions
{
    private readonly IServiceProvider services;
    private readonly IStore store;
    private readonly IDispatcher dispatcher;
    private readonly List<string> failures = [];

    public FluxHarness(IServiceProvider services)
    {
        this.services = services;
        this.store = services.GetRequiredService<IStore>();
        this.dispatcher = services.GetRequiredService<IDispatcher>();
        this.Tree = services.GetRequiredService<TreeStore>();
        this.store.UnhandledException += (_, failed) => this.failures.Add(failed.Exception.Message);
    }

    public IUserActions User => this;

    public TreeStore Tree { get; }

    public IReadOnlyList<string> Failures => this.failures;

    public BoardView View
    {
        get
        {
            var interaction = this.State<InteractionState>("interaction");
            var import = this.State<ImportState>("import");
            return new BoardView(
                this.Pane(PaneId.Left, interaction),
                this.Pane(PaneId.Right, interaction),
                MessageDisplay.Text(this.State<MessageState>("message")?.Shown, this.services.GetServices<Words>()),
                interaction?.OpenSheet,
                import is null ? null : ImportDisplay.Progress(import),
                (import as AskingUser)?.Count ?? 0);
        }
    }

    public Task Start() => this.store.InitializeAsync();

    public void Tick(PaneId pane, ItemId item) => this.dispatcher.Dispatch(new ItemTicked(pane, item));

    public void Focus(PaneId pane, ItemId item) => this.dispatcher.Dispatch(new ItemFocused(pane, item));

    public void BeginWriting(PaneId pane, ItemId item) =>
        this.dispatcher.Dispatch(new TitleOpened(OutlineRows.Writer, pane, item, this.Tree.Tree.Find(item)?.Title ?? ""));

    public void AddThought(PaneId pane) => this.dispatcher.Dispatch(new AddThought(pane));

    public void Type(string text) => this.dispatcher.Dispatch(new DraftTyped(text));

    public void FinishWriting() => this.dispatcher.Dispatch(new WritingConfirmed());

    public void DropWriting() => this.dispatcher.Dispatch(new WritingEnded());

    public void ArchiveTicked(PaneId pane) => this.services.GetService<CommandBar>()?.Choose(pane, "archive");

    public void Undo()
    {
        if (this.State<MessageState>("message")?.Shown?.Undo is { } action)
        {
            this.dispatcher.Dispatch(new UndoAction(action));
        }
    }

    public void StartImport() => this.services.GetService<CommandBar>()?.Choose(null, "import");

    public void AnswerImport(bool yes) => this.dispatcher.Dispatch(new AnswerImport(yes));

    public void CancelImport() => this.dispatcher.Dispatch(new CancelImport());

    private TState? State<TState>(string slice)
        where TState : class => this.store.Features.GetValueOrDefault(slice)?.GetState() as TState;

    private PaneView Pane(PaneId pane, InteractionState? interaction)
    {
        var rows = OutlineRows.Of(this.Tree.Tree).Select(row =>
        {
            var tick = interaction?.TickOf(new RowPlace(pane, row.Item));
            var title = interaction?.TitleOf(new TitlePlace(OutlineRows.Writer, pane, row.Item));
            return new RowView(row.Item, title?.Text ?? row.Title, row.Depth, tick?.Ticked ?? false, tick?.Focused ?? false, title is not null, (tick?.HasKeyboard ?? false) || (title?.HasKeyboard ?? false));
        });
        return new PaneView(pane, [.. rows], interaction?.Panes.Of(pane).Ticked.IsEmpty == false);
    }
}
