using System.Collections.Immutable;
using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Features.Outline;

public sealed record SelectingToggled(PaneId Pane) : IEvent;

public sealed class SelectOffer : ICommandOffer
{
    public string Name => "select";

    public string Text => "Select";

    public bool IsAvailable(Target target, Tree tree) => true;

    public object For(Target target) => new SelectingToggled(target.Pane);
}

/// A circle on every row while selecting, nothing otherwise.
public sealed class SelectionCircle(IState<OutlineState> outline) : IDecorator
{
    public static readonly DecoratorId Id = new("selection");

    private readonly IState<OutlineState> outline = outline;

    public IEnumerable<Decoration> For(PaneId pane, Item item) => this.outline.Value.Ticked.TryGetValue(pane, out var ticked)
        ? [new Mark(Id, Spot.BeforeTitle, ticked.Contains(item.Id) ? Look.FullCircle : Look.EmptyCircle, "", $"Select {item.Title}")]
        : [];
}

public static class SelectingReducers
{
    [ReducerMethod]
    public static OutlineState On(OutlineState state, SelectingToggled toggled) => state with
    {
        Ticked = state.Ticked.ContainsKey(toggled.Pane) ? state.Ticked.Remove(toggled.Pane) : state.Ticked.Add(toggled.Pane, []),
    };

    [ReducerMethod]
    public static OutlineState On(OutlineState state, DecorationTapped tapped) =>
        tapped.By == SelectionCircle.Id && state.Ticked.TryGetValue(tapped.Pane, out var ticked)
            ? state with { Ticked = state.Ticked.SetItem(tapped.Pane, ticked.Contains(tapped.Row.Item) ? ticked.Remove(tapped.Row.Item) : ticked.Add(tapped.Row.Item)) }
            : state;

    [ReducerMethod]
    public static OutlineState On(OutlineState state, TreeEventsArrived arrived) => state.Ticked.Values.All(ticked => ticked.All(arrived.Tree.Shows))
        ? state
        : state with { Ticked = state.Ticked.ToImmutableDictionary(pane => pane.Key, pane => pane.Value.Where(arrived.Tree.Shows).ToImmutableHashSet()) };
}

/// A slice may not start anything, so this says "new for these items" and reports what is ticked.
public sealed class SelectingEffects(IState<OutlineState> outline)
{
    private readonly IState<OutlineState> outline = outline;

    [EffectMethod]
    public Task On(SelectingToggled toggled, IDispatcher dispatcher)
    {
        dispatcher.Dispatch(new LooksChanged(toggled.Pane, null));
        this.Report(toggled.Pane, dispatcher);
        return Task.CompletedTask;
    }

    [EffectMethod]
    public Task On(DecorationTapped tapped, IDispatcher dispatcher)
    {
        if (tapped.By == SelectionCircle.Id)
        {
            dispatcher.Dispatch(new LooksChanged(tapped.Pane, [tapped.Row]));
            this.Report(tapped.Pane, dispatcher);
        }

        return Task.CompletedTask;
    }

    [EffectMethod(typeof(TreeEventsArrived))]
    public Task OnTree(IDispatcher dispatcher)
    {
        foreach (var pane in this.outline.Value.Ticked.Keys)
        {
            this.Report(pane, dispatcher);
        }

        return Task.CompletedTask;
    }

    private void Report(PaneId pane, IDispatcher dispatcher) => dispatcher.Dispatch(new SelectionReported(pane, this.outline.Value.Ticked.GetValueOrDefault(pane)));
}
