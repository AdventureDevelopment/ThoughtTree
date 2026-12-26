using AppStore.Shared.Events;
using AppStore.Shared.States;
using AppStore.Shared.Tree;
using Fluxor;

namespace AppStore.Flux.States;

/// The tree as the components see it; the tree store itself stays outside Fluxor.
public sealed record TreeState(Tree Tree);

public sealed class TreeFeature : Feature<TreeState>
{
    public override string GetName() => "tree";

    protected override TreeState GetInitialState() => new(Tree.Empty);
}

public static class TreeReducers
{
    [ReducerMethod]
    public static TreeState On(TreeState state, TreeEventsArrived arrived) => new(arrived.Tree);

    [ReducerMethod]
    public static TreeState On(TreeState state, Rehydrated again) => new(again.Tree);
}

public sealed class ScreenFeature : Feature<ScreenState>
{
    public override string GetName() => "screen";

    protected override ScreenState GetInitialState() => ScreenState.Start;
}

public static class ScreenReducers
{
    [ReducerMethod]
    public static ScreenState On(ScreenState state, SheetReady ready) => new(state.Sheets.Add(ready.Sheet));

    [ReducerMethod]
    public static ScreenState On(ScreenState state, SheetClosed closed) => new(state.Sheets.Remove(closed.Sheet));
}

public sealed class WritingFeature : Feature<WritingState>
{
    public const string Name = "writing";

    public override string GetName() => Name;

    protected override WritingState GetInitialState() => WritingState.Start;
}

public static class WritingReducers
{
    [ReducerMethod]
    public static WritingState On(WritingState state, WritingBegan began) => new(new Draft(began.Pane, began.Item, began.Title));

    [ReducerMethod]
    public static WritingState On(WritingState state, DraftTyped typed) =>
        state.Draft is { } draft ? new WritingState(draft with { Text = typed.Text }) : state;

    [ReducerMethod(typeof(WritingEnded))]
    public static WritingState OnEnded(WritingState state) => WritingState.Start;

    [ReducerMethod]
    public static WritingState On(WritingState state, Rehydrated again) => again.Saved.Of<WritingState>(WritingFeature.Name) ?? state;
}

public sealed class MessageFeature : Feature<MessageState>
{
    public override string GetName() => "message";

    protected override MessageState GetInitialState() => MessageState.None;
}

public static class MessageReducers
{
    [ReducerMethod]
    public static MessageState On(MessageState state, TreeEventsArrived arrived) => arrived.Origin == Origin.ThisDevice
        ? new MessageState([.. arrived.Events.OfType<Archived>().Select(archived => archived.Item)])
        : state;
}
