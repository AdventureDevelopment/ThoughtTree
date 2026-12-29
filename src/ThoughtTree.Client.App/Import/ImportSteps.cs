using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.General;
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

    public FeatureLog Log => this.context.Log;

    public ArrivedFile? OpenFile => this.context.State.ArrivedFile;

    public ImportRun? Request()
    {
        if (this.context.IsAddingItems())
        {
            return null;
        }

        this.context.TellThatTheUserActed();
        if (this.OpenFile is null)
        {
            this.context.Enter(this.context.State.End(this.context));
        }

        return (this.OpenFile?.Target ?? this.context.State.Selected) is { } target ? this.Begin(target, ImportPhase.Choosing) : null;
    }

    public void Change(Func<ImportSheet, ImportSheet> change)
    {
        this.context.TellThatTheUserActed();
        if (this.OpenFile is { } file)
        {
            this.context.Enter(this.context.State.Show(change(file.Sheet)));
        }
    }

    public ImportRun ReadAgain(ArrivedFile file)
    {
        this.context.TellThatTheUserActed();
        this.context.Enter(this.context.State.Show(file.Sheet.ReadAgain()));
        return this.Begin(file.Target, ImportPhase.ReadingAgain);
    }

    public void TakeFile(ImportRun request, ArrivedFile file)
    {
        if (!request.IsCancelled())
        {
            this.context.Keep(file);
            this.drawAgain();
        }
    }

    public (ArrivedFile File, ImportPlan Plan)? Confirm()
    {
        if (this.OpenFile is not { Sheet: { Offer.Plan: { } plan } sheet } file || !sheet.MayImport())
        {
            return null;
        }

        this.context.CloseSheet();
        return (file, plan);
    }

    public ImportRun StartAdding(ItemId target) => this.Begin(target, ImportPhase.Adding);

    public ImportPlace PlaceIn(ItemId target) => ImportPlace.For(target, this.context);

    public Mark MarkOf(ItemId item) => this.context.Navigator.MarkOf(item);

    public TitleText PlainTitleOf(ItemId item) => this.context.PlainTitleOf(item);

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

    private ImportRun Begin(ItemId target, ImportPhase phase)
    {
        var run = new ImportRun(target, phase, this.time, new ImportLog(this.context.Log, this.time));
        this.context.Begin(run);
        return run;
    }
}
