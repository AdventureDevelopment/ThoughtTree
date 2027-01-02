using Fluxor;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Framework.Contracts;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Export;
using ThoughtTree.Domain.Graph;

namespace ThoughtTree.Client.App.Export;

public sealed class BranchFiles
{
    private readonly SheetSteps steps;
    private readonly IAppEvents happened;
    private readonly IState<ChosenExport> chosen;
    private readonly IState<PastExports> past;
    private readonly IReadableFiles files;

    public BranchFiles(OutlineScreen screen, IAppEvents happened, IState<ChosenExport> chosen, IState<PastExports> past, IReadableFiles files)
    {
        this.steps = screen.SheetSteps;
        this.happened = happened;
        this.chosen = chosen;
        this.past = past;
        this.files = files;
    }

    private ChosenExport.Open? Choice => this.chosen.Value.Match<ChosenExport.Open?>(() => null, choice => choice);

    public void Open()
    {
        this.steps.Log.Did(ExportLines.Open);
        this.steps.Open(this.OpenedFor);
    }

    public void Choose(FormatChoice format) => this.Change(ExportLines.ChooseFormat, new FormatChosen(format));

    public void Tick() => this.Change(ExportLines.ConfirmWarning, new WarningTicked());

    public void Explain() => this.Change(ExportLines.ExplainWarning, new WarningExplained());

    public async Task ExportAsync()
    {
        this.steps.Log.Did(ExportLines.Save);
        if (this.Choice is { } choice && choice.MayExport())
        {
            var prepared = BranchExport.Prepare(choice, this.steps.Tree);
            this.steps.Close();
            this.steps.Show(BranchExport.Finish(prepared, await this.files.SaveAsync(prepared.File), this.steps.Tree));
        }
    }

    private ExportOpened OpenedFor(ItemId item) => BranchExport.OpenedFor(item, this.past.Value, this.steps.Tree.Device);

    private void Change(LogLine action, IAppEvent change)
    {
        this.steps.Log.Did(action);
        if (this.Choice is not null)
        {
            this.steps.TakeTheMessageAway();
            this.happened.Tell(change);
        }
    }
}
