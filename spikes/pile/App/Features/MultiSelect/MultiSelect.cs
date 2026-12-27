using System.Collections.Immutable;
using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Features.MultiSelect;

public sealed record TickingBegan(PaneId Pane) : IEvent;

public sealed record TickingEnded(PaneId Pane) : IEvent;

public sealed record AllTapped(PaneId Pane);

/// What showed when "All" was tapped.
public sealed record AllTicked(PaneId Pane, IReadOnlyList<ItemId> Items) : IEvent;

public sealed record NoneTicked(PaneId Pane) : IEvent;

/// Ticked holds a pane only while the user is ticking there. Ticked means the item only, not what is below it.
public sealed record MultiSelectState(ImmutableDictionary<PaneId, ImmutableHashSet<ItemId>> Ticked)
{
    public MultiSelectState With(PaneId pane, ImmutableHashSet<ItemId> ticked) => this with { Ticked = this.Ticked.SetItem(pane, ticked) };

    public MultiSelectState Tapped(PaneId pane, ItemId item) =>
        this.Ticked.TryGetValue(pane, out var ticked) ? this.With(pane, ticked.Contains(item) ? ticked.Remove(item) : ticked.Add(item)) : this;
}

public sealed class MultiSelectFeature : Feature<MultiSelectState>
{
    public override string GetName() => "multi-select";

    protected override MultiSelectState GetInitialState() =>
        new(ImmutableDictionary<PaneId, ImmutableHashSet<ItemId>>.Empty);
}

public static class MultiSelectReducers
{
    [ReducerMethod]
    public static MultiSelectState On(MultiSelectState state, TickingBegan began) => state.With(began.Pane, []);

    [ReducerMethod]
    public static MultiSelectState On(MultiSelectState state, TickingEnded ended) => state with { Ticked = state.Ticked.Remove(ended.Pane) };

    [ReducerMethod]
    public static MultiSelectState On(MultiSelectState state, AllTicked all) => state.Ticked.TryGetValue(all.Pane, out var ticked) ? state.With(all.Pane, ticked.Union(all.Items)) : state;

    [ReducerMethod]
    public static MultiSelectState On(MultiSelectState state, NoneTicked none) => state.Ticked.ContainsKey(none.Pane) ? state.With(none.Pane, []) : state;

    [ReducerMethod]
    public static MultiSelectState On(MultiSelectState state, DecorationTapped tapped) =>
        tapped.By == TickCircle.Id ? state.Tapped(tapped.Pane, tapped.Row.Item) : state;

    [ReducerMethod]
    public static MultiSelectState On(MultiSelectState state, ItemTapped tapped) => state.Tapped(tapped.Pane, tapped.Item.Item);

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

public sealed class TickingFillsBar(IState<MultiSelectState> state) : IFillsPlace
{
    private readonly IState<MultiSelectState> state = state;

    public string Place => PlaceNames.BarInstead;

    public bool In(PaneId pane) => this.state.Value.Ticked.ContainsKey(pane);
}

public sealed class SortingIsOn(IState<MultiSelectState> state) : ISorting
{
    private readonly IState<MultiSelectState> state = state;

    public bool In(PaneId pane) => this.state.Value.Ticked.ContainsKey(pane);
}

/// What stands in the bar while ticking.
public sealed record TickingView(int Count, bool AllShownAreTicked);

/// Fetches which items show when somebody asks, and keeps nothing.
public sealed class TickingDisplay(IState<MultiSelectState> state, IEnumerable<IShownItems> shown)
{
    private readonly IState<MultiSelectState> state = state;
    private readonly IReadOnlyList<IShownItems> shown = [.. shown];

    public TickingView? Of(PaneId pane) => this.state.Value.Ticked.TryGetValue(pane, out var ticked) ? new TickingView(ticked.Count, this.AllAreTicked(ticked, pane)) : null;

    public IEvent All(PaneId pane) => this.Of(pane)?.AllShownAreTicked == true ? new NoneTicked(pane) : new AllTicked(pane, this.In(pane));

    private IReadOnlyList<ItemId> In(PaneId pane) => this.shown.Select(one => one.In(pane)).FirstOrDefault(items => items is not null) ?? [];

    private bool AllAreTicked(ImmutableHashSet<ItemId> ticked, PaneId pane) => !ticked.IsEmpty && this.In(pane) is { Count: > 0 } items && ticked.Count >= items.Count && items.All(ticked.Contains);
}

public sealed class MultiSelectEffects(TickingDisplay display)
{
    private readonly TickingDisplay display = display;

    [EffectMethod]
    public Task On(AllTapped tapped, IDispatcher dispatcher)
    {
        dispatcher.Dispatch(this.display.All(tapped.Pane));
        return Task.CompletedTask;
    }
}
