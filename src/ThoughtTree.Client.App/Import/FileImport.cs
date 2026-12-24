using System.Globalization;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Contracts.Export;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Import;

public sealed class FileImport
{
    private const int ItemsPerStep = 50;

    private const int RoundsInSlices = 2;

    private readonly OutlineScreen screen;
    private readonly IChosenFiles files;
    private readonly TimeProvider time;
    private readonly FileReading reading;
    private readonly ImportPlanner planner;
    private readonly ImportSheets sheets;

    public FileImport(OutlineScreen screen, IChosenFiles files, ITextDecoding decoding, IImportTexts texts, TimeProvider time)
    {
        this.screen = screen;
        this.files = files;
        this.time = time;
        this.reading = new FileReading(decoding, time);
        this.planner = new ImportPlanner(texts);
        this.sheets = new ImportSheets(screen.Steps, this.planner, texts);
    }

    public async Task ChooseAsync()
    {
        if (this.screen.RequestImport() is not { } request)
        {
            return;
        }

        var chosen = await this.files.ChooseAsync();
        if (request.IsCancelled())
        {
            return;
        }

        await chosen.Match(
            (name, content) => this.ReadAsync(request, name, content),
            () => this.EndAsync(request),
            (name, size) => this.RefuseAsync(request, name, ImportBounds.TooLarge(size)),
            name => this.RefuseAsync(request, name, Refusal.For(RefusalReason.NotHandedOver)));
    }

    public async Task ReadAgainAsync(TextEncoding encoding)
    {
        if (this.screen.ImportSheet is not { } sheet || !sheet.MayImport() || this.screen.OpenFile() is not { } file)
        {
            return;
        }

        this.screen.Show(sheet.ReadAgain());
        if (this.screen.RequestImport() is { } request)
        {
            var read = await this.reading.ReadAsAsync(encoding, file.Content, request, ChoiceList.Unfolded);
            this.Arrive(request, sheet.File, file.Content, read, sheet.Headings);
        }
    }

    public async Task ImportAsync()
    {
        if (this.screen.ConfirmImport() is not { Sheet.ChosenPlan: { } plan } file)
        {
            return;
        }

        var run = this.screen.Steps.Begin(file.Target, ImportPhase.Adding);
        var outcome = AddOutcome.TreeChanged;
        for (var round = 1; outcome is AddOutcome.TreeChanged; round++)
        {
            outcome = await this.AddAsync(run, plan.Source, round <= RoundsInSlices ? AddingPace.InSlices : AddingPace.InOneStep);
        }

        this.screen.Steps.End(run);
    }

    private async Task<AddOutcome> AddAsync(ImportRun run, ImportSource source, AddingPace pace)
    {
        var place = this.screen.Steps.PlaceIn(run.Target);
        var plan = this.planner.PlanInside(place.Depth, source);
        var branch = this.screen.Steps.Prepare(place);
        await this.AddItemsAsync(run, branch, this.planner.WithReport(plan, place.Depth), pace);
        return run.IsCancelled() ? AddOutcome.Cancelled : this.Adopt(run, branch, place, plan);
    }

    private async Task AddItemsAsync(ImportRun run, PreparedBranch branch, IReadOnlyList<ReadableItem> items, AddingPace pace)
    {
        var slices = new ImportSlices(this.time);
        for (var done = 0; done < items.Count && !run.IsCancelled(); done += ItemsPerStep)
        {
            branch.Add(items.Skip(done).Take(ItemsPerStep).ToList());
            if (pace is AddingPace.InSlices && slices.IsOver())
            {
                run.Report(new ItemCount(Math.Min(done + ItemsPerStep, items.Count)), new ItemCount(items.Count));
                await slices.LetThePageDrawAsync();
            }
        }
    }

    private AddOutcome Adopt(ImportRun run, PreparedBranch branch, ImportPlace place, ImportPlan plan)
    {
        var message = new ImportMessage(plan.Imported, this.screen.Steps.PlainTitleOf(place.Into), plan.HasReport() ? ReportKept.InTheBranch : ReportKept.NoReport);
        return this.screen.Steps.Adopt(run, branch, place, message);
    }

    private async Task ReadAsync(ImportRun request, ChosenFileName name, ReadOnlyMemory<byte> content)
    {
        request.Read(name);
        this.Arrive(request, name, content, await this.reading.ReadAsync(content, request, CultureInfo.CurrentUICulture), HeadingChoice.TurnIntoItems);
    }

    private void Arrive(ImportRun request, ChosenFileName name, ReadOnlyMemory<byte> content, ReadFile? read, HeadingChoice headings)
    {
        if (read is not null && !request.IsCancelled())
        {
            this.screen.Arrive(request, new ArrivedFile(request.Target, this.sheets.For(request.Target, name, read, headings), content));
        }
        else
        {
            this.screen.Steps.End(request);
        }
    }

    private Task RefuseAsync(ImportRun request, ChosenFileName name, Refusal refusal)
    {
        this.screen.Arrive(request, new ArrivedFile(request.Target, ImportSheet.Refused(name, this.screen.Steps.PlainTitleOf(request.Target), refusal), default));
        return Task.CompletedTask;
    }

    private Task EndAsync(ImportRun request)
    {
        this.screen.Steps.End(request);
        return Task.CompletedTask;
    }
}
