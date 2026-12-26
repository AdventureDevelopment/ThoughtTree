using Contributions.Domain;
using Fluxor;

namespace Contributions.App.General;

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
}
