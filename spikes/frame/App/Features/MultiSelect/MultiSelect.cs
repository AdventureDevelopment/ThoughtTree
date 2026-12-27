using System.Collections.Immutable;
using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Features.MultiSelect;

public sealed record TickingBegan(PaneId Pane) : IEvent;

public sealed record TickingEnded(PaneId Pane) : IEvent;

public sealed record AllTapped(PaneId Pane) : IEvent;

/// Ticked holds a pane only while the user is ticking there. Ticked means the item only, not what is below it.
/// Shown is what somebody said last about the pane; "All" is about those.
public sealed record MultiSelectState(ImmutableDictionary<PaneId, ImmutableHashSet<ItemId>> Ticked, ImmutableDictionary<PaneId, IReadOnlyList<ItemId>> Shown)
{
    public bool AllShownAreTicked(PaneId pane) =>
        this.Ticked.TryGetValue(pane, out var ticked) && this.Shown.TryGetValue(pane, out var shown)
        && shown.Count > 0 && ticked.Count >= shown.Count && shown.All(ticked.Contains);

    public MultiSelectState With(PaneId pane, ImmutableHashSet<ItemId> ticked) => this with { Ticked = this.Ticked.SetItem(pane, ticked) };
}

public sealed class MultiSelectFeature : Feature<MultiSelectState>
{
    public override string GetName() => "multi-select";

    protected override MultiSelectState GetInitialState() =>
        new(ImmutableDictionary<PaneId, ImmutableHashSet<ItemId>>.Empty, ImmutableDictionary<PaneId, IReadOnlyList<ItemId>>.Empty);
}

public static class MultiSelectReducers
{
    [ReducerMethod]
    public static MultiSelectState On(MultiSelectState state, TickingBegan began) => state.With(began.Pane, []);

    [ReducerMethod]
    public static MultiSelectState On(MultiSelectState state, TickingEnded ended) => state with { Ticked = state.Ticked.Remove(ended.Pane) };

    [ReducerMethod]
    public static MultiSelectState On(MultiSelectState state, RowsShown shown) => state with { Shown = state.Shown.SetItem(shown.Pane, shown.Items) };

    [ReducerMethod]
    public static MultiSelectState On(MultiSelectState state, AllTapped tapped) =>
        !state.Ticked.TryGetValue(tapped.Pane, out var ticked) ? state
        : state.AllShownAreTicked(tapped.Pane) ? state.With(tapped.Pane, [])
        : state.With(tapped.Pane, ticked.Union(state.Shown.GetValueOrDefault(tapped.Pane, [])));

    [ReducerMethod]
    public static MultiSelectState On(MultiSelectState state, DecorationTapped tapped) =>
        tapped.By == TickCircle.Id && state.Ticked.TryGetValue(tapped.Pane, out var ticked)
            ? state.With(tapped.Pane, ticked.Contains(tapped.Row.Item) ? ticked.Remove(tapped.Row.Item) : ticked.Add(tapped.Row.Item))
            : state;

    [ReducerMethod]
    public static MultiSelectState On(MultiSelectState state, TreeEventsArrived arrived) => state.Ticked.Values.All(ticked => ticked.All(arrived.Tree.Shows))
        ? state
        : state with { Ticked = state.Ticked.ToImmutableDictionary(pane => pane.Key, pane => pane.Value.Where(arrived.Tree.Shows).ToImmutableHashSet()) };
}

public sealed class SelectOffer : ICommandOffer
{
    public string Name => "select";

    public string Text => "Select";

    public Reach Reach => Reach.OneItem;

    public bool IsAvailable(Target target, Tree tree) => true;

    public object For(Target target) => new TickingBegan(target.Pane);
}

/// A circle on every row while ticking, nothing otherwise.
public sealed class TickCircle(IState<MultiSelectState> state) : IDecorator
{
    public static readonly DecoratorId Id = new("tick");

    private readonly IState<MultiSelectState> state = state;

    public Looks? In(PaneId pane) => this.state.Value.Ticked.TryGetValue(pane, out var ticked) ? new Circles { Marked = ticked } : null;

    private sealed record Circles : Looks
    {
        public override IEnumerable<Decoration> Of(Item item) =>
            [new Mark(Id, Spot.BeforeTitle, this.Marked.Contains(item.Id) ? Look.FullCircle : Look.EmptyCircle, "", $"Select {item.Title}")];
    }
}

public sealed class TickedItems(IState<MultiSelectState> state) : IPickedItems
{
    private readonly IState<MultiSelectState> state = state;

    public IReadOnlyCollection<ItemId>? In(PaneId pane) => this.state.Value.Ticked.GetValueOrDefault(pane);
}

public sealed class TickingFillsBar(IState<MultiSelectState> state) : IFillsBar
{
    private readonly IState<MultiSelectState> state = state;

    public bool In(PaneId pane) => this.state.Value.Ticked.ContainsKey(pane);
}

/// What stands in the bar while ticking.
public sealed record TickingView(int Count, bool AllShownAreTicked)
{
    public static TickingView? Of(MultiSelectState state, PaneId pane) =>
        state.Ticked.TryGetValue(pane, out var ticked) ? new TickingView(ticked.Count, state.AllShownAreTicked(pane)) : null;
}
