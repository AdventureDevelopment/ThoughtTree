using System.Collections.Immutable;
using System.Text.Json.Serialization;
using AppStore.Flux.General;
using AppStore.Shared.Events;
using AppStore.Shared.Parts.Interaction;
using AppStore.Shared.Persist;
using AppStore.Shared.States;
using AppStore.Shared.Tree;
using Fluxor;

namespace AppStore.Flux.Parts.Interaction;

/// Fluxor keeps one state per type, so both panes live in one state, by pane.
public sealed record PanesState(ImmutableDictionary<PaneId, PaneState> ByPane, PaneId Keyboard)
{
    public PaneState Of(PaneId pane) => this.ByPane.GetValueOrDefault(pane, PaneState.Start);

    public PanesState With(PaneId pane, PaneState state) => this with { ByPane = this.ByPane.SetItem(pane, state) };

    public PanesState Fitting(Tree tree)
    {
        var fitting = this.ByPane.ToImmutableDictionary(pane => pane.Key, pane => pane.Value.Fitting(tree));
        return fitting.All(pane => ReferenceEquals(pane.Value, this.ByPane[pane.Key])) ? this : this with { ByPane = fitting };
    }
}

public sealed record SavedPanes(Dictionary<PaneId, PaneState> ByPane, PaneId Keyboard);

[JsonSerializable(typeof(SavedPanes))]
public sealed partial class InteractionJson : JsonSerializerContext;

public sealed class PanesFeature : Feature<PanesState>, ISavedSlice
{
    public const string Name = "panes";

    public SavedAs SavedAs { get; } = new(Name, 1, InteractionJson.Default.SavedPanes);

    public object ToSave => new SavedPanes(new(this.State.ByPane), this.State.Keyboard);

    public override string GetName() => Name;

    protected override PanesState GetInitialState() => new(ImmutableDictionary<PaneId, PaneState>.Empty, PaneId.Left);
}

public static class PanesReducers
{
    [ReducerMethod]
    public static PanesState On(PanesState state, ItemTicked ticked) => state.With(ticked.Pane, state.Of(ticked.Pane).Toggle(ticked.Item));

    [ReducerMethod]
    public static PanesState On(PanesState state, ItemFocused focused) =>
        state.With(focused.Pane, state.Of(focused.Pane) with { Focused = focused.Item }) with { Keyboard = focused.Pane };

    [ReducerMethod]
    public static PanesState On(PanesState state, TreeEventsArrived arrived) => state.Fitting(arrived.Tree);

    [ReducerMethod]
    public static PanesState On(PanesState state, Rehydrated again) =>
        (again.Saved.Of<SavedPanes>(PanesFeature.Name) is { } saved ? new PanesState(saved.ByPane.ToImmutableDictionary(), saved.Keyboard) : state)
        .Fitting(again.Tree);
}
