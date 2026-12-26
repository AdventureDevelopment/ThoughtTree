using AppStore.Shared.Events;
using AppStore.Shared.Tree;
using Fluxor;

namespace AppStore.Flux.General;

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
