using Fluxor;
using Microsoft.Extensions.Logging;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Framework.Parts;

internal sealed partial class KeptState<TState> : Feature<TState>
    where TState : class
{
    private readonly StateRule<TState> rule;
    private readonly ILogger<FeatureStates> errors;
    private Projector logLastTaken = Projector.Empty;

    public KeptState(StateRule<TState> rule, ILogger<FeatureStates> errors)
    {
        this.rule = rule;
        this.errors = errors;
    }

    public override string GetName() => typeof(TState).FullName!;

    public override void ReceiveDispatchNotificationFromStore(object action)
    {
        if (action is EventLogHandedOver handedOver)
        {
            try
            {
                this.Take(handedOver.Log);
            }
            catch (Exception error)
            {
                LogError(this.errors, this.GetName(), error);
            }
        }
    }

    protected override TState GetInitialState() => this.rule.Empty;

    [LoggerMessage(LogLevel.Error, "The state {State} did not take an event, or one of its readers failed")]
    private static partial void LogError(ILogger errors, string state, Exception error);

    private void Take(Projector log)
    {
        var next = log.ChangeSince(this.logLastTaken).Replay(this.State, this.rule.Empty, this.rule.After);
        this.logLastTaken = log;
        this.State = next;
    }
}
