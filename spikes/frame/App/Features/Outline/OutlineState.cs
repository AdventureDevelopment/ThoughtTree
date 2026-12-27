using System.Collections.Immutable;
using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Features.Outline;

public sealed record FoldTapped(RowKey Row) : IEvent;

public sealed record AddHere(Target Target);

public sealed record LineOpened(NewLine Line) : IEvent;

/// Where a new line stands. What is written in it, the interaction knows.
public sealed record NewLine(ItemId Item, Position At);

/// Selected: the one item the user is on, per pane. OnRows: the panes whose rows get the keyboard as soon as the pane is active.
/// CameFrom: what was selected when a title was opened. Left: where the user was when something was opened, to go back to when it closes.
public sealed record OutlineState(
    ImmutableHashSet<ItemId> Collapsed,
    NewLine? Line,
    ImmutableDictionary<PaneId, ItemId> Selected,
    ImmutableHashSet<PaneId> OnRows,
    LeftAt? CameFrom,
    ImmutableDictionary<OpenedName, LeftAt> Left,
    RowLifted? Lifted)
{
    public ItemId? SelectedIn(PaneId pane) => this.Selected.TryGetValue(pane, out var item) ? item : null;

    public OutlineState Select(PaneId pane, ItemId? item) => this with { Selected = item is { } one ? this.Selected.SetItem(pane, one) : this.Selected.Remove(pane) };
}

public sealed record LeftAt(PaneId Pane, ItemId? Selected);

/// The outline moved the selection itself, because the selected row was gone. It makes no pane active.
public sealed record SelectionMoved(PaneId Pane, RowKey Row) : IEvent;

public sealed record RowLifted(PaneId Pane, RowKey Row) : IEvent;

/// The finger let go where no row is, or the drag was broken off.
public sealed record DragGivenUp : IEvent;

public sealed class OutlineFeature : Feature<OutlineState>
{
    public override string GetName() => "outline";

    protected override OutlineState GetInitialState() => new([], null, ImmutableDictionary<PaneId, ItemId>.Empty, [], null, ImmutableDictionary<OpenedName, LeftAt>.Empty, null);
}

public static class OutlineReducers
{
    [ReducerMethod]
    public static OutlineState On(OutlineState state, FoldTapped tapped) =>
        state with { Collapsed = state.Collapsed.Contains(tapped.Row.Item) ? state.Collapsed.Remove(tapped.Row.Item) : state.Collapsed.Add(tapped.Row.Item) };

    [ReducerMethod]
    public static OutlineState On(OutlineState state, LineOpened opened) => state with { Line = opened.Line };

    [ReducerMethod]
    public static OutlineState On(OutlineState state, RowFocused focused) => state.Select(focused.Pane, focused.Row.Item) with { OnRows = state.OnRows.Add(focused.Pane) };

    [ReducerMethod]
    public static OutlineState On(OutlineState state, SelectionMoved moved) => state.Select(moved.Pane, moved.Row.Item);

    [ReducerMethod]
    public static OutlineState On(OutlineState state, KeyboardWentElsewhere went) => state with { OnRows = went.Pane is { } pane ? state.OnRows.Remove(pane) : [] };

    [ReducerMethod]
    public static OutlineState On(OutlineState state, KeyboardLost lost) => state with { OnRows = state.OnRows.Add(lost.Pane) };

    [ReducerMethod]
    public static OutlineState On(OutlineState state, FieldLeft left) => state with { OnRows = state.OnRows.Remove(left.Pane) };

    [ReducerMethod]
    public static OutlineState On(OutlineState state, TitleOpened opened) =>
        state.Select(opened.Pane, opened.Row.Item) with { OnRows = state.OnRows.Add(opened.Pane), CameFrom = new LeftAt(opened.Pane, state.SelectedIn(opened.Pane)) };

    [ReducerMethod]
    public static OutlineState On(OutlineState state, TitleKept kept) => state.Line?.Item == kept.Row.Item ? state with { Line = null } : state;

    [ReducerMethod]
    public static OutlineState On(OutlineState state, RowLifted lifted) => state with { Lifted = lifted };

    [ReducerMethod(typeof(ItemDropped))]
    public static OutlineState OnDroppedItem(OutlineState state) => state with { Lifted = null };

    [ReducerMethod(typeof(DragGivenUp))]
    public static OutlineState OnGivenUp(OutlineState state) => state with { Lifted = null };

    /// A dropped new line leaves the user where they were before it.
    [ReducerMethod]
    public static OutlineState On(OutlineState state, WritingEnded ended) =>
        state is { Line: not null, CameFrom: { } from } ? state.Select(from.Pane, from.Selected) with { Line = null } : state;

    [ReducerMethod]
    public static OutlineState On(OutlineState state, IOpened opened) =>
        state.Left.ContainsKey(opened.Name) ? state : state with { Left = state.Left.Add(opened.Name, new LeftAt(opened.Pane, state.SelectedIn(opened.Pane))) };

    [ReducerMethod]
    public static OutlineState On(OutlineState state, IClosed closed) =>
        state.Left.TryGetValue(closed.Name, out var left) ? state.Select(left.Pane, left.Selected) with { Left = state.Left.Remove(closed.Name) } : state;
}

public sealed class SelectedItem(IState<OutlineState> outline) : ISelectedItem
{
    private readonly IState<OutlineState> outline = outline;

    public ItemId? In(PaneId pane) => this.outline.Value.SelectedIn(pane);
}

public sealed class AddHereOffer : ICommandOffer
{
    public string Name => "add-here";

    public string Text => "Add here";

    public Reach Reach => Reach.OneItem;

    public bool IsAvailable(Target target, Tree tree) => target.Items.Count <= 1;

    public object For(Target target) => new AddHere(target);
}

/// For the outline a written title is a new item where its line stands, or a new name.
public sealed class OutlineEffects(IState<OutlineState> outline, OutlineDisplay display, TreeStore tree, INames names)
{
    private readonly IState<OutlineState> outline = outline;
    private readonly OutlineDisplay display = display;
    private readonly TreeStore tree = tree;
    private readonly INames names = names;

    [EffectMethod]
    public Task Handle(AddHere command, IDispatcher dispatcher)
    {
        var line = new NewLine(new ItemId(this.names.Next()), this.display.Of(command.Target.Pane).NewLineFrom(command.Target.Items));
        dispatcher.Dispatch(new LineOpened(line));
        dispatcher.Dispatch(new TitleOpened(command.Target.Pane, RowKey.Of(line.Item), ""));
        return Task.CompletedTask;
    }

    [EffectMethod]
    public async Task Handle(TitleWritten written, IDispatcher dispatcher)
    {
        var item = written.Row.Item;
        var line = this.outline.Value.Line;
        if (line?.Item == item && string.IsNullOrWhiteSpace(written.Text))
        {
            dispatcher.Dispatch(new WritingEnded());
            return;
        }

        await this.tree.Write(now => (now.Find(item), line) switch
        {
            ({ } existing, _) when existing.Title != written.Text => [new Renamed(this.NextAction(), item, written.Text)],
            (null, { } open) when open.Item == item => [new Created(this.NextAction(), item, written.Text, open.At)],
            _ => [],
        });
        dispatcher.Dispatch(new TitleKept(written.Row));
    }

    private ActionId NextAction() => new(this.names.Next());
}

/// Once a change has settled: says which items show, and moves the selection to a neighbour if its row is gone. It compares, so no change needs to be announced to it.
public sealed class ShownRowsEffects(OutlineDisplay display, IState<OutlineState> outline)
{
    private readonly OutlineDisplay display = display;
    private readonly IState<OutlineState> outline = outline;
    private readonly Dictionary<PaneId, IReadOnlyList<OutlineRow>> said = [];

    /// The selection first: what this dispatches waits in the queue, and as long as a move waits, the rows from before are still needed to find the same neighbour again.
    [EffectMethod]
    public Task On(IEvent happened, IDispatcher dispatcher)
    {
        var moves = Enum.GetValues<PaneId>().Select(this.MoveIn).OfType<SelectionMoved>().ToList();
        moves.ForEach(dispatcher.Dispatch);
        if (moves.Count == 0)
        {
            this.SayWhatShows(dispatcher);
        }

        return Task.CompletedTask;
    }

    private SelectionMoved? MoveIn(PaneId pane) =>
        this.outline.Value.SelectedIn(pane) is { } selected && this.display.Of(pane).Neighbour(RowKey.Of(selected), this.said.GetValueOrDefault(pane, [])) is { } neighbour
            ? new SelectionMoved(pane, neighbour)
            : null;

    private void SayWhatShows(IDispatcher dispatcher)
    {
        foreach (var pane in Enum.GetValues<PaneId>())
        {
            var outline = this.display.Of(pane);
            if (!ReferenceEquals(this.said.GetValueOrDefault(pane), outline.Rows))
            {
                this.said[pane] = outline.Rows;
                dispatcher.Dispatch(new RowsShown(pane, outline.ItemsShown()));
            }
        }
    }
}

/// What stands at the finger while dragging: the title of one item, or how many.
public sealed class FingerDisplay(IState<OutlineState> outline, IEnumerable<ITargets> targets, TreeStore tree)
{
    private readonly IState<OutlineState> outline = outline;
    private readonly ITargets? targets = targets.SingleOrDefault();
    private readonly TreeStore tree = tree;

    public string? In(PaneId pane) => this.outline.Value.Lifted is not { } lifted || lifted.Pane != pane ? null
        : this.targets?.Of(pane, lifted.Row.Item).Items is { Count: > 1 } several ? $"{several.Count} items"
        : this.tree.Tree.Find(lifted.Row.Item)?.Title;
}
