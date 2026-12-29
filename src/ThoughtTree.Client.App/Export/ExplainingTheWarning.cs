using Fluxor;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Export;

internal sealed class ExplainingTheWarning : Listener<ExplainWarning>
{
    private readonly IState<ChosenExport> chosen;

    public ExplainingTheWarning(IState<ChosenExport> chosen, ListenerErrors errors)
        : base(errors) => this.chosen = chosen;

    protected override void Hear(ExplainWarning heard, IDispatcher appStore)
    {
        if (this.chosen.Value.Choice is not null)
        {
            appStore.Dispatch(new WarningExplained());
        }
    }
}
