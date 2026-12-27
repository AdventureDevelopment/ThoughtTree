using System.Collections.Immutable;
using Fluxor;
using ThoughtTree.Client.Trial.App.Core;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.Trial.App.Outline;

[FeatureState(CreateInitialStateMethodName = nameof(None))]
public sealed record SelectedItems
{
    private ImmutableDictionary<PaneName, ItemId> ByPane { get; init; } = ImmutableDictionary<PaneName, ItemId>.Empty;

    public static SelectedItems None() => new();

    [ReducerMethod]
    public static SelectedItems On(SelectedItems state, ItemSelected selected) => state.With(selected.Pane, selected.Item);

    [ReducerMethod]
    public static SelectedItems On(SelectedItems state, LineFinished finished) => state.With(finished.Pane, finished.Item);

    public ItemId? In(PaneName pane) => this.ByPane.TryGetValue(pane, out var item) ? item : null;

    private SelectedItems With(PaneName pane, ItemId item) => new() { ByPane = this.ByPane.SetItem(pane, item) };
}
