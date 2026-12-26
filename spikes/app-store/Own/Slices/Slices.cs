using AppStore.Own.Store;
using AppStore.Shared.Events;
using AppStore.Shared.States;
using AppStore.Shared.Tree;

namespace AppStore.Own.Slices;

public static class Keys
{
    public static readonly SliceKey<WritingState> Writing = new("writing");
    public static readonly SliceKey<MessageState> Message = new("message");
    public static readonly SliceKey<ScreenState> Screen = new("screen");
    public static readonly SliceKey<ImportState> Import = new("import");

    public static readonly SliceKey<KeyboardState> Keyboard = new("keyboard");

    public static SliceKey<PaneState> Pane(PaneId pane) => new($"pane.{pane}");
}

public sealed class PaneSlice(PaneId pane) : Slice<PaneState>(Keys.Pane(pane), PaneState.Start)
{
    private readonly PaneId pane = pane;

    protected override PaneState Take(PaneState state, IEvent happened) => happened switch
    {
        ItemTicked ticked when ticked.Pane == this.pane => state.Toggle(ticked.Item),
        ItemFocused focused when focused.Pane == this.pane => state with { Focused = focused.Item },
        TreeEventsArrived arrived => state.Fitting(arrived.Tree),
        Rehydrated again => (again.Saved.Of<PaneState>(this.Name) ?? state).Fitting(again.Tree),
        _ => state,
    };
}

public sealed class KeyboardSlice() : Slice<KeyboardState>(Keys.Keyboard, KeyboardState.Start)
{
    protected override KeyboardState Take(KeyboardState state, IEvent happened) => happened switch
    {
        ItemFocused focused => new KeyboardState(focused.Pane),
        Rehydrated again => again.Saved.Of<KeyboardState>(this.Name) ?? state,
        _ => state,
    };
}

public sealed class ScreenSlice() : Slice<ScreenState>(Keys.Screen, ScreenState.Start)
{
    protected override ScreenState Take(ScreenState state, IEvent happened) => happened switch
    {
        SheetReady ready => new ScreenState(state.Sheets.Add(ready.Sheet)),
        SheetClosed closed => new ScreenState(state.Sheets.Remove(closed.Sheet)),
        _ => state,
    };
}

public sealed class WritingSlice() : Slice<WritingState>(Keys.Writing, WritingState.Start)
{
    protected override WritingState Take(WritingState state, IEvent happened) => happened switch
    {
        WritingBegan began => new WritingState(new Draft(began.Pane, began.Item, began.Title)),
        DraftTyped typed when state.Draft is { } draft => new WritingState(draft with { Text = typed.Text }),
        WritingEnded => WritingState.Start,
        Rehydrated again => again.Saved.Of<WritingState>(this.Name) ?? state,
        _ => state,
    };
}

public sealed class MessageSlice() : Slice<MessageState>(Keys.Message, MessageState.None)
{
    protected override MessageState Take(MessageState state, IEvent happened) => happened switch
    {
        TreeEventsArrived { Origin: Origin.ThisDevice } own => new MessageState([.. own.Events.OfType<Archived>().Select(archived => archived.Item)]),
        _ => state,
    };
}

public sealed class ImportSlice() : Slice<ImportState>(Keys.Import, ImportState.Idle)
{
    protected override ImportState Take(ImportState state, IEvent happened) => (state, happened) switch
    {
        (NoImport, ImportStarted started) => new ReadingFile(started.Run),
        (ReadingFile step, ImportFileRead read) when read.Run == step.Run => new AskingUser(step.Run, read.Count),
        (AskingUser step, ImportConfirmed yes) when yes.Run == step.Run => new Preparing(step.Run, step.Count, yes.TreeVersion, []),
        (Preparing step, ImportPartPrepared part) when part.Run == step.Run => step with { Prepared = step.Prepared.AddRange(part.Part) },
        (Preparing step, ImportPrepared done) when done.Run == step.Run => new HangingIn(step.Run, step.Count, step.TreeVersion, step.Prepared),
        (Preparing step, ImportOvertaken moved) when moved.Run == step.Run => new Preparing(step.Run, step.Count, moved.TreeVersion, []),
        (HangingIn step, ImportOvertaken moved) when moved.Run == step.Run => new Preparing(step.Run, step.Count, moved.TreeVersion, []),
        (HangingIn step, ImportFinished finished) when finished.Run == step.Run => ImportState.Idle,
        (ReadingFile or AskingUser or Preparing, ImportCancelled) => ImportState.Idle,
        _ => state,
    };
}
