using Fluxor;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Parts.Message;

internal sealed class ShownMessageSlice : Feature<ShownMessage>
{
    [ReducerMethod]
    public static ShownMessage On(ShownMessage state, IWorkEnded ended) => state with { Message = ended.Message };

    [ReducerMethod(typeof(IUserAction))]
    public static ShownMessage OnTheNextAction(ShownMessage state) => state with { Message = null };

    public override string GetName() => nameof(ShownMessage);

    protected override ShownMessage GetInitialState() => ShownMessage.None;
}
