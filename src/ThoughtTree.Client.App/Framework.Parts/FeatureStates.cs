using Fluxor;
using Microsoft.Extensions.Logging;
using ThoughtTree.Client.App.Framework.Contracts;
using ThoughtTree.Domain.Graph;

namespace ThoughtTree.Client.App.Framework.Parts;

public sealed partial class FeatureStates : IEventLogFollower, IAppEvents
{
    private readonly IDispatcher dispatcher;

    public FeatureStates(IStore store, IDispatcher dispatcher)
    {
        this.dispatcher = dispatcher;
        StartAtOnce(store);
    }

    public void Follow(Projector log) => this.dispatcher.Dispatch(new EventLogHandedOver(log));

    public void Tell(IAppEvent appEvent) => this.dispatcher.Dispatch(appEvent);

    internal static void ReportErrorsOf(IFeature state, ILogger errors, Action take)
    {
        try
        {
            take();
        }
        catch (Exception error)
        {
            LogError(errors, state.GetName(), error);
        }
    }

    [LoggerMessage(LogLevel.Error, "The state {State} did not take an event, or one of its readers failed")]
    private static partial void LogError(ILogger errors, string state, Exception error);

    private static void StartAtOnce(IStore store)
    {
        if (!store.InitializeAsync().IsCompletedSuccessfully)
        {
            throw new InvalidOperationException("Fluxor did not start at once, so the first events would find no state.");
        }
    }
}
