using Fluxor;
using Microsoft.Extensions.Logging;
using ThoughtTree.Domain.Graph;

namespace ThoughtTree.Client.App.Framework.Parts;

internal sealed class KeptState<TState> : Feature<TState>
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
            FeatureStates.ReportErrorsOf(this, this.errors, () => this.Take(handedOver.Log));
        }
    }

    protected override TState GetInitialState() => this.rule.Empty;

    private void Take(Projector log)
    {
        var next = log.ChangeSince(this.logLastTaken).Replay(this.State, this.rule.Empty, this.rule.After);
        this.logLastTaken = log;
        this.State = next;
    }
}
