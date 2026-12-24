using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Contracts.Export;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Import;

internal sealed class ImportSheets
{
    private readonly ImportSteps steps;
    private readonly ImportPlanner planner;
    private readonly IImportTexts texts;

    public ImportSheets(ImportSteps steps, ImportPlanner planner, IImportTexts texts)
    {
        this.steps = steps;
        this.planner = planner;
        this.texts = texts;
    }

    public ImportSheet For(ItemId target, ChosenFileName file, ReadFile read, HeadingChoice headings) =>
        read.Document.Accept(new SheetMaker(this, target, file, read, headings));

    private sealed class SheetMaker : IDocumentVisitor<ImportSheet>
    {
        private readonly ImportSheets sheets;
        private readonly ImportPlace place;
        private readonly ChosenFileName file;
        private readonly FileEncoding encoding;
        private readonly ByteCount size;
        private readonly HeadingChoice headings;
        private readonly TitleText target;

        public SheetMaker(ImportSheets sheets, ItemId target, ChosenFileName file, ReadFile read, HeadingChoice headings)
        {
            this.sheets = sheets;
            this.place = sheets.steps.PlaceIn(target);
            this.target = sheets.steps.PlainTitleOf(target);
            this.file = file;
            this.encoding = read.Encoding;
            this.size = read.Size;
            this.headings = headings;
        }

        public ImportSheet Visit(ReadDocument.Outline outline) => this.Ready(new(this.file, outline.Items, outline.Lead, outline.LeftOut, Completeness.Whole));

        public ImportSheet Visit(ReadDocument.Text text)
        {
            var kept = new ReadableItem(0, FileTitle.Of(this.file, this.sheets.texts.UnnamedFile), PastedHeadings.AsBoldLines(text.Content).Text.Trim(NoteLines.Break));
            var keptAsOneNote = new ImportSource(this.file, [kept], "", text.LeftOut, Completeness.Whole);
            if (text.Headings.Sections.Count == 0)
            {
                return this.Ready(keptAsOneNote);
            }

            var headings = PastedHeadings.From(text.Headings);
            var turned = headings.Items.Select(item => new ReadableItem(item.Depth, item.Title.Text, item.Note.Text)).ToList();
            return this.Asking(new(this.file, turned, headings.Lead.Text, text.LeftOut, Completeness.Whole), keptAsOneNote);
        }

        public ImportSheet Visit(ReadDocument.Damaged damaged) => damaged.Items.Count == 0
            ? this.Refused(RefusalReason.NothingReadable)
            : this.Ready(new(this.file, damaged.Items, "", damaged.LeftOut, Completeness.Damaged));

        public ImportSheet Visit(ReadDocument.OtherEncoding otherEncoding) => this.Refused(RefusalReason.NeitherFormat);

        public ImportSheet Visit(ReadDocument.BeyondDevice beyondDevice) => this.Refused(beyondDevice.Bound switch
        {
            DocumentBound.Bytes => ImportBounds.TooLarge(this.size),
            DocumentBound.Items => ImportBounds.TooManyItems,
        });

        public ImportSheet Visit(ReadDocument.NewerVersion newerVersion) => this.Refused(RefusalReason.NewerVersion);

        public ImportSheet Visit(ReadDocument.Empty empty) => this.Refused(RefusalReason.Empty);

        public ImportSheet Visit(ReadDocument.NeitherFormat neitherFormat) => this.Refused(RefusalReason.NeitherFormat);

        private static bool FitsTheDevice(ImportPlan plan) => plan.WithReport().Value <= DocumentBounds.MostItems;

        private ImportSheet Ready(ImportSource source)
        {
            var plan = this.PlanOf(source);
            return FitsTheDevice(plan) ? ImportSheet.Ready(this.file, this.target, this.OfferOf(plan)) : this.Refused(ImportBounds.TooManyItems);
        }

        private ImportSheet Asking(ImportSource turned, ImportSource kept)
        {
            var question = new HeadingQuestion(turned.Read, this.PlanOf(turned), this.PlanOf(kept), this.headings);
            return FitsTheDevice(question.Turned) && FitsTheDevice(question.Kept)
                ? ImportSheet.AskingAboutHeadings(this.file, this.target, this.OfferOf(question.PlanOf(question.Chosen)), question)
                : this.Refused(ImportBounds.TooManyItems);
        }

        private ImportPlan PlanOf(ImportSource source) => this.sheets.planner.PlanInside(this.place.Depth, source);

        private ImportOffer OfferOf(ImportPlan plan) => new(plan, this.place.Position, this.sheets.steps.PlainTitleOf(this.place.Into), this.encoding, SheetReading.Done);

        private ImportSheet Refused(RefusalReason reason) => this.Refused(Refusal.For(reason));

        private ImportSheet Refused(Refusal refusal) => ImportSheet.Refused(this.file, this.target, refusal);
    }
}
