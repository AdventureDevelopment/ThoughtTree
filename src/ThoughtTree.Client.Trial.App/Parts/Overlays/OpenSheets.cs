using System.Collections.Immutable;
using Fluxor;
using ThoughtTree.Client.Trial.App.Core;

namespace ThoughtTree.Client.Trial.App.Parts.Overlays;

[FeatureState(CreateInitialStateMethodName = nameof(None))]
public sealed record OpenSheets
{
    public SheetName? First => this.InOrder.Count > 0 ? this.InOrder[0] : null;

    private ImmutableList<SheetName> InOrder { get; init; } = [];

    public static OpenSheets None() => new();

    [ReducerMethod]
    public static OpenSheets On(OpenSheets state, SheetArrived arrived) =>
        state.InOrder.Contains(arrived.Sheet) ? state : new() { InOrder = state.InOrder.Add(arrived.Sheet) };

    [ReducerMethod]
    public static OpenSheets On(OpenSheets state, SheetClosed closed) => new() { InOrder = state.InOrder.Remove(closed.Sheet) };
}
