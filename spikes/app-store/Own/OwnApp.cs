using AppStore.Own.Commands;
using AppStore.Own.Features.Archive;
using AppStore.Own.Features.Import;
using AppStore.Own.Features.Undo;
using AppStore.Own.Features.Writing;
using AppStore.Own.Listeners;
using AppStore.Own.Slices;
using AppStore.Shared;
using AppStore.Shared.Display;
using AppStore.Shared.Events;
using AppStore.Shared.Persist;
using AppStore.Shared.States;
using AppStore.Shared.Tree;

namespace AppStore.Own;

/// The composition root: the only place that knows every part by name.
public sealed class OwnApp : IRunningApp, IUserActions
{
    private readonly Ports ports;
    private readonly CommandRunner commands;
    private readonly Listeners.Persist persist;
    private readonly List<string> failures = [];

    public OwnApp(Ports ports)
    {
        this.ports = ports;
        this.Store = new Store.Store([new PaneSlice(PaneId.Left), new PaneSlice(PaneId.Right), new ScreenSlice(), new WritingSlice(), new MessageSlice(), new ImportSlice(), new KeyboardSlice()]);
        this.commands = new CommandRunner(this.Store, ports.Tree, ports.Ids);
        ports.Tree.Arrived += this.Store.Take;

        var hearing = new Hearing(this.Store);
        this.persist = new Listeners.Persist(this.Store, new SliceSaver(ports.Storage), [
            new SavedAs(Keys.Pane(PaneId.Left).Name, 1, OwnSavedJson.Default.PaneState),
            new SavedAs(Keys.Pane(PaneId.Right).Name, 1, OwnSavedJson.Default.PaneState),
            new SavedAs(Keys.Writing.Name, 1, OwnSavedJson.Default.WritingState),
            new SavedAs(Keys.Keyboard.Name, 1, OwnSavedJson.Default.KeyboardState),
        ]);
        this.persist.Hear(hearing);
        new ImportSaga(this.Store, ports).Hear(hearing);
        hearing.Of<ListenerFailed>(failed =>
        {
            this.failures.Add(failed.Reason);
            return Task.CompletedTask;
        });
    }

    public Store.Store Store { get; }

    public IUserActions User => this;

    public TreeStore Tree => this.ports.Tree;

    public IReadOnlyList<string> Failures => this.failures;

    public BoardView View
    {
        get
        {
            var states = this.Store.States;
            return Displays.Board(
                this.Tree.Tree,
                states.Of(Keys.Pane(PaneId.Left)),
                states.Of(Keys.Pane(PaneId.Right)),
                states.Of(Keys.Writing),
                states.Of(Keys.Message),
                states.Of(Keys.Screen),
                states.Of(Keys.Import),
                states.Of(Keys.Keyboard));
        }
    }

    public async Task Start()
    {
        await this.Tree.Load();
        await this.persist.Rehydrate(this.Tree.Tree);
    }

    public void Tick(PaneId pane, ItemId item) => this.Store.Take(new ItemTicked(pane, item));

    public void Focus(PaneId pane, ItemId item) => this.Store.Take(new ItemFocused(pane, item));

    public void BeginWriting(PaneId pane, ItemId item) => this.commands.Run(new BeginWriting(pane, item));

    public void Type(string text) => this.Store.Take(new DraftTyped(text));

    public void FinishWriting() => _ = this.commands.Run(new FinishWriting());

    public void DropWriting() => this.Store.Take(new WritingEnded());

    public void ArchiveTicked(PaneId pane) => _ = this.commands.Run(new ArchiveTicked(pane));

    public void Undo() => _ = this.commands.Run(new UndoArchive());

    public void StartImport() => this.commands.Run(new StartImport());

    public void AnswerImport(bool yes) => this.commands.Run(new AnswerImport(yes));

    public void CancelImport() => this.commands.Run(new CancelImport());
}
