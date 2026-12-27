using System.Collections.Immutable;
using Contributions.App.Core;
using Contributions.App.Core.Writing;
using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Features.Outline;

/// What is collapsed belongs to the view, not to the pane.
public sealed record FoldTapped(Folds Folds, RowKey Row) : IEvent;

/// A line was moved into a collapsed item (D-201).
public sealed record Unfolded(Folds Folds, RowKey Row) : IEvent;

/// A search or a filter ended, and with it what was collapsed in it.
public sealed record ViewForgotten(Folds Folds) : IEvent;

public sealed record AddHere(Target Target);

public sealed record TitleTapped(PaneId Pane, RowKey Row) : IActivatesPane
{
    PaneId? IActivatesPane.Pane => this.Pane;
}

/// The user writes in a row of this pane now.
public sealed record WritingHere(PaneId Pane) : IActivatesPane
{
    PaneId? IActivatesPane.Pane => this.Pane;
}

/// Where the user is on a page. Selected: the one item they are on. Scroll: where the list goes back to; none while the user has it.
/// Left: where they were when something was opened on this page, to go back to when it closes.
public sealed record Place(ItemId? Selected, double? Scroll, ImmutableDictionary<OpenedName, LeftAt> Left)
{
    public static readonly Place Nowhere = new(null, null, ImmutableDictionary<OpenedName, LeftAt>.Empty);

    /// A new page begins at its top, with the item the user came from until its rows are known.
    public static Place OnANewPage(Place? covered) => Nowhere with { Selected = covered?.Selected, Scroll = 0 };

    public Place Noted(PlaceNoted noted) => this with { Scroll = null, Left = this.Left.SetItem(noted.Name, new LeftAt(noted.Selected, this.Scroll)) };

    public Place Returned(OpenedName name) => this.Left.TryGetValue(name, out var left) ? new(left.Selected, left.Scroll, this.Left.Remove(name)) : this;
}

public sealed record LeftAt(ItemId? Selected, double? Scroll);

/// OnRows: the panes whose rows get the keyboard as soon as the pane is active.
public sealed record OutlineState(ImmutableDictionary<Folds, ImmutableHashSet<ItemId>> Collapsed, PerPage<Place> Places, ImmutableHashSet<PaneId> OnRows, RowLifted? Lifted)
{
    public ItemId? SelectedIn(PaneId pane) => this.Places.In(pane)?.Selected;

    public OutlineState Select(PaneId pane, ItemId item) => this.Change(pane, place => place with { Selected = item });

    public OutlineState Change(PaneId pane, Func<Place, Place> change) => this with { Places = this.Places.With(pane, change(this.Places.In(pane) ?? Place.Nowhere)) };

    public ImmutableHashSet<ItemId> CollapsedIn(Folds folds) => this.Collapsed.GetValueOrDefault(folds, []);
}

/// The user was here when that was opened.
public sealed record PlaceNoted(OpenedName Name, PaneId Pane, ItemId? Selected) : IEvent;

/// It is closed, and the user is back where they were, on the page it was opened on.
public sealed record PlaceReturned(OpenedName Name) : IEvent;

/// Read from the browser before the rows change.
public sealed record ScrolledTo(PaneId Pane, double Position) : IEvent;

/// The outline moved the selection itself, because the selected row was gone. It makes no pane active.
public sealed record SelectionMoved(PaneId Pane, RowKey Row) : IEvent;

public sealed record RowLifted(PaneId Pane, RowKey Row) : IEvent;

/// The finger let go where no row is, or the drag was broken off.
public sealed record DragGivenUp : IEvent;

public sealed class OutlineFeature : Feature<OutlineState>
{
    public override string GetName() => "outline";

    protected override OutlineState GetInitialState() => new(ImmutableDictionary<Folds, ImmutableHashSet<ItemId>>.Empty, PerPage<Place>.Empty, [], null);
}

public static class OutlineReducers
{
    [ReducerMethod]
    public static OutlineState On(OutlineState state, FoldTapped tapped) => state.CollapsedIn(tapped.Folds) is var collapsed && collapsed.Contains(tapped.Row.Item)
        ? With(state, tapped.Folds, collapsed.Remove(tapped.Row.Item))
        : With(state, tapped.Folds, collapsed.Add(tapped.Row.Item));

    [ReducerMethod]
    public static OutlineState On(OutlineState state, Unfolded unfolded) => With(state, unfolded.Folds, state.CollapsedIn(unfolded.Folds).Remove(unfolded.Row.Item));

    [ReducerMethod]
    public static OutlineState On(OutlineState state, ViewForgotten forgotten) => state with { Collapsed = state.Collapsed.Remove(forgotten.Folds) };

    [ReducerMethod]
    public static OutlineState On(OutlineState state, RowFocused focused) => state.Select(focused.Pane, focused.Row.Item) with { OnRows = state.OnRows.Add(focused.Pane) };

    [ReducerMethod]
    public static OutlineState On(OutlineState state, SelectionMoved moved) => state.Select(moved.Pane, moved.Row.Item);

    [ReducerMethod]
    public static OutlineState On(OutlineState state, KeyboardWentElsewhere went) => state with { OnRows = went.Pane is { } pane ? state.OnRows.Remove(pane) : [] };

    [ReducerMethod]
    public static OutlineState On(OutlineState state, KeyboardLost lost) => state with { OnRows = state.OnRows.Add(lost.Pane) };

    [ReducerMethod]
    public static OutlineState On(OutlineState state, LineLeft left) => state with { OnRows = state.OnRows.Except(Enum.GetValues<PaneId>().Where(pane => PaneOutline.OpenerOf(pane) == left.By)) };

    [ReducerMethod]
    public static OutlineState On(OutlineState state, WritingHere writing) => state with { OnRows = state.OnRows.Add(writing.Pane) };

    /// The row somebody writes in is the selected one.
    [ReducerMethod]
    public static OutlineState On(OutlineState state, LinesChanged changed) => Enum.GetValues<PaneId>().Aggregate(state, (now, pane) =>
        changed.Of(PaneOutline.OpenerOf(pane)) is { } line && now.SelectedIn(pane) != line.Item ? now.Select(pane, line.Item) : now);

    [ReducerMethod]
    public static OutlineState On(OutlineState state, RowLifted lifted) => state with { Lifted = lifted };

    [ReducerMethod(typeof(ItemDropped))]
    public static OutlineState OnDroppedItem(OutlineState state) => state with { Lifted = null };

    [ReducerMethod(typeof(DragGivenUp))]
    public static OutlineState OnGivenUp(OutlineState state) => state with { Lifted = null };

    [ReducerMethod]
    public static OutlineState On(OutlineState state, PileChanged changed) => state with { Places = state.Places.After(changed, Place.OnANewPage) };

    [ReducerMethod]
    public static OutlineState On(OutlineState state, ScrolledTo scrolled) => state.Change(scrolled.Pane, place => place with { Scroll = scrolled.Position });

    [ReducerMethod]
    public static OutlineState On(OutlineState state, PlaceNoted noted) => state.Change(noted.Pane, place => place.Noted(noted));

    [ReducerMethod]
    public static OutlineState On(OutlineState state, PlaceReturned returned) => state with { Places = state.Places.Each(place => place.Returned(returned.Name)) };

    private static OutlineState With(OutlineState state, Folds folds, ImmutableHashSet<ItemId> collapsed) => state with { Collapsed = state.Collapsed.SetItem(folds, collapsed) };
}

public sealed class SelectedItem(IState<OutlineState> outline, OutlineDisplay display) : ISelectedItem
{
    private readonly OutlineDisplay display = display;
    private readonly IState<OutlineState> outline = outline;

    public ItemId? In(PaneId pane) => this.display.ShowsIn(pane) ? this.outline.Value.SelectedIn(pane) : null;
}

public sealed class AddHereOffer(OutlineDisplay display, IEnumerable<ISorting> sorting) : ICommandOffer
{
    private readonly IReadOnlyList<ISorting> sorting = [.. sorting];
    private readonly OutlineDisplay display = display;

    public string Name => "add-here";

    public string Text => "Add here";

    public Reach Reach => Reach.OneItem;

    public bool IsAvailable(Target target, Tree tree) => target.Items.Count <= 1 && this.display.ShowsIn(target.Pane) && !this.sorting.IsOn();

    public object For(Target target) => new AddHere(target);
}

/// Opens lines and says what the line cannot know: what Enter, Escape and Backspace mean here, and where it cannot leave.
public sealed class OutlineEffects(IState<OutlineState> outline, IState<LinesState> lines, LineKeeper keeper, OutlineDisplay display, TreeStore tree, INames names, IEnumerable<ISorting> sorting)
{
    private readonly IReadOnlyList<ISorting> sorting = [.. sorting];
    private readonly IState<OutlineState> outline = outline;
    private readonly IState<LinesState> lines = lines;
    private readonly LineKeeper keeper = keeper;
    private readonly OutlineDisplay display = display;
    private readonly TreeStore tree = tree;
    private readonly INames names = names;

    [EffectMethod]
    public Task On(AddHere command, IDispatcher dispatcher)
    {
        var pane = command.Target.Pane;
        return this.Open(pane, Line.NewAt(new ItemId(this.names.Next()), this.display.Of(pane).NewLineFrom(command.Target.Items), this.RulesIn(pane)), dispatcher);
    }

    /// D-88: while sorting, an item with something inside expands or collapses, any other one was tapped.
    [EffectMethod]
    public Task On(TitleTapped tapped, IDispatcher dispatcher)
    {
        if (!this.sorting.IsOnIn(tapped.Pane))
        {
            return this.Rename(tapped, dispatcher);
        }

        dispatcher.Dispatch(this.display.Of(tapped.Pane).HasInside(tapped.Row) ? this.display.Of(tapped.Pane).FoldOf(tapped.Row) : new ItemTapped(tapped.Pane, tapped.Row));
        return Task.CompletedTask;
    }

    private Task Rename(TitleTapped tapped, IDispatcher dispatcher) =>
        this.tree.Tree.Find(tapped.Row.Item) is { } item ? this.Open(tapped.Pane, Line.Renaming(item, this.RulesIn(tapped.Pane)), dispatcher) : Task.CompletedTask;

    /// D-201: the title is saved, then the item opens or closes.
    [EffectMethod(typeof(FoldTapped))]
    public Task OnFold(IDispatcher dispatcher)
    {
        this.keeper.End();
        return Task.CompletedTask;
    }

    [EffectMethod(typeof(LinesChanged))]
    public Task OnLines(IDispatcher dispatcher)
    {
        foreach (var pane in Enum.GetValues<PaneId>())
        {
            var folds = this.display.Of(pane).Folds;
            if (this.lines.Value.Of(PaneOutline.OpenerOf(pane))?.PlaceIn(this.tree.Tree).Parent is { } inside && this.outline.Value.CollapsedIn(folds).Contains(inside))
            {
                dispatcher.Dispatch(new Unfolded(folds, RowKey.Of(inside)));
            }
        }

        return Task.CompletedTask;
    }

    private LineRules RulesIn(PaneId pane) => new(EnterMeans.NextLine, EscapeMeans.Forget, Moving.Free, this.display.Of(pane).Home, BackspaceAtTheTop.DropsTheLine);

    private Task Open(PaneId pane, Line line, IDispatcher dispatcher)
    {
        this.keeper.Open(new OpenedLine(PaneOutline.OpenerOf(pane), line), Opening.Instead);
        dispatcher.Dispatch(new WritingHere(pane));
        return Task.CompletedTask;
    }
}

/// Once a change has settled: notes where the user was when something opens on a page and returns there when it closes, moves the selection to a neighbour if its row is gone, and forgets what belonged to a search that ended.
/// It compares, so no change needs to be announced to it.
public sealed class ShownRowsEffects(OutlineDisplay display, IState<OutlineState> outline, TreeStore tree)
{
    private readonly TreeStore tree = tree;
    private readonly OutlineDisplay display = display;
    private readonly IState<OutlineState> outline = outline;
    private readonly Dictionary<PaneId, IReadOnlyList<OutlineRow>> before = [];
    private IReadOnlyList<OpenThing> open = [];

    /// First back to where the user was: only then is it known whether that row is gone. As long as something waits in the queue, the rows from before are still needed.
    [EffectMethod(typeof(IEvent))]
    public Task On(IDispatcher dispatcher)
    {
        var now = this.display.OpenOnThePages();
        var (opened, closed) = (now.Except(this.open).ToList(), this.open.Except(now).ToList());
        this.open = now;
        opened.ForEach(one => this.Note(one, dispatcher));
        closed.ForEach(one => dispatcher.Dispatch(new PlaceReturned(one.Name)));
        var moves = closed.Count > 0 ? [] : Enum.GetValues<PaneId>().Select(this.MoveIn).OfType<SelectionMoved>().ToList();
        moves.ForEach(dispatcher.Dispatch);
        if (closed.Count + moves.Count == 0)
        {
            this.Settle(dispatcher);
        }

        return Task.CompletedTask;
    }

    private void Note(OpenThing opened, IDispatcher dispatcher)
    {
        if (opened.Pane is { } pane)
        {
            dispatcher.Dispatch(new PlaceNoted(opened.Name, pane, this.StillThere(pane)));
        }
    }

    /// A new line that is dropped in the same event is nothing to return to.
    private ItemId? StillThere(PaneId pane) => this.outline.Value.SelectedIn(pane) is not { } selected ? null
        : this.tree.Tree.Find(selected) is null && this.MoveIn(pane) is { } moved ? moved.Row.Item : selected;

    private SelectionMoved? MoveIn(PaneId pane) =>
        this.display.ShowsIn(pane) && this.outline.Value.SelectedIn(pane) is { } selected && this.display.Of(pane).Neighbour(RowKey.Of(selected), this.before.GetValueOrDefault(pane, [])) is { } neighbour
            ? new SelectionMoved(pane, neighbour)
            : null;

    private void Settle(IDispatcher dispatcher)
    {
        foreach (var pane in Enum.GetValues<PaneId>().Where(this.display.ShowsIn))
        {
            var (outline, rows) = (this.display.Of(pane), this.display.Of(pane).Rows);
            this.before[pane] = outline.TheLineStandsInAtTheEnd ? this.before.GetValueOrDefault(pane, rows) : rows;
        }

        foreach (var folds in this.outline.Value.Collapsed.Keys.Where(this.display.IsForgotten).ToList())
        {
            dispatcher.Dispatch(new ViewForgotten(folds));
        }
    }
}

/// What stands at the finger while dragging: the title of one item, or how many.
public sealed class FingerDisplay(IState<OutlineState> outline, Targets targets, TreeStore tree)
{
    private readonly IState<OutlineState> outline = outline;
    private readonly Targets targets = targets;
    private readonly TreeStore tree = tree;

    public string? In(PaneId pane) => this.outline.Value.Lifted is not { } lifted || lifted.Pane != pane ? null
        : this.targets.Of(pane, lifted.Row.Item).Items is { Count: > 1 } several ? $"{several.Count} items"
        : this.tree.Tree.Find(lifted.Row.Item)?.Title;
}
