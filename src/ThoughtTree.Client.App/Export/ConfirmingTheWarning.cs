using Fluxor;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Export;

internal sealed class ConfirmingTheWarning : Listener<ConfirmWarning>
{
    private readonly IState<ChosenExport> chosen;

    public ConfirmingTheWarning(IState<ChosenExport> chosen, ListenerErrors errors)
        : base(errors) => this.chosen = chosen;

    protected override void Hear(ConfirmWarning heard, IDispatcher appStore)
    {
        if (this.chosen.Value.Choice is not null)
        {
            appStore.Dispatch(new WarningConfirmed());
        }
    }
}
