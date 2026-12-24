using ThoughtTree.Client.App.Export.Formats;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Import;

internal sealed class SheetMaker : IDocumentVisitor<ImportSheet>
{
    private readonly ImportPlanner planner;
    private readonly IImportTexts texts;
    private readonly OpenedFile file;
    private readonly TitleText target;
    private readonly ImportPlace place;
    private readonly OfferTerms terms;

    public SheetMaker(ImportSteps steps, ImportPlanner planner, IImportTexts texts, OpenedFile file)
    {
        this.planner = planner;
        this.texts = texts;
        this.file = file;
        this.target = steps.PlainTitleOf(file.Target);
        this.place = steps.PlaceIn(file.Target);
        this.terms = new OfferTerms(this.place.Position, steps.PlainTitleOf(this.place.Into), file.Read.Encoding, SheetReading.Done);
    }

    public ImportSheet Sheet() => this.file.Read.Document.Accept(this);

    public ImportSheet Visit(ReadDocument.Outline outline) => this.Ready(this.SourceOf(outline.Items, outline.Lead, outline.LeftOut));

    public ImportSheet Visit(ReadDocument.Text text)
    {
        var kept = new ReadableItem(0, FileTitle.Of(this.file.Name, this.texts.UnnamedFile), PastedHeadings.AsBoldLines(text.Content).Text.Trim(NoteLines.Break));
        var keptAsOneNote = this.SourceOf([kept], "", text.LeftOut);
        if (text.Headings.Sections.Count == 0)
        {
            return this.Ready(keptAsOneNote);
        }

        var headings = PastedHeadings.From(text.Headings);
        var turned = headings.Items.Select(item => new ReadableItem(item.Depth, item.Title.Text, item.Note.Text)).ToList();
        return this.Asking(this.SourceOf(turned, headings.Lead.Text, text.LeftOut), keptAsOneNote);
    }

    public ImportSheet Visit(ReadDocument.Damaged damaged) => damaged.Items.Count == 0
        ? this.Refused(RefusalReason.NothingReadable)
        : this.Ready(this.SourceOf(damaged.Items, "", damaged.LeftOut) with { Completeness = Completeness.Damaged });

    public ImportSheet Visit(ReadDocument.OtherEncoding otherEncoding) => this.Refused(RefusalReason.NeitherFormat);

    public ImportSheet Visit(ReadDocument.BeyondDevice beyondDevice) => this.Refused(beyondDevice.Bound switch
    {
        DocumentBound.Bytes => ImportBounds.TooLarge(this.file.Read.Size),
        DocumentBound.Items => ImportBounds.TooManyItems,
    });

    public ImportSheet Visit(ReadDocument.NewerVersion newerVersion) => this.Refused(RefusalReason.NewerVersion);

    public ImportSheet Visit(ReadDocument.Empty empty) => this.Refused(RefusalReason.Empty);

    public ImportSheet Visit(ReadDocument.NeitherFormat neitherFormat) => this.Refused(RefusalReason.NeitherFormat);

    private static bool FitsTheDevice(ImportPlan plan) => plan.WithReport().Value <= DocumentBounds.MostItems;

    private ImportSource SourceOf(IReadOnlyList<ReadableItem> items, string lead, IReadOnlyList<LeftOutDetail> leftOut) =>
        new(this.file.Name, new ItemCount(items.Count), items, lead, leftOut, Completeness.Whole);

    private ImportSheet Ready(ImportSource source)
    {
        var plan = this.PlanOf(source);
        return FitsTheDevice(plan) ? ImportSheet.Ready(this.file.Name, this.target, this.terms, plan) : this.Refused(ImportBounds.TooManyItems);
    }

    private ImportSheet Asking(ImportSource turned, ImportSource kept)
    {
        var question = new HeadingQuestion(turned.ItemsRead, this.PlanOf(turned), this.PlanOf(kept), this.file.Headings);
        return FitsTheDevice(question.Turned) && FitsTheDevice(question.Kept)
            ? ImportSheet.AskingAboutHeadings(this.file.Name, this.target, this.terms, question)
            : this.Refused(ImportBounds.TooManyItems);
    }

    private ImportPlan PlanOf(ImportSource source) => this.planner.PlanInside(this.place.Depth, source);

    private ImportSheet Refused(RefusalReason reason) => this.Refused(Refusal.For(reason));

    private ImportSheet Refused(Refusal refusal) => ImportSheet.Refused(this.file.Name, this.target, refusal);
}
