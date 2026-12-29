using Fluxor;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Export;

internal sealed class ChoosingAFormat : Listener<ChooseFormat>
{
    private readonly IState<ChosenExport> chosen;

    public ChoosingAFormat(IState<ChosenExport> chosen, ListenerErrors errors)
        : base(errors) => this.chosen = chosen;

    protected override void Hear(ChooseFormat heard, IDispatcher appStore)
    {
        if (this.chosen.Value.Choice is not null)
        {
            appStore.Dispatch(new FormatChosen(heard.Format));
        }
    }
}
