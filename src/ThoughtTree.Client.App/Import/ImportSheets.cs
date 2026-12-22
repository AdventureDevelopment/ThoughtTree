using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Contracts.Export;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Import;

internal sealed class ImportSheets
{
    private readonly OutlineScreen screen;
    private readonly ImportPlanner planner;
    private readonly IImportTexts texts;

    public ImportSheets(OutlineScreen screen, ImportPlanner planner, IImportTexts texts)
    {
        this.screen = screen;
        this.planner = planner;
        this.texts = texts;
    }

    public ImportSheet For(ItemId target, ChosenFileName file, ReadFile read) => read.Document.Accept(new SheetMaker(this, target, file, read.Encoding));

    private sealed class SheetMaker : IDocumentVisitor<ImportSheet>
    {
        private readonly ImportSheets sheets;
        private readonly ImportPlace place;
        private readonly ChosenFileName file;
        private readonly FileEncoding encoding;
        private readonly TitleText target;

        public SheetMaker(ImportSheets sheets, ItemId target, ChosenFileName file, FileEncoding encoding)
        {
            this.sheets = sheets;
            this.place = sheets.screen.PlaceIn(target);
            this.target = sheets.screen.PlainTitleOf(target);
            this.file = file;
            this.encoding = encoding;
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
            DocumentBound.Bytes => RefusalReason.TooLarge,
            DocumentBound.Items => RefusalReason.TooManyItems,
        });

        public ImportSheet Visit(ReadDocument.NewerVersion newerVersion) => this.Refused(RefusalReason.NewerVersion);

        public ImportSheet Visit(ReadDocument.Empty empty) => this.Refused(RefusalReason.Empty);

        public ImportSheet Visit(ReadDocument.NeitherFormat neitherFormat) => this.Refused(RefusalReason.NeitherFormat);

        private static bool FitsTheDevice(ImportPlan plan) => plan.Imported.Value < DocumentBounds.MostItems;

        private ImportSheet Ready(ImportSource source)
        {
            var plan = this.PlanOf(source);
            return FitsTheDevice(plan) ? ImportSheet.Ready(this.file, this.target, this.OfferOf(plan)) : this.Refused(RefusalReason.TooManyItems);
        }

        private ImportSheet Asking(ImportSource turned, ImportSource kept)
        {
            var question = new HeadingQuestion(turned.Read, this.PlanOf(turned), this.PlanOf(kept), HeadingChoice.TurnIntoItems);
            return FitsTheDevice(question.Turned) && FitsTheDevice(question.Kept)
                ? ImportSheet.AskingAboutHeadings(this.file, this.target, this.OfferOf(question.Turned), question)
                : this.Refused(RefusalReason.TooManyItems);
        }

        private ImportPlan PlanOf(ImportSource source) => this.sheets.planner.PlanInside(this.place.Depth, source);

        private ImportOffer OfferOf(ImportPlan plan) => new(plan, this.place.Position, this.sheets.screen.PlainTitleOf(this.place.Into), this.encoding, SheetReading.Done);

        private ImportSheet Refused(RefusalReason reason) => ImportSheet.Refused(this.file, this.target, Refusal.For(reason));
    }
}
