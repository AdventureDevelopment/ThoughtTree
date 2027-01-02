using Fluxor;
using Microsoft.Extensions.Logging;
using ThoughtTree.Client.App.Framework.Contracts;

namespace ThoughtTree.Client.App.Framework.Parts;

internal sealed class HeardState<TState> : Feature<TState>
    where TState : class
{
    private readonly AppEventRule<TState> rule;
    private readonly ILogger<FeatureStates> errors;

    public HeardState(AppEventRule<TState> rule, ILogger<FeatureStates> errors)
    {
        this.rule = rule;
        this.errors = errors;
    }

    public override string GetName() => typeof(TState).FullName!;

    public override void ReceiveDispatchNotificationFromStore(object action)
    {
        if (action is IAppEvent appEvent)
        {
            FeatureStates.ReportErrorsOf(this, this.errors, () => this.State = this.rule.After(this.State, appEvent));
        }
    }

    protected override TState GetInitialState() => this.rule.Empty;
}
