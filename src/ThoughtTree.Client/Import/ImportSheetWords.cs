using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Import;

public sealed class ImportSheetWords
{
    private const string BetweenTitles = " · ";

    private const string BetweenKinds = ", ";

    private const int MostLines = 5;

    private readonly ImportSheet sheet;
    private readonly IStringLocalizer<ImportTexts> texts;

    public ImportSheetWords(ImportSheet sheet, IStringLocalizer<ImportTexts> texts)
    {
        this.sheet = sheet;
        this.texts = texts;
    }

    public string Summary => this.sheet.Match(
        offer => $"{this.CountOf(offer.Plan)} {this.texts[PlaceKeyOf(offer.Position, offer.Plan.InFile), offer.Into.Text]}",
        (offer, question) => $"{this.texts[question.Headings.OneOrMany(ImportTexts.CountHeadingOne, ImportTexts.CountHeadingMany), question.Headings.Value]} {this.texts[PlaceKeyOf(offer.Position), offer.Into.Text]}",
        this.ReasonFor);

    public string PreviewTitle => this.sheet.Offer?.Plan.First.Text ?? "";

    public string Preview => this.sheet.Offer is { } offer && offer.IsPlain() ? this.InsideOf(offer.Plan) : "";

    public IReadOnlyList<SheetNotice> Notices => this.sheet.Offer is { } offer ? [.. this.NoticesOf(offer)] : [];

    public IReadOnlyList<string> Lines => this.sheet.Offer is { } offer ? [.. this.LinesOf(offer)] : [this.texts[ImportTexts.NothingAdded]];

    public string ImportButton => this.sheet.Offer is { Plan: { } plan } ? this.texts[plan.Imported.OneOrMany(ImportTexts.ImportOne, ImportTexts.ImportMany), plan.Imported.Value] : "";

    public string DetailOf(HeadingChoice choice) => this.sheet.Match(_ => "", (_, question) => this.DetailOf(choice, question), _ => "");

    private static string PlaceKeyOf(ImportPosition position, ItemCount items) => position switch
    {
        ImportPosition.First => items.OneOrMany(ImportTexts.PlaceOneFirst, ImportTexts.PlaceManyFirst),
        ImportPosition.LastInCollapsed => items.OneOrMany(ImportTexts.PlaceOneCollapsed, ImportTexts.PlaceManyCollapsed),
        ImportPosition.LastAbove => items.OneOrMany(ImportTexts.PlaceOneAbove, ImportTexts.PlaceManyAbove),
    };

    private static string PlaceKeyOf(ImportPosition position) => position switch
    {
        ImportPosition.First => ImportTexts.PlaceAllFirst,
        ImportPosition.LastInCollapsed => ImportTexts.PlaceAllCollapsed,
        ImportPosition.LastAbove => ImportTexts.PlaceAllAbove,
    };

    private string DetailOf(HeadingChoice choice, HeadingQuestion question)
    {
        var plan = question.PlanOf(choice);
        var count = plan.Imported;
        return choice switch
        {
            HeadingChoice.TurnIntoItems when plan.InFile != question.Headings => this.texts[ImportTexts.TurnedInside, count.Value, plan.First.Text],
            HeadingChoice.TurnIntoItems => this.texts[count.OneOrMany(ImportTexts.TurnedOne, ImportTexts.TurnedMany), count.Value],
            HeadingChoice.KeepAsOneNote => this.texts[count.OneOrMany(ImportTexts.KeptOne, ImportTexts.KeptMany), count.Value, plan.First.Text],
        };
    }

    private string CountOf(ImportPlan plan)
    {
        var key = plan.WithNote.IsNone()
            ? plan.InFile.OneOrMany(ImportTexts.CountOneWithoutNote, ImportTexts.CountManyWithoutNote)
            : plan.InFile.OneOrMany(ImportTexts.CountOneWithNote, ImportTexts.CountMany);
        return this.texts[key, plan.InFile.Value, plan.WithNote.Value];
    }

    private string InsideOf(ImportPlan plan)
    {
        var titles = plan.FirstInside.Select(title => title.Text);
        return string.Join(BetweenTitles, plan.MoreInside.IsNone() ? titles : titles.Append(this.texts[ImportTexts.AndMoreInside, plan.MoreInside.Value]));
    }

    private IEnumerable<SheetNotice> NoticesOf(ImportOffer offer)
    {
        var plan = offer.Plan;
        if (plan.Completeness is Completeness.Damaged)
        {
            yield return new(this.texts[ImportTexts.DamagedTitle], this.texts[plan.ItemsRead.OneOrMany(ImportTexts.DamagedOne, ImportTexts.DamagedMany), plan.ItemsRead.Value], [this.texts[ImportTexts.ReportKeepsThis]]);
        }

        if (plan.LeftOut.Count > 0)
        {
            yield return new(this.texts[ImportTexts.LeftOutTitle], this.texts[ImportTexts.LeftOutText, this.KindsOf(plan)], []);
        }

        if (plan.Divided.Count > 0)
        {
            var divided = new ItemCount(plan.Divided.Count);
            yield return new(
                this.texts[divided.OneOrMany(ImportTexts.DividedOne, ImportTexts.DividedMany), divided.Value],
                this.texts[divided.OneOrMany(ImportTexts.DividedTextOne, ImportTexts.DividedText)],
                [.. this.Shortened(plan.Divided, this.LineOf), this.texts[ImportTexts.ReportKeepsList]]);
        }

        if (plan.Listed.Count > 0)
        {
            yield return this.ListedNotice(plan.Listed);
        }

        if (offer.Encoding.Match<EncodingGuess?>(() => null, _ => null, guess => guess) is { } guess)
        {
            yield return new(this.texts[ImportTexts.GuessedTitle], this.texts[ImportTexts.GuessedText, this.texts[ImportTexts.NameKeyOf(guess.Chosen)].Value], [guess.Words.Text]);
        }
    }

    private SheetNotice ListedNotice(IReadOnlyList<ListedBranch> listed)
    {
        var items = new ItemCount(listed.Sum(branch => branch.Items.Value));
        var text = listed.Count == 1
            ? this.texts[items.OneOrMany(ImportTexts.ListedTextOne, ImportTexts.ListedTextMany), listed[0].Title.Text, OutlineLimits.Levels.Value]
            : this.texts[ImportTexts.ListedTextInNotes, listed.Count, OutlineLimits.Levels.Value];
        return new(this.texts[items.OneOrMany(ImportTexts.ListedOne, ImportTexts.ListedMany), items.Value], text, [this.texts[ImportTexts.ReportKeepsThis]]);
    }

    private IEnumerable<string> LinesOf(ImportOffer offer)
    {
        if (offer.Position is ImportPosition.LastAbove)
        {
            yield return this.texts[offer.Plan.InFile.OneOrMany(ImportTexts.TargetTooDeepForOne, ImportTexts.TargetTooDeepForMany), this.sheet.Target.Text, offer.Into.Text];
        }

        if (offer.Encoding.Match<EncodingName?>(() => null, name => name, _ => null) is { } name)
        {
            yield return this.texts[ImportTexts.ConvertedFrom, name.Text];
        }

        if (offer.IsLarge())
        {
            yield return this.texts[ImportTexts.LargeFile];
        }
    }

    private string KindsOf(ImportPlan plan) =>
        string.Join(BetweenKinds, this.Shortened(plan.LeftOut, kind => this.texts[kind.Items.OneOrMany(ImportTexts.KindOne, ImportTexts.KindMany), kind.Kind.Text, kind.Items.Value]));

    private string LineOf(DividedText divided) => divided.Text switch
    {
        LongText.Title => this.texts[ImportTexts.DividedTitle, divided.Title.Text, divided.Parts.Value, OutlineLimits.TitleCharacters.Value],
        LongText.Note => this.texts[ImportTexts.DividedNote, divided.Title.Text, divided.Parts.Value, OutlineLimits.NoteCharacters.Value],
    };

    private IEnumerable<string> Shortened<TEntry>(IReadOnlyList<TEntry> entries, Func<TEntry, string> lineOf)
    {
        var lines = entries.Take(MostLines).Select(lineOf);
        return entries.Count > MostLines ? lines.Append(this.texts[ImportTexts.AndMoreLines, entries.Count - MostLines]) : lines;
    }

    private string ReasonFor(Refusal refusal) => refusal.Match(
        this.ReasonFor,
        (size, most) => this.texts[ImportTexts.TooLarge, size.InMegabytes().Value, most.InMegabytes().Value],
        most => this.texts[ImportTexts.TooManyThoughts, most.Value]);

    private string ReasonFor(RefusalReason reason) => reason switch
    {
        RefusalReason.NeitherFormat => this.texts[ImportTexts.NeitherFormat],
        RefusalReason.Empty => this.texts[ImportTexts.Empty],
        RefusalReason.NothingReadable => this.texts[ImportTexts.NothingReadable],
        RefusalReason.NewerVersion => this.texts[ImportTexts.NewerVersion],
        RefusalReason.NotHandedOver => this.texts[ImportTexts.NotHandedOver],
    };
}
