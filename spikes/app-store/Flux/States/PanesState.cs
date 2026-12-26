using System.Collections.Immutable;
using AppStore.Shared.Events;
using AppStore.Shared.States;
using AppStore.Shared.Tree;
using Fluxor;

namespace AppStore.Flux.States;

/// Fluxor keeps one state per type, so both panes live in one state, by pane.
public sealed record PanesState(ImmutableDictionary<PaneId, PaneState> ByPane)
{
    public PaneState Of(PaneId pane) => this.ByPane.GetValueOrDefault(pane, PaneState.Start);

    public PanesState With(PaneId pane, PaneState state) => new(this.ByPane.SetItem(pane, state));

    public PanesState Fitting(Tree tree)
    {
        var fitting = this.ByPane.ToImmutableDictionary(pane => pane.Key, pane => pane.Value.Fitting(tree));
        return fitting.All(pane => ReferenceEquals(pane.Value, this.ByPane[pane.Key])) ? this : new PanesState(fitting);
    }
}

public sealed class PanesFeature : Feature<PanesState>
{
    public const string Name = "panes";

    public override string GetName() => Name;

    protected override PanesState GetInitialState() => new(ImmutableDictionary<PaneId, PaneState>.Empty);
}

public static class PanesReducers
{
    [ReducerMethod]
    public static PanesState On(PanesState state, ItemTicked ticked) => state.With(ticked.Pane, state.Of(ticked.Pane).Toggle(ticked.Item));

    [ReducerMethod]
    public static PanesState On(PanesState state, ItemFocused focused) =>
        state.With(focused.Pane, state.Of(focused.Pane) with { Focused = focused.Item });

    [ReducerMethod]
    public static PanesState On(PanesState state, TreeEventsArrived arrived) => state.Fitting(arrived.Tree);

    [ReducerMethod]
    public static PanesState On(PanesState state, Rehydrated again) =>
        (again.Saved.Of<Dictionary<PaneId, PaneState>>(PanesFeature.Name) is { } saved ? new PanesState(saved.ToImmutableDictionary()) : state)
        .Fitting(again.Tree);
}
