using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Import;

internal sealed class ImportSteps
{
    private readonly ScreenContext context;
    private readonly TimeProvider time;
    private readonly Action drawAgain;

    public ImportSteps(ScreenContext context, TimeProvider time, Action drawAgain)
    {
        this.context = context;
        this.time = time;
        this.drawAgain = drawAgain;
    }

    public ImportRun Begin(ItemId target, ImportPhase phase)
    {
        var run = new ImportRun(target, phase, this.time);
        this.context.Begin(run);
        return run;
    }

    public ImportPlace PlaceIn(ItemId target) => ImportPlace.For(target, this.context);

    public TitleText PlainTitleOf(ItemId item) => TitleText.PlainFrom(this.context.Tree.Tree.Get(item).Title);

    public PreparedBranch Prepare(ImportPlace place) => this.context.Tree.Prepare(place.Place);

    public AddOutcome Adopt(ImportRun run, PreparedBranch branch, ImportPlace place, ImportMessage message)
    {
        if (this.PlaceIn(run.Target) != place || this.context.Tree.Adopt(branch) is AddOutcome.TreeChanged)
        {
            return AddOutcome.TreeChanged;
        }

        this.context.Navigator.Collapse(branch.WithItemsInside);
        this.context.Show(message);
        this.drawAgain();
        return AddOutcome.Added;
    }

    public void End(ImportRun run)
    {
        if (ReferenceEquals(this.context.Import, run))
        {
            this.context.EndImport();
        }

        this.drawAgain();
    }
}
