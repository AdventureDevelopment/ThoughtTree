using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Formats;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Import;

public sealed class ReportWords : IImportTexts
{
    private readonly IStringLocalizer<ReportTexts> texts;

    public ReportWords(IStringLocalizer<ReportTexts> texts)
    {
        this.texts = texts;
    }

    public TitleText ReportTitle => new(this.texts[ReportTexts.Title]);

    public TitleText UnnamedFile => new(this.texts[ReportTexts.UnnamedFile]);

    public NoteText NestedDeeper => new(this.texts[ReportTexts.NestedDeeper]);

    public NoteText LeftOut => new(this.texts[ReportTexts.LeftOut]);

    public NoteText Divided => new(this.texts[ReportTexts.Divided]);

    public NoteText GoesOnInside(TitleText title) => new(this.texts[ReportTexts.GoesOnInside, title.Text]);

    public NoteText From(ChosenFileName file) => new(this.texts[ReportTexts.From, file.Text]);

    public NoteText LeftOutKind(DetailKind kind, ItemCount items) => new(this.texts[items.OneOrMany(ReportTexts.KindOne, ReportTexts.KindMany), kind.Text, items.Value]);

    public NoteText DividedTitle(TitleText title, ItemCount parts) => new(this.texts[ReportTexts.DividedTitle, title.Text, parts.Value, OutlineLimits.TitleCharacters.Value]);

    public NoteText DividedNote(TitleText title, ItemCount parts) => new(this.texts[ReportTexts.DividedNote, title.Text, parts.Value, OutlineLimits.NoteCharacters.Value]);

    public NoteText Listed(ItemCount items) => new(this.texts[items.OneOrMany(ReportTexts.ListedOne, ReportTexts.ListedMany), items.Value, OutlineLimits.Levels.Value]);

    public NoteText ListedIn(TitleText title, ItemCount items) => new(this.texts[items.OneOrMany(ReportTexts.ListedInOne, ReportTexts.ListedInMany), title.Text, items.Value]);

    public NoteText Damaged(ItemCount items) => new(this.texts[items.OneOrMany(ReportTexts.DamagedOne, ReportTexts.DamagedMany), items.Value]);

    public NoteText AndMore(ItemCount more) => new(this.texts[ReportTexts.AndMore, more.Value]);
}
