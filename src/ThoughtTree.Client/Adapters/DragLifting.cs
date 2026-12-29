using Microsoft.JSInterop;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Adapters;

public sealed class DragLifting
{
    private readonly Func<NodeKey, LiftOutcome> lift;

    public DragLifting(Func<NodeKey, LiftOutcome> lift) => this.lift = lift;

    [JSInvokable]
    public bool Lift(string key) => this.lift(new NodeKey(key)) switch
    {
        LiftOutcome.Lifted => true,
        LiftOutcome.Refused => false,
    };
}
