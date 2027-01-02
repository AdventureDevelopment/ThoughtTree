using Fluxor;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Export;

public sealed class ExportDisplay
{
    private readonly SheetSteps steps;
    private readonly IState<ChosenExport> chosen;

    public ExportDisplay(OutlineScreen screen, IState<ChosenExport> chosen)
    {
        this.steps = screen.SheetSteps;
        this.chosen = chosen;
    }

    public ExportSheet? Sheet => this.chosen.Value.Match<ExportSheet?>(() => null, choice => BranchExport.SheetOf(choice, this.steps.Tree.Tree));
}
