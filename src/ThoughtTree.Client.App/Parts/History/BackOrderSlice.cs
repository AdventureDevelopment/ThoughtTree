using Fluxor;

namespace ThoughtTree.Client.App.Parts.History;

internal sealed class BackOrderSlice : Feature<BackOrder>
{
    [ReducerMethod]
    public static BackOrder On(BackOrder state, OtherThingsAreOpen now) => state.Following(now.Open);

    public override string GetName() => nameof(BackOrder);

    protected override BackOrder GetInitialState() => BackOrder.Empty;
}
