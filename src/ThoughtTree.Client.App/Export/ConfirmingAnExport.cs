using Fluxor;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Export;

internal sealed class ConfirmingAnExport : Listener<SaveExport>
{
    private readonly IState<ChosenExport> chosen;
    private readonly TreeInMemory tree;

    public ConfirmingAnExport(IState<ChosenExport> chosen, TreeInMemory tree, ListenerErrors errors)
        : base(errors)
    {
        this.chosen = chosen;
        this.tree = tree;
    }

    protected override void Hear(SaveExport heard, IDispatcher appStore)
    {
        if (ExportConfirmed.From(this.chosen.Value, this.tree) is { } confirmed)
        {
            appStore.Dispatch(confirmed);
        }
    }
}
