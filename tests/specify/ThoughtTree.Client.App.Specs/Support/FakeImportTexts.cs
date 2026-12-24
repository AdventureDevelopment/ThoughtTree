using ThoughtTree.Client.App.Export.Formats;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Specs.Support;

internal sealed class FakeImportTexts : IImportTexts
{
    public TitleText ReportTitle => new("Report");

    public TitleText UnnamedFile => new("Unnamed");

    public NoteText NestedDeeper => new("Deeper:");

    public NoteText LeftOut => new("Left out:");

    public NoteText Divided => new("Divided:");

    public NoteText GoesOnInside(TitleText title) => new($"Inside {title.Text}:");

    public NoteText From(ChosenFileName file) => new($"From {file.Text}");

    public NoteText LeftOutKind(DetailKind kind, ItemCount items) => new($"{kind.Text}: {items.Value}");

    public NoteText DividedTitle(TitleText title, ItemCount parts) => new($"title of {title.Text}: {parts.Value} parts");

    public NoteText DividedNote(TitleText title, ItemCount parts) => new($"note of {title.Text}: {parts.Value} parts");

    public NoteText Listed(ItemCount items) => new($"Listed, {items.Value} in all:");

    public NoteText ListedIn(TitleText title, ItemCount items) => new($"{title.Text}: {items.Value}");

    public NoteText Damaged(ItemCount items) => new($"Damaged after {items.Value}");

    public NoteText AndMore(ItemCount more) => new($"{more.Value} more");
}
