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
    private readonly IShownPicture picture;
    private readonly TimeProvider time;
    private readonly FileReading reading;
    private readonly ImportPlanner planner;
    private readonly ImportSheets sheets;

    public FileImport(OutlineScreen screen, IChosenFiles files, ITextDecoding decoding, IShownPicture picture, IImportTexts texts, TimeProvider time)
    {
        this.screen = screen;
        this.files = files;
        this.picture = picture;
        this.time = time;
        this.reading = new FileReading(decoding, time);
        this.planner = new ImportPlanner(texts);
        this.sheets = new ImportSheets(screen, this.planner, texts);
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
            (name, size) => this.RefuseAsync(request, name, new Refusal(RefusalReason.TooLarge, size)),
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
            this.Arrive(request, sheet.File, file.Content, read);
        }
    }

    public async Task ImportAsync()
    {
        if (this.screen.ConfirmImport() is not { Sheet.ChosenPlan: { } plan } file)
        {
            return;
        }

        var run = this.screen.BeginAdding(file.Target);
        for (var round = 1; !await this.AddAsync(run, plan, round <= RoundsInSlices); round++)
        {
        }

        this.screen.EndImport(run);
    }

    private async Task<bool> AddAsync(ImportRun run, ImportPlan sheetPlan, bool inSlices)
    {
        var place = this.screen.PlaceIn(run.Target);
        var plan = this.planner.PlanInside(place.Depth, sheetPlan.Source);
        var items = this.planner.WithReport(plan, place.Depth);
        var branch = this.screen.Prepare(place);
        var slices = new ImportSlices(this.time);
        for (var done = 0; done < items.Count; done += ItemsPerStep)
        {
            branch.Add(items.Skip(done).Take(ItemsPerStep).ToList());
            if (inSlices && slices.IsOver())
            {
                run.Report(new ItemCount(Math.Min(done + ItemsPerStep, items.Count)), new ItemCount(items.Count));
                await slices.LetThePageDrawAsync();
            }

            if (run.IsCancelled())
            {
                return true;
            }
        }

        return await this.AdoptAsync(run, branch, place, plan);
    }

    private async Task<bool> AdoptAsync(ImportRun run, PreparedBranch branch, ImportPlace place, ImportPlan plan)
    {
        var drawsMany = ImportOffer.DrawsMany(plan, place.Position);
        if (drawsMany)
        {
            run.Report(plan.Imported, plan.Imported);
            run.Enter(ImportPhase.Drawing);
            await this.picture.NextAsync();
        }

        var message = new ImportMessage(plan.Imported, this.screen.PlainTitleOf(place.Into), plan.HasReport() ? ReportKept.InTheBranch : ReportKept.NoReport);
        var outcome = this.screen.Adopt(branch, place, message);
        if (drawsMany)
        {
            await this.picture.NextAsync();
        }

        return outcome is AdoptOutcome.Adopted;
    }

    private async Task ReadAsync(ImportRun request, ChosenFileName name, ReadOnlyMemory<byte> content)
    {
        request.Read(name);
        this.Arrive(request, name, content, await this.reading.ReadAsync(content, request, CultureInfo.CurrentUICulture));
    }

    private void Arrive(ImportRun request, ChosenFileName name, ReadOnlyMemory<byte> content, ReadFile? read)
    {
        if (read is not null && !request.IsCancelled())
        {
            this.screen.Arrive(request, new ArrivedFile(request.Target, this.sheets.For(request.Target, name, read), content));
        }
        else
        {
            this.screen.EndImport(request);
        }
    }

    private Task RefuseAsync(ImportRun request, ChosenFileName name, Refusal refusal)
    {
        this.screen.Arrive(request, new ArrivedFile(request.Target, ImportSheet.Refused(name, this.screen.PlainTitleOf(request.Target), refusal), default));
        return Task.CompletedTask;
    }

    private Task EndAsync(ImportRun request)
    {
        this.screen.EndImport(request);
        return Task.CompletedTask;
    }
}
