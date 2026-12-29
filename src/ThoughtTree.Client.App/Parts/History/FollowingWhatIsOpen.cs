using Fluxor;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Parts.History;

internal sealed class FollowingWhatIsOpen : Listener<IAppEvent>
{
    private readonly IState<BackOrder> order;
    private readonly IReadOnlyList<IOpenThings> sources;

    public FollowingWhatIsOpen(IState<BackOrder> order, IEnumerable<IOpenThings> sources, ListenerErrors errors)
        : base(errors)
    {
        this.order = order;
        this.sources = [.. sources];
    }

    protected override void Hear(IAppEvent heard, IDispatcher appStore)
    {
        var open = this.sources.SelectMany(source => source.Open).ToList();
        if (!this.order.Value.Holds(open))
        {
            appStore.Dispatch(new OtherThingsAreOpen(open));
        }
    }
}
