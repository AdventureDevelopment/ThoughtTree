using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Export;

internal sealed class ExportSteps
{
    private readonly ScreenContext context;

    public ExportSteps(ScreenContext context)
    {
        this.context = context;
    }

    public PreparedExport? Confirm()
    {
        var prepared = this.context.State.ConfirmExport(this.context);
        if (prepared is not null)
        {
            this.context.CloseSheet();
        }

        return prepared;
    }

    public void Finish(PreparedExport prepared, SaveOutcome outcome) => this.context.Show(BranchExport.Finish(prepared, outcome, this.context.Tree));
}
