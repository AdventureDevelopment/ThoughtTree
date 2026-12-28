using Fluxor;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Parts.History;

internal sealed class GoingBack : Listener<Back>
{
    private readonly IState<BackOrder> order;

    public GoingBack(IState<BackOrder> order, ListenerErrors errors)
        : base(errors) => this.order = order;

    protected override void Hear(Back heard, IDispatcher appStore)
    {
        if (this.order.Value.FirstOpenedFirst is [.., var last])
        {
            appStore.Dispatch(new BackFor(last));
        }
    }
}
