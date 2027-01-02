using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Export;

public sealed class ExportDisplay
{
    private readonly SheetSteps steps;

    public ExportDisplay(OutlineScreen screen) => this.steps = screen.SheetSteps;

    public ExportSheet? SheetOf(ChosenExport chosen) => chosen.Match<ExportSheet?>(() => null, choice => BranchExport.SheetOf(choice, this.steps.Tree.Tree));
}
