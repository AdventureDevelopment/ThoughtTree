using ThoughtTree.Client.App.Outline;
using ThoughtTree.Contracts.Export;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Import;

internal sealed class ImportPlanner
{
    private readonly IImportTexts texts;

    public ImportPlanner(IImportTexts texts)
    {
        this.texts = texts;
    }

    public ImportPlan PlanInside(Depth target, ImportSource source)
    {
        var stored = source.InsideOneTopItem(FileTitle.Of(source.File, this.texts.UnnamedFile)).AsStored();
        var deepest = Depth.Deepest.Levels - target.Below().Levels;
        var (fitting, listed) = DeepList.Below(deepest, stored.Items, this.texts);
        var (items, divided) = TextDivider.Divide(fitting, deepest);
        return new ImportPlan(stored, items, divided, listed);
    }

    public IReadOnlyList<ReadableItem> WithReport(ImportPlan plan, Depth target) => plan.HasReport()
        ? [.. plan.Branch, ImportReport.On(plan, this.texts) with { Depth = Math.Min(1, Depth.Deepest.Levels - target.Below().Levels) }]
        : plan.Branch;
}
