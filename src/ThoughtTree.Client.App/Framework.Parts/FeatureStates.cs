using Fluxor;
using ThoughtTree.Client.App.Framework.Contracts;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Framework.Parts;

public sealed class FeatureStates : IEventLogFollower
{
    private readonly IDispatcher dispatcher;

    public FeatureStates(IStore store, IDispatcher dispatcher)
    {
        this.dispatcher = dispatcher;
        StartAtOnce(store);
    }

    public void Follow(Projector log) => this.dispatcher.Dispatch(new EventLogHandedOver(log));

    private static void StartAtOnce(IStore store)
    {
        if (!store.InitializeAsync().IsCompletedSuccessfully)
        {
            throw new InvalidOperationException("Fluxor did not start at once, so the first events would find no state.");
        }
    }
}
