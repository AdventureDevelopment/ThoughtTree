using System.Globalization;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Export.Formats;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Import;

public sealed class FileImport
{
    private const int ItemsPerStep = 50;

    private const int RoundsInSlices = 2;

    private static readonly TimeSpan BetweenProgressLines = TimeSpan.FromSeconds(1);

    private readonly ImportSteps steps;
    private readonly IChosenFiles files;
    private readonly TimeProvider time;
    private readonly FileReading reading;
    private readonly ImportPlanner planner;
    private readonly IImportTexts texts;

    public FileImport(OutlineScreen screen, IChosenFiles files, ITextDecoding decoding, IImportTexts texts, TimeProvider time)
    {
        this.steps = screen.ImportSteps;
        this.files = files;
        this.time = time;
        this.reading = new FileReading(decoding, time);
        this.planner = new ImportPlanner(texts);
        this.texts = texts;
    }

    public async Task ChooseAsync()
    {
        this.steps.Log.Did();
        if (this.steps.Request() is not { } request)
        {
            return;
        }

        this.Tell(ImportLines.Choosing);
        var chosen = await this.files.ChooseAsync(size =>
        {
            this.Tell(ImportLines.FileChosen);
            this.Tell(ImportLines.Fetching(size));
        });
        if (request.IsCancelled())
        {
            return;
        }

        await chosen.Accept(new AnswerOfThePicker(this, request));
    }

    public async Task ReadAgainAsync(TextEncoding encoding)
    {
        this.steps.Log.Did();
        if (this.steps.OpenFile is not { Sheet: { } sheet } file || !sheet.MayImport())
        {
            return;
        }

        var request = this.steps.ReadAgain(file);
        var read = await this.reading.ReadAsAsync(encoding, sheet.EncodingChoices, file.Content, request, ChoiceList.Unfolded);
        this.TakeFile(request, sheet.File, file.Content, read, sheet.Headings);
    }

    public async Task ImportAsync()
    {
        this.steps.Log.Did();
        if (this.steps.Confirm() is not { } confirmed)
        {
            return;
        }

        var run = this.steps.StartAdding(confirmed.File.Target);
        this.Tell(ImportLines.Adding(confirmed.Plan.Imported, this.steps.MarkOf(confirmed.File.Target), this.steps.Log.Memory));
        var outcome = AddOutcome.TreeChanged;
        for (var round = 1; outcome is AddOutcome.TreeChanged; round++)
        {
            outcome = await this.AddAsync(run, confirmed.Plan.Source, round <= RoundsInSlices ? AddingPace.InSlices : AddingPace.InOneStep);
        }

        this.steps.End(run);
        this.Tell(ImportLines.HasAdded(outcome, this.steps.Log.Memory));
        await this.steps.Log.TellWhenDrawnAsync();
    }

    private async Task<AddOutcome> AddAsync(ImportRun run, ImportSource source, AddingPace pace)
    {
        var place = this.steps.PlaceIn(run.Target);
        var plan = this.planner.PlanInside(place.Depth, source);
        var branch = this.steps.Prepare(place);
        await this.AddItemsAsync(run, branch, this.planner.WithReport(plan, place.Depth), pace);
        return run.IsCancelled() ? AddOutcome.Cancelled : this.Adopt(run, branch, place, plan);
    }

    private async Task AddItemsAsync(ImportRun run, PreparedBranch branch, IReadOnlyList<ReadableItem> items, AddingPace pace)
    {
        var slices = new ImportSlices(this.time);
        var told = this.time.GetTimestamp();
        for (var done = 0; done < items.Count && !run.IsCancelled(); done += ItemsPerStep)
        {
            branch.Add(items.Skip(done).Take(ItemsPerStep).ToList());
            if (pace is AddingPace.InSlices && slices.IsOver())
            {
                run.Add(new ItemProgress(new ItemCount(Math.Min(done + ItemsPerStep, items.Count)), new ItemCount(items.Count)));
                if (this.time.GetElapsedTime(told) >= BetweenProgressLines)
                {
                    told = this.time.GetTimestamp();
                    this.Tell(ImportLines.Progress(run.Progress.Done));
                }

                await slices.LetThePageDrawAsync();
            }
        }
    }

    private AddOutcome Adopt(ImportRun run, PreparedBranch branch, ImportPlace place, ImportPlan plan)
    {
        var message = new ImportMessage(plan.Imported, this.steps.PlainTitleOf(place.Into), plan.HasReport() ? ReportKept.InTheBranch : ReportKept.NoReport);
        return this.steps.Adopt(run, branch, place, message);
    }

    private async Task ReadAsync(ImportRun request, ChosenFileName name, ReadOnlyMemory<byte> content)
    {
        request.StartReading(name);
        this.Tell(ImportLines.Fetched);
        this.Tell(ImportLines.Reading(name));
        this.TakeFile(request, name, content, await this.reading.ReadAsync(content, request, CultureInfo.CurrentUICulture), HeadingChoice.TurnIntoItems);
    }

    private void TakeFile(ImportRun request, ChosenFileName name, ReadOnlyMemory<byte> content, ReadFile? read, HeadingChoice headings)
    {
        if (read is not null && !request.IsCancelled())
        {
            var sheet = new SheetMaker(this.steps, this.planner, this.texts, new OpenedFile(request.Target, name, read, headings)).Sheet();
            this.steps.TakeFile(request, new ArrivedFile(request.Target, sheet, content));
            this.Tell(ImportLines.HasRead(sheet));
            _ = this.steps.Log.TellWhenDrawnAsync();
        }
        else
        {
            this.Tell(ImportLines.ReadingCancelled);
            this.steps.End(request);
        }
    }

    private Task RefuseAsync(ImportRun request, ChosenFileName name, Refusal refusal)
    {
        this.Tell(ImportLines.Refusing(refusal));
        this.steps.TakeFile(request, new ArrivedFile(request.Target, ImportSheet.Refused(name, this.steps.PlainTitleOf(request.Target), refusal), default));
        _ = this.steps.Log.TellWhenDrawnAsync();
        return Task.CompletedTask;
    }

    private void Tell(LogLine line) => this.steps.Log.Lines.AddAtOnce(line);

    private Task EndAsync(ImportRun request)
    {
        this.Tell(ImportLines.PickerClosed);
        this.steps.End(request);
        return Task.CompletedTask;
    }

    private sealed class AnswerOfThePicker : IChosenFileVisitor<Task>
    {
        private readonly FileImport import;
        private readonly ImportRun request;

        public AnswerOfThePicker(FileImport import, ImportRun request)
        {
            this.import = import;
            this.request = request;
        }

        public Task VisitHanded(ChosenFileName name, ReadOnlyMemory<byte> content) => this.import.ReadAsync(this.request, name, content);

        public Task VisitClosed() => this.import.EndAsync(this.request);

        public Task VisitTooLarge(ChosenFileName name, ByteCount size) => this.import.RefuseAsync(this.request, name, ImportBounds.TooLarge(size));

        public Task VisitNotHandedOver(ChosenFileName name) => this.import.RefuseAsync(this.request, name, Refusal.For(RefusalReason.NotHandedOver));
    }
}
